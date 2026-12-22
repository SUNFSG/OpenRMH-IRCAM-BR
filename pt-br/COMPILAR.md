# Reproduzir as modificações da edição brasileira

Esta documentação descreve o caminho usado para construir a edição brasileira. O executável entregue anteriormente foi criado combinando IL modificado com um módulo C#. O aplicativo não foi compilado integralmente do C++ no Linux. O código de C# e os dados de tradução da revisão final estão em `src/`: os arquivos gerados `Forms.cs`, `Models.cs`, `Messages.cs` e `Link.cs` são as entradas compiladas; não é necessário regenerá-los.

## 1. Obtenha a base exata

Download oficial upstream: [v3.0.0-community.5-win-x64.zip](https://github.com/Cyclotronic/OpenRMH-IRCAM/releases/download/v3.0.0-community.5/OpenRMH-IRCAM-v3.0.0-community.5-win-x64.zip).

SHA-256:

- ZIP original: `0b926e481b3a81757e8d90ec8e6524342b6b3886a49f17de39c0a7b6da6f3794`
- `IRCAM Thermal Viewer.exe` extraído: `55e559bcdec8898f812da3ac8b414dd6dfca1ac63297398f4267e2b29fee47dc`

Use essa versão exata. O script valida o hash antes de modificar o binário; não utilize uma versão mais recente.

## 2. Ferramentas de desenvolvimento

Ambiente Linux com Bash, Mono (mcs e mono), Python 3 e utilitários coreutils. Para gerar o instalador, também é necessário NSIS. As ferramentas de compilação não são exigidas dos usuários finais.

- [dnlib 4.5.0](https://www.nuget.org/packages/dnlib/4.5.0) — extraia o pacote NuGet e use `lib/net45/dnlib.dll`.
- [Microsoft.NETFramework.ReferenceAssemblies.net472 1.0.3](https://www.nuget.org/packages/Microsoft.NETFramework.ReferenceAssemblies.net472/1.0.3) — extraia o pacote NuGet e use a pasta `build/.NETFramework/v4.7.2` de assemblies de referência.

Obtenha as dependências de suas fontes autorizadas. Os pacotes de dependências e os executáveis upstream não estão neste repositório.

## 3. Compile

Dentro de `pt-br/`:

```bash
bash ferramentas/build.sh "/caminho/base/IRCAM Thermal Viewer.exe" \
  "/caminho/dnlib/lib/net45/dnlib.dll" \
  "/caminho/ref/build/.NETFramework/v4.7.2"
```

A saída em `build/bin/` consiste em `IRCAM Thermal Viewer.exe` e `IRCAM.Brasil.dll`. O script compila as entradas C#, aplica a transformação IL, conserva os recursos do binário base e roda `Verify.cs` para checar os metadados, recursos e referência das alterações. A compilação pode produzir outro hash por diferenças de versão de ferramentas, MVID e metadados. Não promete reprodução byte a byte.

## 4. Empacote (opcional)

Verifique primeiro [as condições de redistribuição](#avisos-para-a-publicação). Reúna a pasta da base com as bibliotecas e o runtime VC++ x64 obtidos legitimamente (ou a pasta da edição PT-BR já extraída). Não use fontes desconhecidas de DLLs.

```bash
python3 ferramentas/empacotar.py "/caminho/pasta-com-as-DLLs"
makensis -INPUTCHARSET UTF8 ferramentas/viewer-ptbr.nsi
```

A saída ficará em `build/`. A pasta portátil terá 17 arquivos, com o executável, módulo PT-BR, bibliotecas, documentação e licenças que acompanharam a edição PT-BR. O empacotador copia apenas a lista validada e exige que os arquivos estejam presentes. O NSIS utiliza o ícone original, preservado como recurso de montagem do instalador em `ferramentas/MainIcon.ico`. O instalador EXE usa a pasta Program Files de 64 bits, solicita elevação, permite selecionar atalhos e registra a desinstalação. Não inicia a aplicação com privilégios administrativos. O ZIP continua portátil. Não é necessário manter a árvore de código C++ do fork para aplicar a transformação ou empacotar esta edição.

### Integridade dos arquivos da atualização do instalador

Os seguintes hashes identificam o instalador testado e o ZIP portátil já publicado, que permanece inalterado. Os hashes da base upstream na seção 1 não mudam.

| Arquivo | SHA-256 |
|---|---|
| `IRCAM-3.0.0-ptBR-Win64.exe` | `94abd4b28a4128f1861ea95f86c0deb3043f9bdbfce32ec0cc2a27a93a63ca30` |
| `IRCAM-3.0.0-ptBR-Win64.zip` | `5fe296973a8ac3439a8767c7d7db53797f877336111647a8dcf1aa6dbe1c1b51` |

Para verificar no Windows, use `Get-FileHash -Algorithm SHA256` no PowerShell. Confira também `SHA256SUMS.txt` na release. O código do instalador atualizado está em `ferramentas/viewer-ptbr.nsi`; se os arquivos da release forem substituídos mantendo a tag anterior, os arquivos “Source code” automáticos continuam correspondendo ao commit da tag, não ao instalador novo.

## Verificação

O executável modificado e o módulo PT-BR foram reconstruídos e comparados com os binários da versão entregue, com **zero diferenças no texto das instruções IL dos 4.780 corpos de métodos testados**. O script inclui a verificação estrutural com Verify.cs. O material histórico e os logs de desenvolvimento foram mantidos fora do pacote público para reduzir a quantidade de arquivos. Isso não é uma prova de compatibilidade universal; a versão ainda precisa de testes com outros modelos de câmera no Windows.

## Avisos para a publicação

A edição brasileira deriva da versão comunitária OpenRMH-IRCAM v3.0.0-community.5. Os textos `LICENSE` e `NOTICE.md` do binário base, incluindo o histórico de autorização descrito pelo próprio upstream, estão na raiz do repositório; as licenças de dependências originalmente empacotadas estão na pasta `licencas/`. O NOTICE mantém o contexto histórico do projeto upstream. Não retire os créditos.

### Antes de publicar binários

- Confirme as condições de redistribuição do projeto original, inclusive o histórico de licença documentado no NOTICE upstream.
- OpenCV 4.9.0, GLEW e GLFW têm avisos próprios, preservados conforme os pacotes de origem. A DLL de FFmpeg permanece separada.
- **FFmpeg:** a licença da DLL de vídeo recebida com a base é LGPL segundo o NOTICE upstream. A procedência exata foi identificada (veja abaixo). Disponibilize os fontes correspondentes e os scripts de compilação com a release. A identificação e os textos de licença, isoladamente, não encerram as obrigações de redistribuição.
- **Runtime Visual C++:** os arquivos `concrt140.dll`, `msvcp140.dll`, `vcruntime140.dll` e `vcruntime140_1.dll` da release têm versão 14.44.35211.0. A autorização de redistribuição ainda deve ser confirmada pelas condições da licença do Visual Studio aplicável. Uma alternativa é não empacotar essas DLLs e orientar a instalação do [Microsoft Visual C++ Redistributable x64 oficial](https://learn.microsoft.com/pt-br/cpp/windows/latest-supported-vc-redist), sem instalar o Visual Studio. `stdole.dll` é outro componente Microsoft (assembly 17.0.0.0); sua licença deve ser verificada separadamente ou sua necessidade reavaliada e testada antes de excluí-lo.
- A licença dnlib está preservada para as ferramentas de compilação. Os assemblies de referência do .NET e dnlib são baixados separadamente por quem compila, não fazem parte do pacote binário da edição brasileira.
- O executável não é assinado digitalmente. Não apresente a versão como certificada, assinada ou oficial.

O código e a documentação podem permanecer públicos separadamente dos downloads. A revisão técnica v3.0.0-ptbr.2 foi publicada; o novo instalador foi testado pelo mantenedor, e as bibliotecas continuam as mesmas. Entretanto, as verificações de redistribuição ainda não estão concluídas. Recomenda-se suspender a distribuição dos binários que incluam componentes com condições ainda não comprovadas até concluir as verificações.

### Código-fonte correspondente ao FFmpeg

O arquivo `opencv_videoio_ffmpeg490_64.dll` distribuído na base community.5 e na revisão PT-BR tem:

- MD5: `cb4db51ee9a423e6168b9d08bee61efc` (igual ao valor BIN64 no [ffmpeg.cmake do OpenCV 4.9.0](https://github.com/opencv/opencv/blob/4.9.0/3rdparty/ffmpeg/ffmpeg.cmake)).
- SHA-256: `969a3219854b6b654a7e5a89ccdb87f3cc143af5e43858eea0ad9275237ea406`.
- Versão FFmpeg identificada nas strings do binário: 4.4.4.
- Commit dos binários OpenCV: [fbac408a47977ee4265f39e7659d33f1dfef5216](https://github.com/opencv/opencv_3rdparty/commit/fbac408a47977ee4265f39e7659d33f1dfef5216).
- Commit do material-fonte associado oficialmente pelo OpenCV: [c25d75348eb02bda9e802ed02865b8aa27efa40f](https://github.com/opencv/opencv_3rdparty/tree/c25d75348eb02bda9e802ed02865b8aa27efa40f), branch `ffmpeg/4.x_20231225_src`.
- A pasta `sources` contém `opencv_ffmpeg.tar.xz`, `build` e `opencv`. A árvore possui também `build_update.sh`, os avisos de licença e um submódulo OpenCV fixado em `62f1a7410d5e5e03d6cee5c95549bf61d5ee98db`.

Para disponibilizar uma cópia do material-fonte na própria release sem poluir o código PT-BR, use Git no PowerShell em uma pasta de trabalho separada (não dentro do fork):

```powershell
git clone --depth 1 --single-branch --branch ffmpeg/4.x_20231225_src https://github.com/opencv/opencv_3rdparty.git opencv-ffmpeg-fontes
cd opencv-ffmpeg-fontes
git rev-parse HEAD
```

O commit exibido deve ser exatamente `c25d75348eb02bda9e802ed02865b8aa27efa40f`. Confira o conteúdo de `sources`, os scripts, as licenças e as dependências-fonte necessárias. Preserve-os sem remover avisos. Gere o arquivo:

```powershell
git archive --format=zip --output="../OpenCV-FFmpeg-4.9.0-Fontes.zip" HEAD sources build_update.sh license.txt readme.txt .gitmodules
cd ..
```

O arquivo evita incluir novamente as DLLs do diretório `ffmpeg`. O Git archive não inclui conteúdo de submódulos; por isso, preserve também a referência do OpenCV no commit fixado e forneça o código desse commit quando necessário para reconstruir o módulo. O material ainda deve ser conferido quanto à completude, inclusive o código das dependências utilizadas pelo build, antes de considerá-lo correspondente e completo. Anexe-o à release com os demais downloads e mantenha um link ao arquivo na descrição e no README. Veja o [checklist oficial do FFmpeg](https://ffmpeg.org/legal.html).

Referências:

- [NOTICE original OpenRMH-IRCAM](https://github.com/Cyclotronic/OpenRMH-IRCAM/blob/main/NOTICE.md).
- [FFmpeg: licença e checklist](https://ffmpeg.org/legal.html).
- [Microsoft: Redistribute Visual C++ files](https://learn.microsoft.com/en-us/cpp/windows/redistributing-visual-cpp-files).
- [OpenCV 4.9.0](https://github.com/opencv/opencv/tree/4.9.0).

Este documento é uma lista de verificações técnicas e de atribuição, não uma certificação jurídica.
