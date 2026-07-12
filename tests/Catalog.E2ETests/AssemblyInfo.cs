using Xunit;

// The E2E suite drives a single shared API + Web instance. Several tests sign in,
// and the 2FA code is read back from the API's shared log file (DevEmail grabs the
// most recent code). Running test classes in parallel makes concurrent logins
// interleave their codes in that one log, so a test can pick up another test's code
// ("Invalid verification code") or find none yet during cold-start ("No 2FA code
// found"). Serialize the collections so each login's code is unambiguous.
[assembly: CollectionBehavior(DisableTestParallelization = true)]
