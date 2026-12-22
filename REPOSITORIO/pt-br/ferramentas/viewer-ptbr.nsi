Unicode true
!include "MUI2.nsh"
Name "IRCAM Thermal Viewer 3.0.0"
OutFile "../build/IRCAM-3.0.0-ptBR-Win64.exe"
RequestExecutionLevel user
SetCompressor /SOLID lzma
SetCompressorDictSize 32
InstallDir "$DESKTOP\IRCAM Thermal Viewer 3.0.0 PT-BR"
BrandingText "IRCAM Thermal Viewer 3.0.0  |  Windows x64"
VIProductVersion "3.0.0.6"
VIAddVersionKey "ProductName" "IRCAM Thermal Viewer"
VIAddVersionKey "FileDescription" "IRCAM Thermal Viewer - Pacote portátil x64"
VIAddVersionKey "FileVersion" "3.0.0"
VIAddVersionKey "LegalCopyright" "Rune Mark Hansen, Cyclotronic e colaboradores"
!define MUI_ICON "MainIcon.ico"
!define MUI_DIRECTORYPAGE_TEXT_TOP "Escolha uma pasta para extrair o programa e as bibliotecas. Não é necessário instalar o Visual Studio. Para abrir o programa novamente, execute IRCAM Thermal Viewer.exe nessa pasta."
!define MUI_DIRECTORYPAGE_TEXT_DESTINATION "Pasta do programa"
!define MUI_PAGE_HEADER_TEXT "Extrair a versão portátil"
!define MUI_PAGE_HEADER_SUBTEXT "IRCAM Thermal Viewer para Windows de 64 bits"
!define MUI_DIRECTORYPAGE_VERIFYONLEAVE
!define MUI_PAGE_CUSTOMFUNCTION_LEAVE CheckFolder
!insertmacro MUI_PAGE_DIRECTORY
!define MUI_PAGE_HEADER_TEXT "Extraindo os arquivos"
!define MUI_PAGE_HEADER_SUBTEXT "Aguarde a conclusão da extração."
!insertmacro MUI_PAGE_INSTFILES
!define MUI_FINISHPAGE_TITLE "IRCAM Thermal Viewer está pronto"
!define MUI_FINISHPAGE_TEXT "O aplicativo tentará conectar a última câmera selecionada. Se necessário, escolha o modelo em Configurações e clique em Conectar."
!define MUI_FINISHPAGE_RUN "$INSTDIR\IRCAM Thermal Viewer.exe"
!define MUI_FINISHPAGE_RUN_TEXT "Abrir IRCAM Thermal Viewer"
!insertmacro MUI_PAGE_FINISH
!insertmacro MUI_LANGUAGE "PortugueseBR"
Function CheckFolder
    IfFileExists "$INSTDIR\IRCAM Thermal Viewer.exe" 0 done
    MessageBox MB_YESNO|MB_ICONQUESTION|MB_DEFBUTTON2 "Já existe uma versão nesta pasta. Substituir os arquivos do programa?" IDYES done
    Abort
    done:
FunctionEnd
Section
    SetOutPath "$INSTDIR"
    File /r "../build/portable/*"
SectionEnd
