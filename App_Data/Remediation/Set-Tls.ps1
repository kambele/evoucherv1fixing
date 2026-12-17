[CmdletBinding(SupportsShouldProcess)]
param([switch]$Apply)
$ErrorActionPreference = 'Stop'
$suites = @(Get-TlsCipherSuite | Select-Object -ExpandProperty Name)
$remove = @($suites | Where-Object { $_ -match '^TLS_RSA_|_CBC_' })
if (!($suites -match '^TLS_ECDHE_RSA_WITH_AES_.*_GCM_')) { throw 'Check ECDHE RSA GCM support before changing suites.' }
$remove
if ($Apply -and $PSCmdlet.ShouldProcess($env:COMPUTERNAME,'Disable listed machine-wide TLS suites')) {
 $save = Join-Path $env:TEMP ("tls-order-" + [guid]::NewGuid() + ".txt")
 $suites | Set-Content $save
 Write-Output "Original order in $save"
 foreach ($name in $remove) { Disable-TlsCipherSuite -Name $name }
}
