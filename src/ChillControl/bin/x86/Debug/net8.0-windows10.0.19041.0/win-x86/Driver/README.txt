ChillControl - USB driver
=========================

Continut:
  AseUSBCC.inf       - INF-ul driverului (Silicon Labs USBXpress 3.1, reambalat de Asetek)
  aseusbcc.cat       - semnatura catalogului (Asetek, 2011, cross-signed)
  x64\AseUSBCC.sys   - driver kernel x64
  x64\SiLib.sys      - biblioteca de suport x64

Instalare:
  Click dreapta pe Install-Driver.cmd -> Run as administrator
  sau, dintr-un terminal:
    powershell -ExecutionPolicy Bypass -File ChillControlDriver.ps1 -Action Install

Verificare:
  Check-Driver.cmd

Dezinstalare:
  Uninstall-Driver.cmd

Log:
  %TEMP%\ChillControl-driver.log

Note:
  - Driverul este doar x64. Aplicatia este x86, dar ruleaza pe Windows x64;
    bitness-ul aplicatiei nu are legatura cu bitness-ul driverului.
  - Semnatura din 2011 este cross-signed si este acceptata de Windows 10/11.
    Nu este nevoie de test-signing pe majoritatea sistemelor.
  - Pe sisteme cu Memory Integrity (HVCI) sau politici stricte, driverul vechi
    poate fi blocat. In acest caz este nevoie de un driver modern (WinUSB).
  - Nu modificati AseUSBCC.inf: catalogul semneaza exact acest fisier.
