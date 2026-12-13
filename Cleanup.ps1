if (Test-Path -LiteralPath "./artifacts") {
    Write-Host "Deleting folder: $(Resolve-Path -LiteralPath './artifacts')" -ForegroundColor Yellow
    Remove-Item -LiteralPath "./artifacts" -Recurse -Force -ErrorAction SilentlyContinue
}

Get-ChildItem -Path . -Recurse -Directory -Filter "bin" -Force | ForEach-Object {
    Write-Host "Deleting folder: $($_.FullName)" -ForegroundColor Yellow
    Remove-Item -LiteralPath $_.FullName -Recurse -Force -ErrorAction SilentlyContinue
}

Get-ChildItem -Path . -Recurse -Directory -Filter "obj" -Force | ForEach-Object {
    Write-Host "Deleting folder: $($_.FullName)" -ForegroundColor Yellow
    Remove-Item -LiteralPath $_.FullName -Recurse -Force -ErrorAction SilentlyContinue
}

Write-Host "All artifacts, bin, and obj folders have been deleted." -ForegroundColor Green
