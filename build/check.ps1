# Compiles the sample app and prints only compiler errors (CS and RZ) and the build result. Builds run one at a time
# through a named mutex, so several agents can check at once without tripping over the same obj folder. Copy errors
# (MSB3021, MSB3027) only mean the app is running and its exe is locked; the code still compiled.
$mutex = New-Object System.Threading.Mutex($false, "Global\AstraVisualBuild")
[void]$mutex.WaitOne()

try {
    $root = Split-Path -Parent $PSScriptRoot
    $output = & dotnet build (Join-Path $root "samples\AstraVisual.Sample\AstraVisual.Sample.csproj") -nologo -v q 2>&1
    $errors = $output | Select-String -Pattern "error (CS|RZ)\d+" | ForEach-Object { $_.Line.Trim() } | Sort-Object -Unique

    if ($errors.Count -gt 0) {
        $errors
        "COMPILE FAILED: $($errors.Count) error(s)"
        exit 1
    }

    "COMPILE OK (copy errors from a running app, if any, are ignored)"
}
finally {
    $mutex.ReleaseMutex()
}
