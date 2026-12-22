"""Cria a pasta portable e ZIP a partir de um runtime já obtido legitimamente.
Não baixa nem autoriza a redistribuição de bibliotecas de terceiros.
"""
import argparse
from pathlib import Path
import shutil
import zipfile

p=argparse.ArgumentParser()
p.add_argument("runtime", type=Path, help="pasta com as DLLs e licenças da edição brasileira ou base + VC++")
a=p.parse_args()
here=Path(__file__).resolve().parent.parent
out=here/"build"/"portable"
if out.exists():
    raise SystemExit(f"Remova ou renomeie primeiro a pasta {out}")
runtime_names=["concrt140.dll","glew32.dll","msvcp140.dll","opencv_videoio_ffmpeg490_64.dll",
               "opencv_world490.dll","stdole.dll","vcruntime140.dll","vcruntime140_1.dll"]
binary_names=["IRCAM Thermal Viewer.exe","IRCAM.Brasil.dll"]
inputs=[(a.runtime/name,name) for name in runtime_names]
inputs.extend((here/"build"/"bin"/name,name) for name in binary_names)
inputs.extend((here.parent/name,name) for name in ["LICENSE","NOTICE.md"])
inputs.append((here/"ferramentas"/"LEIA-ME.txt","LEIA-ME.txt"))
for name in ["GLEW-LICENSE.txt","GLFW-LICENSE.md","OpenCV-FFmpeg-LGPL-LICENSE.txt","OpenCV-LICENSE.txt"]:
    inputs.append((here/"licencas"/name,"licenses/"+name))
for src,name in inputs:
    if not src.is_file():raise SystemExit(f"Arquivo obrigatório ausente: {src}")
for src,name in inputs:
    dst=out/name;dst.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(src,dst)
archive=out.parent/"IRCAM-3.0.0-ptBR-Win64.zip"
with zipfile.ZipFile(archive,"w",zipfile.ZIP_DEFLATED,compresslevel=6) as z:
    for src,name in inputs:z.write(out/name,"IRCAM Thermal Viewer 3.0.0 PT-BR/"+name)
with zipfile.ZipFile(archive) as z:
    assert z.testzip() is None and len(z.namelist())==17
print(archive)
