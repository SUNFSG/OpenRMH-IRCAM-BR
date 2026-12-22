# OpenRMH-IRCAM-BR

**Visualizador de câmeras térmicas USB para Windows, em português do Brasil.**

Edição comunitária independente do [OpenRMH-IRCAM](https://github.com/Cyclotronic/OpenRMH-IRCAM), baseada no IRCAM Thermal Viewer 3.0.0. A versão **3.0.0 PT-BR** prioriza o uso diário, com a interface original simplificada e funções organizadas em duas telas.

[Download da versão mais recente](https://github.com/SUNFSG/OpenRMH-IRCAM-BR/releases/latest) · [Como compilar](pt-br/COMPILAR.md) · [Projeto original](https://github.com/Cyclotronic/OpenRMH-IRCAM)

## Ao vivo

![Tela Ao vivo da edição brasileira com imagem térmica de uma mão, pontos de temperatura e paleta Inferno](pt-br/imagens/ao-vivo.webp)

## Configurações

![Tela de configurações da edição brasileira com InfiRay T2S+ V2 conectada, parâmetros de câmera, captura e registro de atividades](pt-br/imagens/configuracoes.webp)

Capturas reais fornecidas pelo mantenedor da edição brasileira, usando uma InfiRay T2S+ V2. Os valores de configuração exibidos são exemplos da sessão, não recomendações de calibração.

## Principais recursos

- Interface em português do Brasil, com acesso a **Ao vivo** e **Configurações**.
- Visualização térmica em tempo real, paletas de cores e marcações de temperatura máxima, mínima, central e sob o cursor.
- Lembrança do último modelo selecionado e tentativa de conexão automática na abertura, quando o dispositivo é reconhecido.
- Ajuste automático da faixa de cores e calibração de obturador nos modelos que suportam o comando.
- Preferências de visualização preservadas entre sessões.
- Menu do botão direito simplificado: rotação, nitidez e aparência dos marcadores. A assistência de foco por bordas foi removida para evitar sua ativação acidental.
- Captura PNG sem arquivo RAW adicional; gravação de vídeo com configuração inicial de 25 FPS e vídeo RAW desativado.
- Configurações compactas em duas colunas e registro de atividades fixo, oculto na exibição ao vivo.
- Pacote simplificado com bibliotecas necessárias, sem exigir a instalação do Visual Studio para usar o aplicativo.

## Requisitos e uso

- Windows 10 ou 11 de 64 bits e .NET Framework 4.7.2 ou superior.
- Câmera térmica USB compatível com a base [OpenRMH-IRCAM v3.0.0-community.5](https://github.com/Cyclotronic/OpenRMH-IRCAM/releases/tag/v3.0.0-community.5).
- Bibliotecas gráficas e runtime Visual C++ compatíveis.

Na seção **Releases**, escolha o instalador EXE ou extraia todo o ZIP portátil em uma pasta nova. O instalador usa a pasta de programas de 64 bits do Windows (normalmente `C:\Program Files\IRCAM Thermal Viewer`), permite escolher atalhos e registra a desinstalação em Configurações > Aplicativos. Para fixar o aplicativo no menu Iniciar, pesquise pelo nome e escolha **Fixar em Iniciar** com o botão direito. Na versão portátil, abra `IRCAM Thermal Viewer.exe` e mantenha as DLLs ao lado dele. Conecte a câmera, selecione seu modelo em Configurações e clique em Conectar na primeira utilização, se necessário.

A transmissão deverá iniciar automaticamente quando a conexão for estabelecida. Para dispositivos que aparecem como “Camera” ou “USB Camera”, a primeira conexão manual permite associar a identificação USB do modelo. Consulte o [guia de uso da edição brasileira](pt-br/ferramentas/LEIA-ME.txt) para atalhos e detalhes.

## Código e compilação

Este repositório é um fork dedicado às modificações da edição brasileira. O código C++ original fica disponível no [projeto upstream](https://github.com/Cyclotronic/OpenRMH-IRCAM), e a implementação das modificações desta edição está em [pt-br/src](pt-br/src). Ela combina um módulo C# para localização, layout e preferências com uma transformação de IL, que utiliza o binário oficial da **community.5** como entrada. Não é uma recompilação integral do aplicativo C++ e não utiliza o HEAD do upstream como base binária.

O [guia de compilação](pt-br/COMPILAR.md) explica como gerar o executável modificado, com hash da base fixado, e como preparar o pacote. Os scripts e o verificador de integridade estão na pasta [pt-br/ferramentas](pt-br/ferramentas).

## Estado da versão

A revisão publicada 3.0.0 PT-BR (tag `v3.0.0-ptbr.2`) passou por verificações estáticas, de empacotamento e de integridade dos downloads. O mantenedor confirmou o funcionamento da revisão na sua InfiRay T2S+ V2 e a instalação do novo EXE no Windows. O ZIP portátil foi mantido sem alterações; o novo instalador contém os mesmos 17 arquivos do aplicativo. A desinstalação ainda precisa ser validada no Windows. Isso não representa certificação de funcionamento com todos os modelos de câmera. A abertura nativa de alguns drivers pode causar uma breve pausa. Nem todo modelo possui obturador ou oferece o mesmo comando de calibração.

Se encontrar problemas, informe o modelo exato da câmera, a versão do Windows e os sintomas em [Issues](https://github.com/SUNFSG/OpenRMH-IRCAM-BR/issues).

## Créditos e licenças

- **Rune Mark Hansen** — autor do IRCAM Thermal Viewer.
- **Cyclotronic** e colaboradores — edição comunitária OpenRMH-IRCAM.
- **SUNFSG** — mantenedor da edição brasileira, personalizações e capturas.

Esta edição não é uma distribuição oficial do autor original. O upstream declara licença MIT e explica o histórico de autorização no [NOTICE original](https://github.com/Cyclotronic/OpenRMH-IRCAM/blob/main/NOTICE.md). Os avisos de autoria e os termos originais da base estão preservados em [LICENSE](LICENSE) e [NOTICE.md](NOTICE.md), e as licenças de dependências em [pt-br/licencas](pt-br/licencas). O NOTICE é o registro histórico do upstream, não uma lista dos arquivos presentes neste fork. As bibliotecas de terceiros têm licenças próprias; o componente OpenCV/FFmpeg separado utiliza LGPL. Consulte [redistribuição e dependências](pt-br/COMPILAR.md#avisos-para-a-publicação) antes de publicar pacotes binários.


### Fontes de componentes de terceiros

O pacote utiliza o OpenCV 4.9.0 com o módulo de vídeo FFmpeg (LGPL-2.1 ou posterior). A DLL de vídeo foi identificada pelo MD5 oficial do OpenCV 4.9.0; o código-fonte e os scripts correspondentes estão na [revisão c25d753 do opencv_3rdparty](https://github.com/opencv/opencv_3rdparty/tree/c25d75348eb02bda9e802ed02865b8aa27efa40f/sources). Consulte [FFmpeg](https://ffmpeg.org/) e o [guia de compilação e redistribuição](pt-br/COMPILAR.md#avisos-para-a-publicação) para as referências, os hashes e as pendências dos pacotes. O aviso de licença não substitui a disponibilização do código-fonte correspondente.

As bibliotecas do runtime Visual C++ têm termos próprios da Microsoft. O [runtime x64 oficial](https://learn.microsoft.com/pt-br/cpp/windows/latest-supported-vc-redist) pode ser instalado separadamente do Visual Studio. A autorização de redistribuição das DLLs da Microsoft ainda precisa ser confirmada antes de republicar os pacotes que as incluem.
