; Let's go with script for the installer

Unicode true

!include "MUI2.nsh"
!include "LogicLib.nsh"
!include "x64.nsh"
!include "FileFunc.nsh"

!define APP_NAME      "ChillControl"
!define APP_VERSION   "2.1.0"
!define APP_PUBLISHER "ChillControl community rewrite"
!define APP_EXE       "ChillControl.exe"
!define APP_REGKEY    "Software\Microsoft\Windows\CurrentVersion\Uninstall\ChillControl"
!define APP_SOURCE    "..\dist"
!define APP_ICON      "..\src\ChillControl\Assets\app.ico"

Name "${APP_NAME} ${APP_VERSION}"
OutFile "..\ChillControl-Setup-${APP_VERSION}.exe"
InstallDir "$PROGRAMFILES64\${APP_NAME}"
InstallDirRegKey HKLM "Software\${APP_NAME}" "InstallDir"
RequestExecutionLevel admin
SetCompressor /SOLID lzma
SetCompressorDictSize 64

VIProductVersion "2.1.0.0"
VIAddVersionKey "ProductName"     "${APP_NAME}"
VIAddVersionKey "ProductVersion"  "${APP_VERSION}"
VIAddVersionKey "FileVersion"     "2.1.0.0"
VIAddVersionKey "FileDescription" "${APP_NAME} Setup"
VIAddVersionKey "CompanyName"     "${APP_PUBLISHER}"
VIAddVersionKey "LegalCopyright"  "Interoperability rewrite of ChillControl V 1.2.0.0"

; Languages

!define MUI_ABORTWARNING
!define MUI_ICON   "${APP_ICON}"
!define MUI_UNICON "${APP_ICON}"
!define MUI_WELCOMEPAGE_TITLE "${APP_NAME} ${APP_VERSION}"
!define MUI_WELCOMEPAGE_TEXT "$(WELCOME_TEXT)"

!insertmacro MUI_PAGE_WELCOME
!insertmacro MUI_PAGE_COMPONENTS
!insertmacro MUI_PAGE_DIRECTORY
!insertmacro MUI_PAGE_INSTFILES
!insertmacro MUI_PAGE_FINISH

!insertmacro MUI_UNPAGE_CONFIRM
!insertmacro MUI_UNPAGE_INSTFILES
!insertmacro MUI_UNPAGE_FINISH

!insertmacro MUI_LANGUAGE "Romanian"
!insertmacro MUI_LANGUAGE "English"

; ---------------------------------------------------------------------------
; Localized strings
; ---------------------------------------------------------------------------

LangString WELCOME_TEXT ${LANG_ROMANIAN} "Se instaleaza ${APP_NAME} ${APP_VERSION}, driverul USB pentru coolerul Antec ChillControl si driverul semnat PawnIO pentru temperatura CPU.$\r$\n$\r$\nEste necesar Windows 10/11 x64."
LangString WELCOME_TEXT ${LANG_ENGLISH}  "This will install ${APP_NAME} ${APP_VERSION}, the USB driver for the Antec ChillControl cooler and the signed PawnIO driver for CPU temperature.$\r$\n$\r$\nWindows 10/11 x64 is required."

LangString DESC_APP ${LANG_ROMANIAN} "${APP_NAME} si driverul USB (obligatoriu)."
LangString DESC_APP ${LANG_ENGLISH}  "${APP_NAME} and the USB driver (required)."

LangString DESC_DESKTOP ${LANG_ROMANIAN} "Creeaza o scurtatura pe desktop."
LangString DESC_DESKTOP ${LANG_ENGLISH}  "Create a shortcut on the desktop."

LangString DRIVER_FAILED ${LANG_ROMANIAN} "Driverul USB nu a putut fi instalat. Puteti reincerca din aplicatie: Settings > USB driver > Install / repair driver."
LangString DRIVER_FAILED ${LANG_ENGLISH}  "The USB driver could not be installed. You can retry from the application: Settings > USB driver > Install / repair driver."

LangString PAWNIO_FAILED ${LANG_ROMANIAN} "Driverul pentru senzorul de temperatura CPU (PawnIO) nu a putut fi instalat. Temperatura CPU va fi ascunsa pana il instalati de la pawnio.eu."
LangString PAWNIO_FAILED ${LANG_ENGLISH}  "The CPU temperature sensor driver (PawnIO) could not be installed. CPU temperature stays hidden until you install it from pawnio.eu."

LangString REMOVE_SETTINGS ${LANG_ROMANIAN} "Stergeti setarile si logurile ${APP_NAME}?"
LangString REMOVE_SETTINGS ${LANG_ENGLISH}  "Remove ${APP_NAME} settings and telemetry logs?"

; Init

Function .onInit
  ${IfNot} ${RunningX64}
    MessageBox MB_ICONSTOP|MB_OK "ChillControl requires 64-bit Windows because the USB driver is x64."
    Abort
  ${EndIf}

  SetRegView 64
  SetShellVarContext all
FunctionEnd

Function un.onInit
  SetRegView 64
  SetShellVarContext all
FunctionEnd


; Sections

Section "ChillControl (required)" SecApp
  SectionIn RO

  ; Task succesfull
  nsExec::Exec 'taskkill /IM ${APP_EXE} /F'
  Pop $0
  Sleep 500

  SetOutPath "$INSTDIR"
  SetOverwrite on
  File /r "${APP_SOURCE}\*.*"

  WriteUninstaller "$INSTDIR\Uninstall.exe"

  CreateDirectory "$SMPROGRAMS\${APP_NAME}"
  CreateShortcut "$SMPROGRAMS\${APP_NAME}\${APP_NAME}.lnk" "$INSTDIR\${APP_EXE}" "" "$INSTDIR\${APP_EXE}" 0
  CreateShortcut "$SMPROGRAMS\${APP_NAME}\Uninstall ${APP_NAME}.lnk" "$INSTDIR\Uninstall.exe"

  WriteRegStr HKLM "Software\${APP_NAME}" "InstallDir" "$INSTDIR"
  WriteRegStr HKLM "${APP_REGKEY}" "DisplayName"     "${APP_NAME}"
  WriteRegStr HKLM "${APP_REGKEY}" "DisplayVersion"  "${APP_VERSION}"
  WriteRegStr HKLM "${APP_REGKEY}" "Publisher"       "${APP_PUBLISHER}"
  WriteRegStr HKLM "${APP_REGKEY}" "DisplayIcon"     "$INSTDIR\${APP_EXE}"
  WriteRegStr HKLM "${APP_REGKEY}" "InstallLocation" "$INSTDIR"
  WriteRegStr HKLM "${APP_REGKEY}" "UninstallString" '"$INSTDIR\Uninstall.exe"'
  WriteRegStr HKLM "${APP_REGKEY}" "QuietUninstallString" '"$INSTDIR\Uninstall.exe" /S'
  WriteRegDWORD HKLM "${APP_REGKEY}" "NoModify" 1
  WriteRegDWORD HKLM "${APP_REGKEY}" "NoRepair" 1

  ${GetSize} "$INSTDIR" "/S=0K" $0 $1 $2
  IntFmt $0 "0x%08X" $0
  WriteRegDWORD HKLM "${APP_REGKEY}" "EstimatedSize" "$0"

  DetailPrint "Installing the USB driver..."
  nsExec::ExecToLog 'powershell.exe -NoProfile -ExecutionPolicy Bypass -File "$INSTDIR\Driver\ChillControlDriver.ps1" -Action Install'
  Pop $0
  ${If} $0 != 0
  ${AndIf} $0 != 2
    DetailPrint "Driver setup returned code $0."
    MessageBox MB_ICONEXCLAMATION|MB_OK "$(DRIVER_FAILED)$\r$\n$\r$\n(code $0)"
  ${EndIf}

  ; CPU temperature needs the signed PawnIO kernel driver. It is shared with
  ; other monitoring tools, so it is installed only when missing and never
  ; removed by our uninstaller.
  DetailPrint "Checking the CPU sensor driver (PawnIO)..."
  ReadRegStr $0 HKLM "SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\PawnIO" "DisplayVersion"
  ${If} $0 == ""
    IfFileExists "$INSTDIR\PawnIO_setup.exe" 0 pawnio_missing
    DetailPrint "Installing PawnIO..."
    nsExec::ExecToLog '"$INSTDIR\PawnIO_setup.exe" -install -silent'
    Pop $0
    ${If} $0 != 0
      DetailPrint "PawnIO setup returned code $0."
      MessageBox MB_ICONEXCLAMATION|MB_OK "$(PAWNIO_FAILED)$\r$\n$\r$\n(code $0)"
    ${EndIf}
    Goto pawnio_done
    pawnio_missing:
      DetailPrint "PawnIO_setup.exe is missing from the package."
    pawnio_done:
  ${Else}
    DetailPrint "PawnIO $0 is already installed."
  ${EndIf}
SectionEnd

Section "Desktop shortcut" SecDesktop
  CreateShortcut "$DESKTOP\${APP_NAME}.lnk" "$INSTDIR\${APP_EXE}" "" "$INSTDIR\${APP_EXE}" 0
SectionEnd

!insertmacro MUI_FUNCTION_DESCRIPTION_BEGIN
  !insertmacro MUI_DESCRIPTION_TEXT ${SecApp}     "$(DESC_APP)"
  !insertmacro MUI_DESCRIPTION_TEXT ${SecDesktop} "$(DESC_DESKTOP)"
!insertmacro MUI_FUNCTION_DESCRIPTION_END

; Uninstall

Section "Uninstall"
  ; Kill the application
  nsExec::Exec 'taskkill /IM ${APP_EXE} /F'
  Pop $0

  ; Shit clear the driver
  DetailPrint "Removing the USB driver..."
  nsExec::ExecToLog 'powershell.exe -NoProfile -ExecutionPolicy Bypass -File "$INSTDIR\Driver\ChillControlDriver.ps1" -Action Uninstall'
  Pop $0

  Delete "$DESKTOP\${APP_NAME}.lnk"
  Delete "$SMPROGRAMS\${APP_NAME}\${APP_NAME}.lnk"
  Delete "$SMPROGRAMS\${APP_NAME}\Uninstall ${APP_NAME}.lnk"
  RMDir "$SMPROGRAMS\${APP_NAME}"

  DeleteRegValue HKCU "Software\Microsoft\Windows\CurrentVersion\Run" "${APP_NAME}"

  RMDir /r "$INSTDIR"

  DeleteRegKey HKLM "${APP_REGKEY}"
  DeleteRegKey HKLM "Software\${APP_NAME}"

  IfSilent skipSettings
  MessageBox MB_YESNO|MB_ICONQUESTION "$(REMOVE_SETTINGS)" IDNO skipSettings
  RMDir /r "$LOCALAPPDATA\${APP_NAME}"
  skipSettings:
SectionEnd
