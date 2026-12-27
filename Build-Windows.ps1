param([Parameter(Mandatory=$true)][string]$SdkPackage,[Parameter(Mandatory=$true)][string]$NuGetExe,[Parameter(Mandatory=$true)][string]$OutputDirectory)
$ErrorActionPreference="Stop"
$root=$PSScriptRoot
if(!(Test-Path -LiteralPath "$root\dist\vendor\pdf\pdf.mjs") -or !(Test-Path -LiteralPath "$root\dist\vendor\fflate\fflate.mjs")){throw 'Prepare and verify pinned vendor dependencies with scripts/prepare-vendor.py before building'}
$csc=Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
function RequireMicrosoft([string]$Path){$signature=Get-AuthenticodeSignature -LiteralPath $Path;if($signature.Status -ne 'Valid' -or $signature.SignerCertificate.Subject -notmatch 'Microsoft'){throw "Invalid Microsoft signature: $Path"}}
RequireMicrosoft $csc; RequireMicrosoft $NuGetExe
$sha=(Get-FileHash -LiteralPath $SdkPackage -Algorithm SHA256).Hash
if($sha -ne 'CE932A5FC2E49A050839434EEC3D31F8FF0B7CB8E2FFCC79CB541B256F4B1F2B'){throw 'WebView2 SDK hash mismatch'}
& $NuGetExe verify -Signatures $SdkPackage -NonInteractive
if($LASTEXITCODE -ne 0){throw 'SDK signature verification failed'}
if(Test-Path -LiteralPath $OutputDirectory){throw 'Output directory must not exist'}
$tmp=Join-Path ([IO.Path]::GetTempPath()) ('ProofPass-SDK-'+[guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $tmp,$OutputDirectory | Out-Null
Copy-Item -LiteralPath $SdkPackage -Destination "$tmp\sdk.zip"
Expand-Archive -LiteralPath "$tmp\sdk.zip" -DestinationPath "$tmp\sdk"
$sdk="$tmp\sdk"; $out=[IO.Path]::GetFullPath($OutputDirectory)
RequireMicrosoft "$sdk\runtimes\win-x64\native\WebView2Loader.dll"
& $csc /nologo /target:winexe /platform:x64 /optimize+ "/out:$out\ProofPass.exe" "/win32icon:$root\windows\proofpass.ico" /reference:System.dll /reference:System.Core.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll "/reference:$sdk\lib\net462\Microsoft.Web.WebView2.Core.dll" "/reference:$sdk\lib\net462\Microsoft.Web.WebView2.WinForms.dll" "$root\windows\ProofPass.cs"
if($LASTEXITCODE -ne 0){throw 'Compiler failed'}
Copy-Item -LiteralPath "$root\dist","$root\windows\proofpass.ico" -Destination $out -Recurse
Copy-Item -LiteralPath "$sdk\lib\net462\Microsoft.Web.WebView2.Core.dll","$sdk\lib\net462\Microsoft.Web.WebView2.WinForms.dll","$sdk\runtimes\win-x64\native\WebView2Loader.dll","$root\README.md","$root\THIRD-PARTY-NOTICES.md","$root\WEBVIEW2-LICENSE.txt","$root\WEBVIEW2-NOTICE.txt" -Destination $out
Get-FileHash -Algorithm SHA256 -LiteralPath "$out\ProofPass.exe"
Write-Output 'Locally compiled unsigned host; do not bypass trust warnings. Keep vendor license/notice files.'
