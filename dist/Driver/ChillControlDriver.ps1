<#
    ChillControl driver helper.

    The package contains the original Silicon Labs USBXpress 3.1 driver
    (x64), repackaged by Asetek in 2011. The catalog is cross-signed and is
    still accepted by Windows 10/11, so the binaries are left untouched.

    Usage:
        powershell -ExecutionPolicy Bypass -File ChillControlDriver.ps1 -Action Check
        powershell -ExecutionPolicy Bypass -File ChillControlDriver.ps1 -Action Install
        powershell -ExecutionPolicy Bypass -File ChillControlDriver.ps1 -Action Uninstall

    Install and Uninstall request administrator rights automatically.
#>

[CmdletBinding()]
param(
    [ValidateSet('Install', 'Check', 'Uninstall')]
    [string]$Action = 'Check',
    [switch]$Force
)

$ErrorActionPreference = 'Stop'

$script:Dir       = Split-Path -Parent $PSCommandPath
$script:Inf       = Join-Path $script:Dir 'AseUSBCC.inf'
$script:Cat       = Join-Path $script:Dir 'aseusbcc.cat'
$script:DriverX64 = Join-Path $script:Dir 'x64\AseUSBCC.sys'
$script:LibX64    = Join-Path $script:Dir 'x64\SiLib.sys'
$script:LogFile   = Join-Path $env:TEMP 'ChillControl-driver.log'
$script:DevicePattern = 'USB\VID_2433&PID_B111*'
$script:Report    = New-Object System.Collections.Generic.List[string]

function Write-Log {
    param([string]$Message, [string]$Tag = 'INFO')
    $line = '{0} [{1}] {2}' -f (Get-Date -Format 'yyyy-MM-dd HH:mm:ss'), $Tag, $Message
    try { Add-Content -LiteralPath $script:LogFile -Value $line -Encoding UTF8 } catch { }
}

function Add-Report {
    param([string]$Text)
    $script:Report.Add($Text) | Out-Null
    Write-Host $Text
}

function Test-Admin {
    $identity  = [Security.Principal.WindowsIdentity]::GetCurrent()
    $principal = New-Object Security.Principal.WindowsPrincipal($identity)
    return $principal.IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)
}

function Get-PnputilPath {
    # The application is x86, so the PowerShell child may also be 32-bit.
    # In a 32-bit process System32 is redirected to SysWOW64, where pnputil
    # does not exist. Sysnative points back to the real System32.
    $candidates = @()

    if (-not [Environment]::Is64BitProcess -and [Environment]::Is64BitOperatingSystem) {
        $candidates += (Join-Path $env:SystemRoot 'Sysnative\pnputil.exe')
    }

    $candidates += (Join-Path $env:SystemRoot 'System32\pnputil.exe')

    foreach ($candidate in $candidates) {
        if (Test-Path -LiteralPath $candidate) {
            return $candidate
        }
    }

    $command = Get-Command pnputil.exe -ErrorAction SilentlyContinue
    if ($command) {
        return $command.Source
    }

    return 'pnputil.exe'
}

$script:Pnputil = Get-PnputilPath

function Get-ChillDevices {
    $result = @()

    if (Get-Command Get-PnpDevice -ErrorAction SilentlyContinue) {
        $result = @(Get-PnpDevice -PresentOnly -ErrorAction SilentlyContinue |
            Where-Object { $_.InstanceId -like $script:DevicePattern })
    }

    if ($result.Count -eq 0) {
        try {
            $result = @(Get-WmiObject Win32_PnPEntity -ErrorAction SilentlyContinue |
                Where-Object { $_.DeviceID -like $script:DevicePattern } |
                ForEach-Object {
                    [pscustomobject]@{
                        InstanceId   = $_.DeviceID
                        FriendlyName = $_.Name
                        Status       = $_.Status
                        Class        = $_.PNPClass
                        Service      = $null
                    }
                })
        } catch { }
    }

    return $result
}

function Get-ProblemCode {
    param([string]$InstanceId)

    if (Get-Command Get-PnpDeviceProperty -ErrorAction SilentlyContinue) {
        try {
            $property = Get-PnpDeviceProperty -InstanceId $InstanceId -KeyName 'DEVPKEY_Device_ProblemCode' -ErrorAction Stop
            return [int]$property.Data
        } catch { }
    }

    return $null
}

function Get-DriverPackage {
    # Parse pnputil output without relying on localized labels: find the block
    # that mentions aseusbcc.inf and pull the oemNN.inf published name from it.
    $output = (& $script:Pnputil /enum-drivers 2>&1 | Out-String)
    $blocks = $output -split "(`r?`n){2,}"

    foreach ($block in $blocks) {
        if ($block -match '(?i)aseusbcc\.inf') {
            $match = [regex]::Match($block, '(?i)oem\d+\.inf')
            return [pscustomobject]@{
                PublishedName = if ($match.Success) { $match.Value } else { $null }
                Raw           = $block.Trim()
            }
        }
    }

    return $null
}

function Get-InfVersion {
    if (Test-Path -LiteralPath $script:Inf) {
        $match = Select-String -LiteralPath $script:Inf -Pattern '^\s*DriverVer\s*=\s*(.+)$' -ErrorAction SilentlyContinue |
            Select-Object -First 1
        if ($match) {
            return $match.Matches[0].Groups[1].Value.Trim()
        }
    }
    return 'unknown'
}

function Get-CatalogSigner {
    if (Test-Path -LiteralPath $script:Cat) {
        try {
            $signature = Get-AuthenticodeSignature -LiteralPath $script:Cat
            if ($signature.SignerCertificate) {
                $match = [regex]::Match($signature.SignerCertificate.Subject, 'CN=([^,]+)')
                if ($match.Success) {
                    return $match.Groups[1].Value.Trim('"')
                }
            }
        } catch { }
    }
    return 'unknown'
}

function Test-PackageFiles {
    $missing = @()
    foreach ($file in @($script:Inf, $script:Cat, $script:DriverX64, $script:LibX64)) {
        if (-not (Test-Path -LiteralPath $file)) {
            $missing += $file
        }
    }
    return $missing
}

function Invoke-Check {
    $devices = @(Get-ChillDevices)
    $package = Get-DriverPackage

    Add-Report 'ChillControl USB driver'
    Add-Report ('  Package : {0}' -f $(if ($package) { $package.PublishedName } else { 'not installed' }))
    Add-Report ('  Version : {0}' -f (Get-InfVersion))
    Add-Report ('  Signer  : {0}' -f (Get-CatalogSigner))
    Add-Report ('  Files   : {0}' -f $(if ((Test-PackageFiles).Count -eq 0) { 'complete' } else { 'incomplete' }))
    Add-Report ('  OS      : {0} ({1})' -f [Environment]::OSVersion.VersionString, $(if ([Environment]::Is64BitOperatingSystem) { '64-bit' } else { '32-bit' }))
    Add-Report ''

    if ($devices.Count -eq 0) {
        Add-Report '  Device  : not connected'
        Add-Report ''
        Add-Report '  Result  : driver package is installed, but the cooler is not plugged in.'
        return 2
    }

    $healthy = 0
    foreach ($device in $devices) {
        $problem = Get-ProblemCode $device.InstanceId
        $problemText = ''
        if ($null -ne $problem -and $problem -ne 0) {
            $problemText = ' (problem ' + $problem + ')'
        }

        Add-Report ('  Device  : {0}' -f $device.FriendlyName)
        Add-Report ('  Id      : {0}' -f $device.InstanceId)
        Add-Report ('  Status  : {0}{1}' -f $device.Status, $problemText)

        if ($device.Status -eq 'OK') {
            $healthy++
        }
    }

    Add-Report ''
    if ($healthy -gt 0 -and $package) {
        Add-Report '  Result  : OK - the driver is installed and the device is working.'
        return 0
    }

    if (-not $package) {
        Add-Report '  Result  : the driver package is not installed. Run Install-Driver.cmd as administrator.'
        return 3
    }

    Add-Report '  Result  : the driver package is installed, but the device is not working. Run Install-Driver.cmd as administrator, then reconnect the cooler.'
    return 2
}

function Invoke-Install {
    $missing = @(Test-PackageFiles)
    if ($missing.Count -gt 0) {
        foreach ($file in $missing) {
            Add-Report ('[X] Missing file: {0}' -f $file)
            Write-Log ('Missing file: {0}' -f $file) 'ERROR'
        }
        return 1
    }

    if (-not [Environment]::Is64BitOperatingSystem) {
        Add-Report '[X] This driver package is x64 only. It cannot be installed on 32-bit Windows.'
        return 1
    }

    $package = Get-DriverPackage
    if ($package) {
        Add-Report ('[*] Driver package already in the store: {0}' -f $package.PublishedName)
    }

    Add-Report '[*] Installing the driver package...'
    $output = & $script:Pnputil /add-driver $script:Inf /install 2>&1
    $code = $LASTEXITCODE
    foreach ($line in $output) {
        Write-Log ([string]$line)
    }

    # 0 = success, 3010 = reboot required, 259 = package added but nothing to install yet.
    if ($code -ne 0 -and $code -ne 3010 -and $code -ne 259) {
        Add-Report ('[X] pnputil failed with exit code {0}. See {1}' -f $code, $script:LogFile)
        return $code
    }

    Add-Report '[*] Rescanning devices...'
    & $script:Pnputil /scan-devices 2>&1 | ForEach-Object { Write-Log ([string]$_) }
    Start-Sleep -Seconds 2

    $devices = @(Get-ChillDevices)
    if ($devices.Count -eq 0) {
        Add-Report '[-] The cooler is not connected. The driver will be used automatically when it is plugged in.'
        return 0
    }

    foreach ($device in $devices) {
        if ($device.Status -ne 'OK' -and (Get-Command Update-PnpDevice -ErrorAction SilentlyContinue)) {
            $problem = Get-ProblemCode $device.InstanceId
            Add-Report ('[!] {0}: status {1}, problem {2}' -f $device.FriendlyName, $device.Status, $problem)
            Add-Report '[*] Asking Windows to bind the driver to the device...'
            try {
                Update-PnpDevice -InstanceId $device.InstanceId -Confirm:$false -ErrorAction Stop | Out-Null
                Start-Sleep -Seconds 2
            } catch {
                Write-Log ('Update-PnpDevice failed: {0}' -f $_.Exception.Message) 'WARN'
            }
        }
    }

    $devices = @(Get-ChillDevices)
    $healthy = @($devices | Where-Object { $_.Status -eq 'OK' })
    if ($healthy.Count -gt 0) {
        Add-Report ('[OK] Driver installed. Device: {0}' -f $healthy[0].FriendlyName)
        return 0
    }

    Add-Report '[!] The driver package was installed, but the device is not ready yet. Reconnect the cooler or reboot, then run Check-Driver.cmd.'
    return 2
}

function Invoke-Uninstall {
    $package = Get-DriverPackage
    if (-not $package -or -not $package.PublishedName) {
        Add-Report '[-] The driver package is not installed.'
        return 0
    }

    Add-Report ('[*] Removing {0} (aseusbcc.inf)...' -f $package.PublishedName)
    $output = & $script:Pnputil /delete-driver $package.PublishedName /uninstall /force 2>&1
    $code = $LASTEXITCODE
    foreach ($line in $output) {
        Write-Log ([string]$line)
    }

    if ($code -eq 0 -or $code -eq 3010) {
        Add-Report '[OK] Driver removed. Reconnect the cooler to let Windows install it again.'
        return 0
    }

    Add-Report ('[X] pnputil failed with exit code {0}. See {1}' -f $code, $script:LogFile)
    return $code
}

function Invoke-Elevated {
    $arguments = @(
        '-NoProfile',
        '-ExecutionPolicy', 'Bypass',
        '-File', ('"{0}"' -f $PSCommandPath),
        '-Action', $Action
    )
    if ($Force) {
        $arguments += '-Force'
    }

    Write-Host 'Requesting administrator rights...'
    try {
        $process = Start-Process -FilePath 'powershell.exe' -Verb RunAs -ArgumentList $arguments -Wait -PassThru -ErrorAction Stop
        exit $process.ExitCode
    } catch {
        Write-Host 'Administrator rights were not granted.'
        exit 1
    }
}

Write-Log ('Action={0}' -f $Action)

switch ($Action) {
    'Check' {
        $code = Invoke-Check
    }
    default {
        if (-not (Test-Admin)) {
            Invoke-Elevated
        }

        if ($Action -eq 'Install') {
            $code = Invoke-Install
        } else {
            $code = Invoke-Uninstall
        }
    }
}

Write-Log ('Finished with exit code {0}' -f $code)
Write-Host ''
Write-Host ('Log: {0}' -f $script:LogFile)
exit $code
