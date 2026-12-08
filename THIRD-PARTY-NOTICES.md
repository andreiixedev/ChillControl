# Third-party notices

## PawnIO

ChillControl uses the signed **PawnIO** kernel driver to read the CPU's
model-specific registers (MSRs) without bundling or redistributing Core Temp's
ALSysIO driver.

- Project: <https://pawnio.eu/>
- Source: <https://github.com/namazso/PawnIO>
- Setup bundled with the installer: PawnIO 2.2.0, signed by the PawnIO publisher.
- The PawnIO setup is installed silently only when the driver is missing and is
  not removed by the ChillControl uninstaller, because other monitoring tools
  may share it.

## IntelMSR PawnIO module

`src/ChillControl/Resources/PawnIo/IntelMSR.bin` is the compiled `IntelMSR.p`
module from the PawnIO Modules project.

- Source: <https://github.com/namazso/PawnIO.Modules/blob/main/IntelMSR.p>
- License: GNU Lesser General Public License v2.1 or later. The full text is
  included as `src/ChillControl/Resources/PawnIo/COPYING.txt` and is copied next
  to the application as `PawnIo-COPYING.txt`.
- The module is embedded unmodified. ChillControl only calls its
  `ioctl_read_msr` function with the read-only thermal MSRs `0x19C`, `0x1A2`
  and `0x1B1`.

## LibreHardwareMonitor

The small PawnIO client in `Services/PawnIoDevice.cs` follows the public PawnIO
IOCTL layout also implemented by LibreHardwareMonitor.

- Project: <https://github.com/LibreHardwareMonitor/LibreHardwareMonitor>
- License: Mozilla Public License 2.0.
