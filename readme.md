<div align="center">
<img src="docs/logo/applogo.png" width="30%">

![Last Commit](https://img.shields.io/github/last-commit/andreiixedev/ChillControl?style=for-the-badge&logo=git&logoColor=white)
![GitHub License](https://img.shields.io/github/license/andreiixedev/ChillControl?style=for-the-badge&logo=opensourceinitiative&logoColor=white)
![Windows](https://img.shields.io/badge/Platform-Windows-0078D4?style=for-the-badge&logo=windows&logoColor=white)
![WinUI 3](https://img.shields.io/badge/UI-WinUI%203-0078D4?style=for-the-badge&logo=windows&logoColor=white)
![CSharp](https://img.shields.io/badge/Language-C%23-512BD4?style=for-the-badge&logo=csharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)

# ChillControl 2.1 (WinUI 3)
</div>


A modern rewrite of **Antec ChillControl V 1.2.0.0 (2011)**, built with WinUI 3 and the Windows App SDK, for Asetek-based liquid cooling systems.

ChillControl communicates using the exact original USBXpress protocol, keeping the existing `SiUSBXp.dll` library and `AseUSBCC` driver completely unchanged. Only the application frontend and supporting software have been rewritten.

![Dashboard](docs/screenshots/dashboard.png)

## Table of Contents

- [Installation](#installation)
- [Requirements](#requirements)
- [Quick Start](#quick-start)
- [USB Driver Installation](#usb-driver-installation)
- [Firmware Update](#firmware-update)
- [Data Storage](#data-storage)
- [Building from Source](#building-from-source)
- [Original Decompiled Source Reference](#original-decompiled-source-reference)
- [Technical Notes](#technical-notes)
- [Known Limitations](#known-limitations)
- [Credits and Disclaimer](#credits-and-disclaimer)

## Installation

The recommended installation method is the full installer:

**`ChillControl-Setup-2.1.0.exe`**

1. Double-click the installer.
2. Accept the **UAC** prompt (administrator privileges are required for driver installation).
3. Choose the installation directory (default: `C:\Program Files\ChillControl`).
4. Leave **Desktop shortcut** enabled if you want a desktop shortcut.
5. Once installation is complete, the application and USB driver are ready to use.

The installer handles everything:

- Installs the self-contained application into `Program Files\ChillControl`.
- Installs the USB driver using `pnputil` (the original signed 2011 driver package, unchanged).
- Creates Start Menu shortcuts and an optional desktop shortcut.
- Registers the application in **Apps & features**, with its own uninstaller.
- During uninstallation, stops the application, removes the driver and deletes application files.

### Silent Installation

For automated deployment:

```bat
ChillControl-Setup-2.1.0.exe /S
```

### Silent Uninstallation

```bat
"C:\Program Files\ChillControl\Uninstall.exe" /S
```

> **Note:** The installer is not signed with a commercial code-signing certificate. Windows SmartScreen may display a warning on first launch. Select **More info → Run anyway** if you trust the downloaded installer. The included USB driver itself is signed by Asetek (2011).

### Portable Version

If you prefer not to install the application system-wide, use:

`ChillControl-2.1-win-x86.zip`

Alternatively, use the included `dist\` directory.

Extract the archive and run `ChillControl.exe`. The USB driver must be installed separately, once, using:

```bat
Driver\Install-Driver.cmd
```

## Requirements

- **Windows 10 version 1809 (build 17763) or newer**, or Windows 11.
- **AseUSBCC** USB driver (included in the `Driver\` directory).
- **PawnIO** signed sensor driver (installed automatically by the installer) for CPU temperature. If it is missing or cannot be loaded, the CPU card and the CPU tray value stay hidden.
- **Administrator rights.** Reading the CPU thermal sensor requires kernel-level MSR access. ChillControl therefore runs elevated; the optional logon task is registered with the highest run level so Windows does not show a UAC prompt at startup.
- `SiUSBXp.dll` (included alongside the executable).
- **x86 application architecture**, required because the original USBXpress DLL is 32-bit.
- No separate .NET installation is required. The application is self-contained and includes the Windows App SDK runtime.

## Quick Start

1. Run `ChillControl-Setup-2.1.0.exe` (recommended), or install the driver separately and use the portable version.
2. Connect your liquid cooler to a USB port.
3. Launch **ChillControl** from the Start Menu, desktop shortcut or directly through `ChillControl.exe`.

### Command-Line Arguments

| Argument | Description |
| --- | --- |
| `--demo` / `-debug` | Starts the application in demo mode with simulated telemetry. No hardware required. |
| `--minimized` / `-minimized` | Starts the application directly in the notification area. |

ChillControl supports a single running instance. If another instance is launched, a notification is displayed and the newly launched process exits.

## USB Driver Installation

The package includes the original **Silicon Labs USBXpress 3.1** driver (x64), repackaged by Asetek in 2011.

Included driver files:

- `AseUSBCC.inf`
- `aseusbcc.cat` (Asetek-signed, cross-signed catalog)
- `x64\AseUSBCC.sys`
- `x64\SiLib.sys`

The original driver binaries are unmodified because the catalog signature covers these exact files.

### Automatic Installation (Recommended)

Right-click:

`Driver\Install-Driver.cmd`

Select **Run as administrator**.

Alternatively, use the **Settings → USB driver** page and click **Install / repair driver**. The application requests administrator privileges through UAC.

The installation script:

1. Checks for administrator privileges and requests elevation if necessary.
2. Verifies that the required driver files are present and checks for the device (VID `2433`, PID `B111`).
3. Installs the driver package using `pnputil /add-driver ... /install`.
4. Rescans connected devices and, if necessary, asks Windows to bind the driver to the cooler.
5. Displays the installation result and writes a log to `%TEMP%\ChillControl-driver.log`.

### Driver Verification and Removal

The following scripts are also included:

```bat
Driver\Check-Driver.cmd
Driver\Uninstall-Driver.cmd
```

The same operations are available through **Settings → USB driver**.

### Manual Installation (Device Manager)

1. Open **Device Manager**.
2. Locate the unknown device or **Antec CC** (VID `2433`, PID `B111`).
3. Right-click it and select **Update driver**.
4. Choose **Browse my computer for drivers**.
5. Select the `Driver` directory from the application package.
6. Accept the installation and restart Windows if requested.

> **Driver compatibility notes:**
>
> - The included driver is x64 only. The x86 application runs on 64-bit Windows, and application architecture does not need to match driver architecture.
> - The original 2011 cross-signed driver signature is generally still accepted on Windows 10/11 configurations that permit it. Test-signing is usually not required.
> - Systems with strict **Memory Integrity (HVCI)** settings or other driver security policies may block the legacy driver.
> - If the driver is blocked, a modern WinUSB-based driver would be the appropriate long-term solution. Do not disable Windows security protections just to load the legacy driver.

## Firmware Update

The included firmware file is:

`Firmware\Antec_CC_1_0.hex`

The original bootloader utility is:

`USBBootloader.exe`

To update the firmware:

1. Close any other applications that may be communicating with the cooler.
2. Open the **Firmware** page in ChillControl.
3. Click **Enter firmware update mode**.
4. Click **Launch USBBootloader**.
5. Select the `.hex` firmware file from the `Firmware` directory and follow the bootloader instructions.
6. Do not disconnect the cooler while firmware is being written.

> **Warning:** Firmware updates involve a risk of rendering the device unusable. Interrupting the update process may leave the cooler stuck in bootloader mode.


### Screenshots

**Fan & Pump**

![Fan & Pump](docs/screenshots/fan-pump.png)

**Graphs**

![Graphs](docs/screenshots/graphs.png)

**About**

![About](docs/screenshots/about.png)

## Data Storage

All application settings and logs are stored in:

```text
%LOCALAPPDATA%\ChillControl\
├── settings.json
└── logs\
    ├── chillcontrol-YYYYMMDD.log
    └── errors.log
```

Settings are stored in a standard JSON file and can be edited manually.

Invalid values are normalized automatically when the application starts.

## Building from Source

### Requirements

- **.NET 8 SDK**
- Windows 10/11 x64

### Build Command

Run the following command from the repository root:

```powershell
dotnet build .\src\ChillControl\ChillControl.csproj -c Release -p:Platform=x86
```

Expected output:

```text
src\ChillControl\bin\x86\Release\net8.0-windows10.0.19041.0\win-x86\ChillControl.exe
```

### Dependencies and Configuration

The project uses:

- `Microsoft.WindowsAppSDK` 1.8
- `Microsoft.Windows.SDK.BuildTools` 10.0.26100
- `System.Management` 8.0
- `TargetFramework`: `net8.0-windows10.0.19041.0`
- `TargetPlatformMinVersion`: `10.0.17763.0`
- `WindowsPackageType=None` (unpackaged application)
- `WindowsAppSDKSelfContained=true`
- `SelfContained=true`
- `PlatformTarget=x86` (required by the original `SiUSBXp.dll`)

The prebuilt Release output is already available in `dist\`. You can copy this directory anywhere and launch `ChillControl.exe` directly. The portable build still needs the signed PawnIO driver for CPU temperature; `dist\PawnIO_setup.exe` installs it (`PawnIO_setup.exe -install -silent` from an elevated prompt). Without PawnIO, the cooler works normally and the CPU card/tray value stay hidden.

### Building the Installer

The NSIS installer uses the prebuilt application files from `dist\`.

Install NSIS 3 or download a portable version, then run:

```powershell
makensis /V3 installer\ChillControl.nsi
```

The resulting installer will be:

```text
ChillControl-Setup-2.1.0.exe
```

The NSIS script installs the application into:

`$PROGRAMFILES64\ChillControl`

It also executes:

`Driver\ChillControlDriver.ps1 -Action Install`

installs PawnIO silently when it is not already present, and generates the application uninstaller. PawnIO is shared with other monitoring tools and is deliberately left installed on uninstall.


## Original Decompiled Source Reference

The `reference/decompiled/` directory contains the C# source obtained by decompiling `ChillControl V.exe` using `ilspycmd`. It originates from the original VB.NET project, `LCLC_Functionality`.

This source is preserved **for reference purposes only**, primarily for understanding the original USB protocol, settings model and UI behavior.

The new application does not compile or depend on these files.

Useful reference files include:

- `frmMain.cs` — Main application logic, USB protocol, settings and alarms.
- `USB.cs` — P/Invoke declarations for `SiUSBXp.dll`.
- `define.cs` — Original thresholds and default values.
- `my*Settings.cs` — Original settings model.
- `IniFile.cs` — `CCIVSettings.ini` handling.

## Technical Notes

The original USB protocol was reconstructed from the `ChillControl V.exe` binary.

### USB Communication

- USB packets are **32 bytes**.
- Communication runs at **1 Hz**, using a write-then-read cycle.
- Write command `0x10` — RGB LED color and operating mode.
- Write command `0x12` — User profile configuration (setpoint, sensor input and mode).

### Telemetry Parsing

The original read packet contains the following values:

```csharp
fan1 = data[0] * 256 + data[1];
fan2 = data[8] * 256 + data[9];
liquid = data[10] + data[14] / 10.0;
```

Additional notes:

- **SOUND LEVEL** is estimated from fan RPM using the original formula:

  ```csharp
  rpm * 0.0128 + 12.531
  ```

  It is not measured by a dedicated sound sensor.

- `data[11]` and `data[15]`, corresponding to the second temperature sensor, are not used by the original firmware.

### LCD and RGB Handling

LCD display commands (`0x11`) have been removed from this version.
RGB LED commands are now sent independently of any LCD display functionality.

### Hardware Verification

The application has been tested with a real liquid cooler reporting the USB product string:

`ccv_1.0`

Liquid temperature, fan RPM and pump RPM readings were successfully verified using the original `SiUSBXp.dll` library and `AseUSBCC` driver.

## Known Limitations

- **Unsigned installer:** `ChillControl-Setup-2.1.0.exe` does not have a commercial code-signing certificate, so Windows SmartScreen may display a warning. The included driver is signed.
- **Legacy driver (2011):** The original cross-signed driver may be blocked by strict Memory Integrity (HVCI) configurations or other security policies. Do not disable security protections to force installation.
- **x86 architecture:** The application must run as a 32-bit process to load the original `SiUSBXp.dll`.
- **Non-persistent graph history:** Graph history is stored in memory and is lost when the application closes. CSV logs remain persistent.
- **Firmware updates:** The application relies on the original bootloader utility and does not implement a replacement firmware update protocol.
- **No LCD display:** LCD functionality has been intentionally removed.
- **Fixed channel names:** Fan, Pump, Liquid and Sound names cannot be customized.
- **Demo mode:** Simulated telemetry does not communicate with physical hardware.

## Credits and Disclaimer

The original application, firmware, USB driver and bootloader are the property of **Antec / Asetek**. All Antec and Asetek trademarks belong to their respective owners.
ChillControl is an independent, unofficial interoperability project. It is not affiliated with, endorsed by or supported by Antec, Asetek or Silicon Labs.
This software is provided **AS IS**, without warranties of any kind.

Use of the firmware update functionality and legacy USB driver is entirely at your own risk.