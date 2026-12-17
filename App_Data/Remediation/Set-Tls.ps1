[CmdletBinding(SupportsShouldProcess, DefaultParameterSetName='Preview')]
param(
    [Parameter(Mandatory,ParameterSetName='Apply')][switch]$Apply,
    [Parameter(Mandatory,ParameterSetName='Restore')][string]$Restore,
    [Parameter(Mandatory,ParameterSetName='Verify')][switch]$Verify
)
$ErrorActionPreference = 'Stop'
$pattern = '^TLS_RSA_|_CBC_'
function Get-OrderedTlsNames {
    (Get-TlsCipherSuite).Name | Where-Object { $_ } | Select-Object -Unique
}
function Assert-TlsOrder($expected) {
    $actual = @(Get-OrderedTlsNames)
    if (($actual -join ',') -ne ($expected -join ',')) {
        throw 'TLS order differs from expected. Review Group Policy and the saved backup.'
    }
}
$names = @(Get-OrderedTlsNames)
if (!$names.Count) { throw 'Cannot read active TLS suite names.' }
$remove = @($names -match $pattern)
$keep = @($names -notmatch $pattern)
$gcm = @($keep -match '^TLS_ECDHE_(RSA|ECDSA)_WITH_AES_(128|256)_GCM_')
$policy = Get-ItemProperty -Path 'HKLM:\SOFTWARE\Policies\Microsoft\Cryptography\Configuration\SSL\00010002' -Name Functions -ErrorAction SilentlyContinue
Write-Output "Host $env:COMPUTERNAME | targeted $($remove.Count) | retained ECDHE-GCM $($gcm.Count)"
$remove
if ($policy.Functions) { throw 'Cipher order is policy-managed. Review the governing policy.' }
if (!$Restore -and !$gcm.Count) { throw 'No ECDHE AES-GCM suites available.' }
if ($Verify) {
    if ($remove.Count) { throw 'Targeted suites remain enabled.' }
    return
}
if (!$Apply -and !$Restore) { return }
if ($Apply -and !$remove.Count) { return }
if ($Restore) {
    $backup = Get-Content -LiteralPath $Restore -Raw | ConvertFrom-Json
    $original = @($backup.Suites)
    if ($backup.HostName -ne $env:COMPUTERNAME -or !$original.Count -or
        ($original -notmatch '^TLS_[A-Za-z0-9_]+$') -or
        (($original -notmatch $pattern) -join ',') -ne ($keep -join ',') -or
        (@($names | Where-Object {$_ -notin $original}).Count)) {
        throw 'Backup is invalid, belongs to another host or unrelated suites changed.'
    }
    if (($names -join ',') -eq ($original -join ',')) { return }
}
if (!$PSCmdlet.ShouldProcess($env:COMPUTERNAME, "Machine-wide TLS cipher order ($($PSCmdlet.ParameterSetName))")) { return }
$id = [Security.Principal.WindowsIdentity]::GetCurrent()
if (!([Security.Principal.WindowsPrincipal]::new($id)).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)) {
    throw 'Run in elevated Windows PowerShell.'
}
if ($Restore) {
    for ($i=0; $i -lt $original.Count; $i++) {
        if ($original[$i] -notin $names) {
            Enable-TlsCipherSuite -Name $original[$i] -Position $i -Confirm:$false
        }
    }
    Assert-TlsOrder $original
    Write-Output 'Original suite order verified.'
    return
}
$folder = Join-Path $env:ProgramData 'EVoucher-TLS'
New-Item -ItemType Directory -Force -Path $folder | Out-Null
$file = Join-Path $folder ("$env:COMPUTERNAME-" + [guid]::NewGuid() + '.json')
@{HostName=$env:COMPUTERNAME; Suites=$names} | ConvertTo-Json | Set-Content -LiteralPath $file -Encoding UTF8
Write-Output "Rollback backup: $file"
$saved = Get-Content -LiteralPath $file -Raw | ConvertFrom-Json
Assert-TlsOrder $saved.Suites
foreach ($suite in $remove) { Disable-TlsCipherSuite -Name $suite -Confirm:$false }
Assert-TlsOrder $keep
Write-Output 'Targeted suites removed. Run -Verify after restart.'

