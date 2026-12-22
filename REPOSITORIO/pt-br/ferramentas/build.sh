#!/usr/bin/env bash
set -euo pipefail
if [ "$#" -ne 3 ]; then
  echo "Uso: bash ferramentas/build.sh '/caminho/IRCAM Thermal Viewer.exe' '/caminho/dnlib.dll' '/caminho/v4.7.2'" >&2
  exit 2
fi
BASE="$(realpath "$1")"
DNLIB="$(realpath "$2")"
REF="$(realpath "$3")"
HERE="$(cd "$(dirname "$0")/.." && pwd)"
MCS="${MCS:-mcs}"
MONO="${MONO:-mono}"
expected=55e559bcdec8898f812da3ac8b414dd6dfca1ac63297398f4267e2b29fee47dc
actual="$(sha256sum "$BASE" | cut -d ' ' -f1)"
[ "$actual" = "$expected" ] || { echo "Base incompatível: use v3.0.0-community.5 (SHA-256 errado)." >&2; exit 1; }
[ -f "$DNLIB" ] && [ -f "$REF/mscorlib.dll" ] || { echo "Dependências não encontradas." >&2; exit 1; }
mkdir -p "$HERE/build/work" "$HERE/build/bin"
cd "$HERE/build/work"
cp "$HERE"/src/*.cs "$HERE"/src/*.tsv "$HERE"/src/*.txt .
refs=(-nostdlib -noconfig -r:"$REF/mscorlib.dll" -r:"$REF/System.dll" -r:"$REF/System.Drawing.dll" -r:"$REF/System.Windows.Forms.dll")
"$MCS" -target:library -optimize+ "${refs[@]}" -out:IRCAM.Brasil.dll Brasil.cs Messages.cs Models.cs Camera.cs Layout.cs Preferences.cs Startup.cs
"$MCS" -target:library -optimize+ -platform:x64 "${refs[@]}" Forms.cs
"$MCS" -r:"$DNLIB" -r:System.Drawing -r:System.Windows.Forms Link.cs
export MONO_PATH="$(dirname "$DNLIB")${MONO_PATH:+:$MONO_PATH}"
"$MONO" Link.exe "$BASE" "$HERE/build/bin/IRCAM Thermal Viewer.exe"
cp IRCAM.Brasil.dll "$HERE/build/bin/"
"$MCS" -r:"$DNLIB" "$HERE/ferramentas/Verify.cs" -out:Verify.exe
"$MONO" Verify.exe "$BASE" "$HERE/build/bin/IRCAM Thermal Viewer.exe"
echo "Arquivos gerados em $HERE/build/bin. Para executar no Windows, use as dependências da base e o runtime VC++ autorizado."
