# Going live: from zip to `https://duckamentory.com`

A step-by-step guide to take the Catalog Platform from the downloaded zip to a live website you can visit, share, and interact with at your own domain.

**Total time:** ~30 minutes (most of it waiting).
**Cost:** ~$10 once for the domain, then ~$13/month for Azure App Service B1. Free Azure trial covers the first month.

> Anywhere this guide says `duckamentory.com`, swap in whatever domain you actually bought.

---

## Stage 1 — One-time setup (15 minutes, only ever done once)

### 1.1 Install the tools on your laptop

You need three tools: **Azure CLI**, **.NET 8 SDK**, **jq** (a small JSON parser used by the bash script).

**Windows (PowerShell as admin):**
```powershell
winget install Microsoft.AzureCLI
winget install Microsoft.DotNet.SDK.8
winget install jqlang.jq
```

**macOS:**
```bash
brew install azure-cli dotnet-sdk jq
```

**Linux (Ubuntu):**
```bash
curl -sL https://aka.ms/InstallAzureCLIDeb | sudo bash
sudo apt install jq
# .NET 8: https://learn.microsoft.com/dotnet/core/install/linux-ubuntu
```

Verify everything is installed:
```bash
az --version       # 2.x
dotnet --version   # 8.0.x
jq --version       # 1.6+
```

### 1.2 Create your accounts

**Cloudflare** (where you'll buy the domain):
- Sign up at <https://dash.cloudflare.com/sign-up> — email + password, no card needed yet.

**Azure** (where the site will run):
- If you don't have one, sign up at <https://azure.microsoft.com/free> — $200 free credit for 30 days, then pay-as-you-go. The B1 tier we'll use is ~$13/month after the trial.
- Sign in from your terminal:
  ```bash
  az login
  ```
  A browser tab opens. Sign in. Choose your subscription if prompted.

### 1.3 Extract the code

```bash
unzip CatalogPlatform.zip -d CatalogPlatform
cd CatalogPlatform
chmod +x scripts/*.sh        # Linux / macOS only
```

---

## Stage 2 — Buy the domain (5 minutes)

This is the only step I can't do for you. You buy it with your card, in your account.

1. Open <https://dash.cloudflare.com> and sign in.
2. Left menu → **Domain Registration** → **Register Domains**.
3. Search for `duckamentory.com`. If it shows as available, it'll be around **$10.44/year** at Cloudflare's cost-price.
4. Click **Purchase**, fill in WHOIS contact info (Cloudflare hides it publicly for free), enter card, confirm.
5. Wait 2-5 minutes. The domain shows up in your account's **Websites** list. Cloudflare is already authoritative for it — you don't need to change nameservers anywhere.

That's it. You own `duckamentory.com`.

---

## Stage 3 — Provision Azure infrastructure (5 minutes)

This creates the resource group, App Service plan, and the two App Services that will host your API and Web app. SQLite lives on a persistent path inside each App Service.

```bash
./scripts/setup-azure.sh                    # macOS / Linux / WSL
```
or
```powershell
.\scripts\setup-azure.ps1                   # Windows PowerShell
```

The script:
- Generates a random 32-char JWT signing key for you
- Creates resource group `rg-catalog-dev` in West Europe
- Deploys the Bicep template (`infra/azure/main.bicep`)
- Saves the resulting app names + URLs to `deploy.outputs.json`

**When it finishes**, it prints two things:
1. Your **Azure-assigned URLs** (`https://catalog-api-dev-xxxxxx.azurewebsites.net` and `https://catalog-web-dev-xxxxxx.azurewebsites.net`)
2. A **table of 4 DNS records** to add at Cloudflare — keep this terminal window open, you'll need it in Stage 5.

---

## Stage 4 — Publish the code (3 minutes)

The Azure resources exist but they're empty. Publish:

```bash
./scripts/publish-azure.sh                  # macOS / Linux
.\scripts\publish-azure.ps1                 # Windows
```

This:
- Runs `dotnet publish` on Catalog.Api and Catalog.Web
- Zips both
- ZIP-deploys to the two App Services

When it finishes, **open the Web URL** it prints (`https://catalog-web-dev-xxxxxx.azurewebsites.net`) in your browser.

**Expect a slow first request** — ~30 seconds while the app cold-starts and the BoardGameGeek + Open Library importers seed the catalog. You should see:
- The home page with 4 feature cards
- Each catalog grid (Boardgames, Books work without API keys; Movies and Computer Games will be empty unless you've configured TMDb/RAWG keys)
- The login page

### Logging in for the first time

Default seeded admin: `admin@catalog.local` / `Admin#12345`

This account has **2FA enabled** — when you click "Sign in", it sends a 6-digit code by email. In production you'd configure SMTP; here, the dev "Log" email provider writes the code to the App Service log stream.

To read the code:
```bash
az webapp log tail \
  --resource-group rg-catalog-dev \
  --name $(jq -r '.apiAppName.value' deploy.outputs.json)
```

Sign in, then look for a log block beginning with `──── EMAIL (dev) ────`. The 6-digit code is right there. Copy-paste it into the Blazor 2FA prompt. You're in.

> **If the page didn't load, stop here.** Stages 5–6 just put a prettier URL on top — they don't fix broken apps. Tail the API logs (see above) and share the error.

---

## Stage 5 — Point the domain at Azure (10 minutes, mostly waiting)

Open `deploy.outputs.json` — you'll need the values printed there. Or scroll back in your terminal to where Stage 3 printed the DNS table.

### 5.1 Add the records at Cloudflare

At <https://dash.cloudflare.com> → click `duckamentory.com` → **DNS** → **Records** → **Add record** four times:

| Type | Name | Content | Proxied? |
|---|---|---|---|
| `A` | `@` | (web app's inbound IP) | **🔘 OFF (grey cloud)** |
| `TXT` | `asuid` | (web app's verification ID) | (no toggle) |
| `CNAME` | `api` | `<api-app-name>.azurewebsites.net` | **🔘 OFF (grey cloud)** |
| `TXT` | `asuid.api` | (api app's verification ID) | (no toggle) |

> **⚠️ This is the one thing that trips everyone up.** Cloudflare proxies traffic through its CDN by default — that's the orange cloud icon next to each record. For the **A** and **CNAME** records, you must **click the icon so it turns grey** ("DNS only"). If it stays orange, Cloudflare intercepts Azure's certificate-validation traffic in Stage 6 and the cert provisioning fails.
>
> The TXT records have no toggle and are fine as-is.
>
> Once Stage 6 succeeds you can flip the records back to orange (proxied) if you want Cloudflare's CDN — but you'll need to set Cloudflare's SSL/TLS mode to **"Full (strict)"** so it doesn't try to terminate TLS itself.

### 5.2 Wait for DNS to propagate

Usually 1–10 minutes. Test from your terminal:

```bash
dig api.duckamentory.com +short       # should return your azurewebsites.net hostname
dig duckamentory.com +short           # should return the web app's inbound IP
```

Or use the web tool at <https://dnschecker.org> — type your hostnames and watch them light up green across regions.

Don't move on until both `dig` queries return the expected values. If they're still empty after 10 minutes, check that you saved the records in Cloudflare and that the cloud icons are correct.

---

## Stage 6 — Bind the domain & enable HTTPS (3 minutes)

Now that DNS resolves, re-run the setup script with the `--with-domain` flag:

```bash
./scripts/setup-azure.sh --with-domain        # macOS / Linux
.\scripts\setup-azure.ps1 -WithDomain         # Windows
```

This:
- Validates your DNS records (Azure does an ASUID lookup against the TXT entries)
- Binds `duckamentory.com` and `api.duckamentory.com` as custom hostnames on the App Services
- Provisions free, auto-renewing **App Service Managed Certificates** for both
- Switches the hostname bindings to SNI HTTPS

**If it fails**, 9 times out of 10 it's one of:
- DNS hasn't fully propagated → wait 5 more minutes, try again
- The A or CNAME records are still orange-cloud at Cloudflare → fix, wait, try again
- The TXT record values were copied wrong → recopy from `deploy.outputs.json`

Paste the exact error if you hit something else.

---

## Stage 7 — You're live (0 minutes)

Open **<https://duckamentory.com>** in your browser.

- Padlock icon? ✅
- 4 catalog cards on the home page? ✅
- Click "Boardgames" — grid of real games from BoardGameGeek? ✅
- Sign in flow with 2FA prompt? ✅

You have a real website at your own domain that anyone in the world can visit and interact with.

---

## After you're live

A few things you'll want to do soon:

### Change the seeded admin password
Use the API directly while authenticated, or rotate via the Azure portal → App Service → Console.

### Add real catalog API keys (for Movies + Computer Games)

Free signup at <https://www.themoviedb.org/settings/api> and <https://rawg.io/apidocs>. Then:

```bash
export TMDB_API_KEY=your-tmdb-key
export RAWG_API_KEY=your-rawg-key
./scripts/setup-azure.sh --with-domain
```

(Re-running `setup-azure.sh` is idempotent — it just reconciles state.)

Then delete `catalog.db` and republish so the importers rerun:

```bash
# In Azure Portal: App Service → SSH → cd /home/data && rm catalog.db
./scripts/publish-azure.sh
```

### Configure real SMTP for 2FA emails

Right now 2FA codes get written to logs. For a real signup flow, set:

```bash
export SMTP_HOST=smtp.your-provider.com
export SMTP_USERNAME=you@example.com
export SMTP_PASSWORD=your-password
export EMAIL_FROM=no-reply@duckamentory.com
./scripts/setup-azure.sh --with-domain
```

Mailtrap, SendGrid, Amazon SES, and Gmail (with an app password) all work.

### Set up CI/CD

The `.github/workflows/ci.yml` pipeline is already wired up. To turn on auto-deploy on every push to `main`:

1. Get publish profiles from Azure portal: each App Service → "Get publish profile" → save the XML
2. In your GitHub repo: **Settings → Secrets and variables → Actions**:
   - `AZURE_WEBAPP_PUBLISH_PROFILE_API` = (API publish profile XML)
   - `AZURE_WEBAPP_PUBLISH_PROFILE_WEB` = (Web publish profile XML)
3. Update `AZURE_WEBAPP_NAME_API` and `AZURE_WEBAPP_NAME_WEB` in the workflow's `env:` block to your actual app names (in `deploy.outputs.json`)
4. Push. The workflow builds, tests, and deploys.

### Tear it all down (when you're done playing)

```bash
az group delete --name rg-catalog-dev --yes
```

Removes everything in one command. Bill stops the next billing cycle.

---

## Troubleshooting reference

**`az: command not found`** → Azure CLI isn't in PATH. Restart terminal after install. On Windows make sure you opened a new PowerShell after `winget install`.

**`Not signed in. Run 'az login' first.`** → Self-explanatory.

**`The subscription ... was not found`** → `az account list` to see what subscriptions you have, then `az account set --subscription "<name>"`.

**Bicep error: "name already exists"** → You ran `setup-azure.sh` in a clean account but with the same names from another tenant. Pick a different `--rg` name with `./scripts/setup-azure.sh --rg rg-catalog-prod`.

**Site loads but shows "An error occurred while starting the application"** → `az webapp log tail -g rg-catalog-dev -n <api-app-name>` to see the actual exception. Most common cause is a missing app setting — re-run `setup-azure.sh` to reapply Bicep parameters.

**Step 6 fails: "DNS verification failed"** → DNS hasn't propagated or the A/CNAME records are still orange-cloud at Cloudflare. Fix and retry.

**Step 6 fails: "Failed to create certificate"** → Almost always the orange-cloud issue. Cloudflare's proxy is sitting between Azure and the validation request. Set the record to grey-cloud (DNS-only), wait 2 minutes, re-run.

**Login works but doesn't redirect after 2FA code** → Make sure CORS in the API includes your Web URL. The API's `Program.cs` already includes `https://duckamentory.com`; if you used a different domain, edit that file and republish.

**First request takes forever** → That's the cold start + catalog importer (BGG + Open Library are slow). Subsequent requests are fast. After the seed completes, the importer skips automatically because it sees `ExternalSource` rows already present.

**API logs are spammed with import errors** → If you set wrong TMDb/RAWG API keys, the importers retry on every restart. Either fix the keys or remove them entirely (leave the app setting empty and the importer auto-skips).
