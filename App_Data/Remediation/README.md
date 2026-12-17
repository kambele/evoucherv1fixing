# EVoucher UAT checklist

Build with Visual Studio Web Application targets and .NET Framework 4.8. Confirm IIS accepts removeServerHeader and the site uses HTTPS throughout before deployment. Test HSTS in an isolated UAT hostname before production. Back up IIS and the deployed package. Restore both for rollback and serve max-age=0 over HTTPS to clear cached HSTS.

Installed pdfmake 0.2.23 from cached npm archives verified against cached SHA-512 metadata. Update-Assets.ps1 can refresh these pinned versions on a connected development machine. The replaced pdfmake bundles no longer contain the 3.1.0 version string. Repeat the dependency scan before release. Test PDF export with fonts, native browser confirmations and cancellation, DataTables paging, filtering and export. Both legacy DataTables locations now use the same 1.13.4 code.

Run Set-Tls.ps1 for preview on the IIS host. Only use -Apply in an approved maintenance window after checking all hosted services, client compatibility and group policy. Verify TLS 1.2 ECDHE-GCM and TLS 1.3 where supported after restart. Use Set-Tls.ps1 -Verify to check local order after restart. For rollback use Set-Tls.ps1 -Restore with the exact JSON path printed during apply, first with -WhatIf. Keep the backup in an administrator-controlled location. Check client connections and the certificate type against the retained suites before applying. This script leaves protocol versions unchanged.

Check login, logout, two-factor, external sign-in, payment redirects and session expiry. Inspect all Set-Cookie flags including secondary OWIN cookies. Verify response headers on success, redirect and error paths. Check browser console for cross-origin failures before replacing COEP report-only with enforcement.


