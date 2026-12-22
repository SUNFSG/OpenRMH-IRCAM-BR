# Reproduzir as modificações da edição brasileira

Esta documentação descreve o caminho usado para construir a edição brasileira. O executável entregue anteriormente foi criado combinando IL modificado com um módulo C#. O aplicativo não foi compilado integralmente do C++ no Linux. O código de C# e os dados de tradução da revisão final estão em `src/`: os arquivos gerados `Forms.cs`, `Models.cs`, `Messages.cs` e `Link.cs` são as entradas compiladas; não é necessário regenerá-los.

## 1. Obtenha a base exata

Download oficial upstream: [v3.0.0-community.5-win-x64.zip](https://github.com/Cyclotronic/OpenRMH-IRCAM/releases/download/v3.0.0-community.5/OpenRMH-IRCAM-v3.0.0-community.5-win-x64.zip).

SHA-256:

- ZIP original: `0b926e481b3a81757e8d90ec8e6524342b6b3886a49f17de39c0a7b6da6f3794`
- `IRCAM Thermal Viewer.exe` extraído: `55e559bcdec8898f812da3ac8b414dd6dfca1ac63297398f4267e2b29fee47dc`

Use essa versão exata. O script valida o hash antes de modificar o binário; não utilize uma versão mais recente.

## 2. Ferramentas de desenvolvimento

Ambiente Linux com Bash, Mono (mcs e mono), Python 3 e utilitários coreutils. Para gerar o autoextrator, também é necessário NSIS. As ferramentas de compilação não são exigidas dos usuários finais.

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

A saída ficará em `build/`. A pasta portátil terá 17 arquivos, com o executável, módulo PT-BR, bibliotecas, documentação e licenças que acompanharam a edição PT-BR. O empacotador copia apenas a lista validada e exige que os arquivos estejam presentes. O NSIS utiliza o ícone original, preservado como recurso de montagem do autoextrator em `ferramentas/MainIcon.ico`. Não é necessário manter a árvore de código C++ do fork para aplicar a transformação ou empacotar esta edição.

## Verificação

O executável modificado e o módulo PT-BR foram reconstruídos e comparados com os binários da versão entregue, com **zero diferenças no texto das instruções IL dos 4.780 corpos de métodos testados**. O script inclui a verificação estrutural com Verify.cs. O material histórico e os logs de desenvolvimento foram mantidos fora do pacote público para reduzir a quantidade de arquivos. Isso não é uma prova de compatibilidade universal; a versão ainda precisa de testes com outros modelos de câmera no Windows.

## Avisos para a publicação

A edição brasileira deriva da versão comunitária OpenRMH-IRCAM v3.0.0-community.5. Os textos `LICENSE` e `NOTICE.md` do binário base, incluindo o histórico de autorização descrito pelo próprio upstream, estão na raiz do repositório; as licenças de dependências originalmente empacotadas estão na pasta `licencas/`. O NOTICE mantém o contexto histórico do projeto upstream. Não retire os créditos.

### Antes de publicar binários

- Confirme as condições de redistribuição do projeto original, inclusive o histórico de licença documentado no NOTICE upstream.
- OpenCV 4.9.0, GLEW e GLFW têm avisos próprios, preservados conforme os pacotes de origem. A DLL de FFmpeg permanece separada.
- **FFmpeg:** a licença da DLL de vídeo recebida com a base é LGPL segundo o NOTICE upstream. A documentação do FFmpeg orienta disponibilizar o código-fonte correspondente exatamente ao binário distribuído (incluindo eventuais alterações e configuração). Os arquivos de licença por si só não concluem esse requisito. Esta preparação não conseguiu identificar e verificar o código correspondente exato de `opencv_videoio_ffmpeg490_64.dll`; confirme com o fornecedor/upstream e disponibilize o material correspondente antes de publicar o EXE/ZIP.
- **Runtime Visual C++:** confirme a autorização e os termos de redistribuição aplicáveis às DLLs incluídas no pacote. O runtime oficial é obtido pela Microsoft; ser um programa gratuito não elimina os termos de redistribuição.
- A licença dnlib está preservada para as ferramentas de compilação. Os assemblies de referência do .NET e dnlib são baixados separadamente por quem compila, não fazem parte do pacote binário edição brasileira.
- O executável não é assinado digitalmente. Não apresente a versão como certificada, assinada ou oficial.

O código e documentos deste pacote podem ser preparados no fork separadamente dos downloads. Mantenha a release binária como rascunho até resolver as verificações de redistribuição e testes relevantes.

Referências:

- [NOTICE original OpenRMH-IRCAM](https://github.com/Cyclotronic/OpenRMH-IRCAM/blob/main/NOTICE.md).
- [FFmpeg: licença e checklist](https://ffmpeg.org/legal.html).
- [Microsoft: Redistribute Visual C++ files](https://learn.microsoft.com/en-us/cpp/windows/redistributing-visual-cpp-files).
- [OpenCV 4.9.0](https://github.com/opencv/opencv/tree/4.9.0).

Este documento é uma lista de verificações técnicas e de atribuição, não uma certificação jurídica.
