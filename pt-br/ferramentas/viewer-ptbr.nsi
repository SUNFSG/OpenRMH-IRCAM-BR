Unicode true
!include "MUI2.nsh"
!include "x64.nsh"
!define APP "IRCAM Thermal Viewer"
!define APP_EXE "IRCAM Thermal Viewer.exe"
!define REGKEY "Software\Microsoft\Windows\CurrentVersion\Uninstall\OpenRMH-IRCAM-BR"
Name "${APP} 3.0.0 PT-BR"
OutFile "../build/IRCAM-3.0.0-ptBR-Win64.exe"
RequestExecutionLevel admin
SetCompressor /SOLID lzma
SetCompressorDictSize 32
InstallDir "$PROGRAMFILES64\${APP}"
BrandingText "IRCAM Thermal Viewer 3.0.0 | Windows x64"
VIProductVersion "3.0.0.6"
VIAddVersionKey "ProductName" "${APP}"
VIAddVersionKey "FileDescription" "Instalador IRCAM Thermal Viewer PT-BR x64"
VIAddVersionKey "FileVersion" "3.0.0"
VIAddVersionKey "LegalCopyright" "Rune Mark Hansen, Cyclotronic e colaboradores"
!define MUI_ICON "MainIcon.ico"
!define MUI_UNICON "MainIcon.ico"
!define MUI_ABORTWARNING
!define MUI_WELCOMEPAGE_TITLE "Instalar IRCAM Thermal Viewer"
!define MUI_WELCOMEPAGE_TEXT "Este assistente instalará o IRCAM Thermal Viewer 3.0.0 em português do Brasil na pasta de programas de 64 bits do Windows, para todos os usuários.$\r$\n$\r$\nFeche o aplicativo antes de instalar ou atualizar. Clique em Avançar para continuar."
!insertmacro MUI_PAGE_WELCOME
!define MUI_LICENSEPAGE_TEXT_TOP "Leia a licença do projeto. As licenças das dependências também serão instaladas."
!insertmacro MUI_PAGE_LICENSE "../build/portable/LICENSE"
!define MUI_PAGE_HEADER_TEXT "Escolher atalhos"
!define MUI_PAGE_HEADER_SUBTEXT "Selecione os atalhos que deseja criar."
!insertmacro MUI_PAGE_COMPONENTS
!define MUI_PAGE_HEADER_TEXT "Instalando"
!define MUI_PAGE_HEADER_SUBTEXT "Aguarde até a instalação terminar."
!insertmacro MUI_PAGE_INSTFILES
!define MUI_FINISHPAGE_TITLE "Instalação concluída"
!define MUI_FINISHPAGE_TEXT "Abra o IRCAM Thermal Viewer pelo atalho escolhido.$\r$\n$\r$\nPara fixar no menu Iniciar: pesquise IRCAM Thermal Viewer, clique com o botão direito e escolha Fixar em Iniciar.$\r$\n$\r$\nO programa pode ser removido em Configurações > Aplicativos."
!insertmacro MUI_PAGE_FINISH
!insertmacro MUI_UNPAGE_CONFIRM
!insertmacro MUI_UNPAGE_INSTFILES
!insertmacro MUI_LANGUAGE "PortugueseBR"

; Instalação fixa em Program Files x64 do Windows. Não sobrescreve cópia
; independente não registrada; atualiza somente esta edição já instalada.
Function .onInit
  ${IfNot} ${RunningX64}
    MessageBox MB_ICONSTOP "Este programa exige Windows de 64 bits."
    Abort
  ${EndIf}
  SetRegView 64
  SetShellVarContext all
  StrCpy $INSTDIR "$PROGRAMFILES64\${APP}"
  IfFileExists "$INSTDIR\${APP_EXE}" 0 done
  ReadRegStr $0 HKLM "${REGKEY}" "InstallLocation"
  StrCmp $0 "$INSTDIR" upgrade
  MessageBox MB_ICONSTOP "Já existe outra cópia do programa nesta pasta. Mova-a ou desinstale-a antes de continuar."
  Abort
  upgrade:
    ; Testa acesso exclusivo sem modificar o arquivo da aplicação.
    System::Call 'kernel32::CreateFileW(w "$INSTDIR\${APP_EXE}", i 0x40000000, i 0, p 0, i 3, i 0x80, p 0) p.r1'
    StrCmp $1 -1 locked
    System::Call 'kernel32::CloseHandle(p r1)'
    Goto done
  locked:
    MessageBox MB_ICONSTOP "Feche o IRCAM Thermal Viewer antes de atualizar."
    Abort
  done:
FunctionEnd

Section "Programa (obrigatório)" SEC_APP
  SectionIn RO
  SetOutPath "$INSTDIR"
  ClearErrors
  File /r "../build/portable/*"
  IfErrors install_failed
  WriteUninstaller "$INSTDIR\Desinstalar.exe"
  IfErrors install_failed
  WriteRegStr HKLM "${REGKEY}" "DisplayName" "${APP} 3.0.0 PT-BR"
  WriteRegStr HKLM "${REGKEY}" "DisplayVersion" "3.0.0"
  WriteRegStr HKLM "${REGKEY}" "Publisher" "SUNFSG"
  WriteRegStr HKLM "${REGKEY}" "DisplayIcon" "$INSTDIR\${APP_EXE}"
  WriteRegStr HKLM "${REGKEY}" "InstallLocation" "$INSTDIR"
  WriteRegStr HKLM "${REGKEY}" "UninstallString" '$\"$INSTDIR\Desinstalar.exe$\"'
  WriteRegStr HKLM "${REGKEY}" "QuietUninstallString" '$\"$INSTDIR\Desinstalar.exe$\" /S'
  WriteRegStr HKLM "${REGKEY}" "URLInfoAbout" "https://github.com/SUNFSG/OpenRMH-IRCAM-BR"
  WriteRegDWORD HKLM "${REGKEY}" "EstimatedSize" 110000
  WriteRegDWORD HKLM "${REGKEY}" "NoModify" 1
  WriteRegDWORD HKLM "${REGKEY}" "NoRepair" 1
  IfErrors install_failed
  ; Reinstalações respeitam as opções selecionadas nesta execução.
  Delete "$DESKTOP\${APP}.lnk"
  Delete "$SMPROGRAMS\${APP}.lnk"
  Goto installed
  install_failed:
    MessageBox MB_ICONSTOP "Não foi possível concluir a instalação. Verifique o espaço em disco e as permissões."
    Abort
  installed:
SectionEnd

Section "Criar atalho na área de trabalho" SEC_DESKTOP
  SetOutPath "$INSTDIR"
  CreateShortCut "$DESKTOP\${APP}.lnk" "$INSTDIR\${APP_EXE}" "" "$INSTDIR\${APP_EXE}" 0
SectionEnd

Section "Adicionar ao menu Iniciar" SEC_START
  SetOutPath "$INSTDIR"
  CreateShortCut "$SMPROGRAMS\${APP}.lnk" "$INSTDIR\${APP_EXE}" "" "$INSTDIR\${APP_EXE}" 0
SectionEnd

!insertmacro MUI_FUNCTION_DESCRIPTION_BEGIN
  !insertmacro MUI_DESCRIPTION_TEXT ${SEC_APP} "Instala os arquivos do programa na pasta de programas de 64 bits do Windows."
  !insertmacro MUI_DESCRIPTION_TEXT ${SEC_DESKTOP} "Cria um atalho na área de trabalho pública."
  !insertmacro MUI_DESCRIPTION_TEXT ${SEC_START} "Adiciona o aplicativo à lista de programas do menu Iniciar. Você poderá fixá-lo manualmente."
!insertmacro MUI_FUNCTION_DESCRIPTION_END

Function un.onInit
  SetRegView 64
  SetShellVarContext all
  ReadRegStr $0 HKLM "${REGKEY}" "InstallLocation"
  StrCmp $0 "$INSTDIR" 0 invalid
  IfFileExists "$INSTDIR\${APP_EXE}" 0 done
  System::Call 'kernel32::CreateFileW(w "$INSTDIR\${APP_EXE}", i 0x40000000, i 0, p 0, i 3, i 0x80, p 0) p.r1'
  StrCmp $1 -1 locked
  System::Call 'kernel32::CloseHandle(p r1)'
  Goto done
  invalid:
    MessageBox MB_ICONSTOP "A instalação registrada não foi localizada."
    Abort
  locked:
    MessageBox MB_ICONSTOP "Feche o IRCAM Thermal Viewer antes de desinstalar."
    Abort
  done:
FunctionEnd

Section "Uninstall"
  ; Remove somente arquivos do pacote e atalhos que apontam para esta instalação.
  Delete "$DESKTOP\${APP}.lnk"
  Delete "$SMPROGRAMS\${APP}.lnk"
  ClearErrors
  Delete "$INSTDIR\${APP_EXE}"
  Delete "$INSTDIR\IRCAM.Brasil.dll"
  Delete "$INSTDIR\concrt140.dll"
  Delete "$INSTDIR\glew32.dll"
  Delete "$INSTDIR\msvcp140.dll"
  Delete "$INSTDIR\opencv_videoio_ffmpeg490_64.dll"
  Delete "$INSTDIR\opencv_world490.dll"
  Delete "$INSTDIR\stdole.dll"
  Delete "$INSTDIR\vcruntime140.dll"
  Delete "$INSTDIR\vcruntime140_1.dll"
  Delete "$INSTDIR\LEIA-ME.txt"
  Delete "$INSTDIR\LICENSE"
  Delete "$INSTDIR\NOTICE.md"
  Delete "$INSTDIR\licenses\GLEW-LICENSE.txt"
  Delete "$INSTDIR\licenses\GLFW-LICENSE.md"
  Delete "$INSTDIR\licenses\OpenCV-FFmpeg-LGPL-LICENSE.txt"
  Delete "$INSTDIR\licenses\OpenCV-LICENSE.txt"
  IfErrors uninstall_failed
  RMDir "$INSTDIR\licenses"
  Delete "$INSTDIR\Desinstalar.exe"
  DeleteRegKey HKLM "${REGKEY}"
  RMDir "$INSTDIR"
  ; Preferências e capturas do usuário não são excluídas.
  Goto removed
  uninstall_failed:
    MessageBox MB_ICONSTOP "Alguns arquivos não puderam ser removidos. Feche o programa e tente novamente."
    Abort
  removed:
SectionEnd
