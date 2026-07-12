# Deploying the Catalog Platform

The pipeline at `.github/workflows/ci.yml` builds, tests, scans, and packages on every push to `main`. It then deploys, but **only to whichever target you configure secrets for**. You can pick zero, one, or several. Until you do, the `publish` and `docker` jobs still produce reusable artifacts.

---

## What the pipeline produces (always)

- **Test results** uploaded as the `test-results` artifact.
- **`api-publish` artifact** — the framework-dependent `publish/` folder for `Catalog.Api`. Drop this onto any machine with .NET 8 installed and run `dotnet Catalog.Api.dll`.
- **`web-publish` artifact** — same shape for `Catalog.Web`.
- **GHCR Docker images** at:
  - `ghcr.io/<owner>/<repo>-api:latest` and `:<sha>`
  - `ghcr.io/<owner>/<repo>-web:latest` and `:<sha>`

So even with no deploy target wired up, you've already got everything you need to deploy by hand.

---

## Option A — Azure App Service (with Bicep + Cloudflare DNS)

The repo includes a complete Bicep template and two scripts that provision two Linux App Services on one shared plan, with SQLite persisted to `/home/data/catalog.db`. Total cost on the B1 SKU: about $13/month for the App Service plan, free for everything else.

### Prerequisites

- **Azure CLI** — `az` in your PATH. Install: <https://aka.ms/azcli>
- **`jq`** (for the bash script). `brew install jq` / `apt install jq` / `choco install jq`
- An Azure subscription. Free trial works.
- Signed in: `az login`, then `az account set --subscription "<id-or-name>"`.

### Phase 1 — Provision the infrastructure

#### macOS / Linux

```bash
./scripts/setup-azure.sh
```

#### Windows / PowerShell

```powershell
.\scripts\setup-azure.ps1
```

This creates the resource group `rg-catalog-dev` (override with `--rg` / `-ResourceGroup`), deploys the Bicep template, and writes the resource names + secrets to `deploy.outputs.json`.

When it finishes, the script prints a table of **DNS records to add at Cloudflare**. Copy them down — you'll need them in Phase 3.

### Phase 2 — Publish the code

```bash
./scripts/publish-azure.sh        # macOS / Linux
.\scripts\publish-azure.ps1       # Windows
```

This builds, zips, and zip-deploys both apps. Watch the API come up:

```bash
az webapp log tail -g rg-catalog-dev -n <api-app-name>
```

The app name appears in `deploy.outputs.json` (`apiAppName.value`). First request takes 30–60 seconds while the catalog importers run.

At this point, your apps are live on the Azure-assigned `*.azurewebsites.net` hostnames. Visit the Web URL printed by the deploy and confirm everything works.

### Phase 3 — Add the duckamentory.com custom domain

1. **At Cloudflare** — open <https://dash.cloudflare.com> → `duckamentory.com` → DNS → Records. Add the four records the script printed:

   | Type | Name | Content |
   |---|---|---|
   | `A` | `@` | (web app's inbound IP) |
   | `TXT` | `asuid` | (web app's verification ID) |
   | `CNAME` | `api` | `<api-app-name>.azurewebsites.net` |
   | `TXT` | `asuid.api` | (api app's verification ID) |

2. **Critical Cloudflare gotcha** — on each `A` and `CNAME` record, click the orange cloud icon so it turns **grey** (DNS-only). If you leave them proxied (orange), Cloudflare's reverse proxy responds to Azure's certificate-validation requests with Cloudflare's certificate instead of letting Azure provision one. Azure will fail validation.

   You can flip the cloud back to orange after the certs are issued, but understand that:
   - Cloudflare will then terminate TLS and re-encrypt to Azure.
   - You must set Cloudflare's SSL/TLS mode to **"Full (strict)"** for that to be secure.
   - For most demo setups, just leaving the records grey (DNS-only) is simpler.

3. **Wait for DNS propagation** — usually 1–10 minutes. Verify:

   ```bash
   dig api.duckamentory.com +short
   dig duckamentory.com +short
   ```

   Both should resolve to the values you set.

4. **Re-run the setup script with the domain flag**:

   ```bash
   ./scripts/setup-azure.sh --with-domain
   # or
   .\scripts\setup-azure.ps1 -WithDomain
   ```

   This adds the hostname bindings and provisions free, auto-renewing managed certificates. Takes about 2 minutes.

5. **Done.** Visit `https://duckamentory.com` — Blazor app over HTTPS on your own domain.

### Updating

To deploy new code: just re-run `publish-azure.sh` / `.ps1`. The Bicep template is idempotent — re-running `setup-azure.sh` is safe and reconciles state.

To roll back: redeploy a previous git tag.

### Tearing down

```bash
az group delete --name rg-catalog-dev --yes
```

Removes the resource group and everything in it. Stops the bill.

---

## Option B — Linux server via SSH (Hetzner, DigitalOcean, your own)

1. Install Docker and Docker Compose on the server.
2. SSH in, and create a directory for the app:
   ```bash
   sudo mkdir -p /opt/catalog && sudo chown $USER /opt/catalog
   cd /opt/catalog
   ```
3. Copy `docker-compose.yml` and `docker-compose.prod.yml` from this repo to `/opt/catalog/`.
4. Create `/opt/catalog/.env` with at least:
   ```
   CATALOG_REPO=your-github-username/CatalogPlatform
   JWT_SIGNING_KEY=a-real-random-secret-of-at-least-32-chars
   ```
5. Generate an SSH keypair on your laptop, drop the public key into `~/.ssh/authorized_keys` on the server.
6. In GitHub: **Settings → Secrets and variables → Actions**:
   - `SSH_HOST` — the server's IP or domain
   - `SSH_USER` — the username
   - `SSH_KEY` — the **private** key contents
7. Push to `main`. The `docker` job pushes images to GHCR; the `deploy-ssh` job SSHes in and runs `docker compose pull && docker compose up -d`.

---

## Option C — Just give me the artifacts, I'll deploy myself

Don't set any deploy secrets. The `publish` job produces `api-publish` and `web-publish` artifacts you can download from the workflow run page. Each is a regular framework-dependent .NET publish folder:

```bash
# On the target machine (with .NET 8 runtime installed)
unzip api-publish.zip
cd api-publish
ASPNETCORE_URLS=http://+:5000 dotnet Catalog.Api.dll
```

Or pull the Docker image directly:

```bash
docker pull ghcr.io/<owner>/<repo>-api:latest
docker run -p 5000:8080 \
  -e Jwt__SigningKey=your-real-secret \
  ghcr.io/<owner>/<repo>-api:latest
```

---

## Production-readiness checklist

Regardless of where you deploy:

- **Set a real `Jwt__SigningKey`** — 32+ random chars. Different from dev. Never commit it.
- **Switch `Email__Provider` to `"Smtp"`** and provide real SMTP credentials so 2FA codes actually email out.
- **Set the import API keys** if you want real catalog data.
- **Use a real database** for anything beyond demo. Edit the connection string and the EF provider package — see `architecture.md` § 9.
- **Enable HTTPS-only** + HSTS on whatever proxy or App Service you use.
- **Change the seeded admin password** (`admin@catalog.local` / `Admin#12345`) immediately after first login. 2FA is on by default for that user, which helps, but the password is still in the source tree.
- **Limit CORS** in `Catalog.Api/Program.cs` — currently dev-friendly with several localhost origins.
