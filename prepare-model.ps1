$ErrorActionPreference='Stop'
$dir=Join-Path $PSScriptRoot 'src/TrustFrame.Course/Model'
New-Item -Type Directory -Force $dir | Out-Null
$base='https://huggingface.co/Xenova/all-MiniLM-L6-v2/resolve/751bff37182d3f1213fa05d7196b954e230abad9'
curl.exe -fLsS "$base/onnx/model_quantized.onnx" -o "$dir/model.onnx"
if($LASTEXITCODE -or (Get-FileHash "$dir/model.onnx").Hash -ne 'afdb6f1a0e45b715d0bb9b11772f032c399babd23bfc31fed1c170afc848bdb1'){throw 'Model download failed'}
curl.exe -fLsS "$base/vocab.txt" -o "$dir/vocab.txt"
if($LASTEXITCODE -or (Get-FileHash "$dir/vocab.txt").Hash -ne '07ECED375CEC144D27C900241F3E339478DEC958F92FDDBC551F295C992038A3'){throw 'Vocabulary download failed'}
