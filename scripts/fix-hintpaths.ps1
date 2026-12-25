<language> scripts/fix-hintpaths.ps1
param(
    [string] $PackagesRoot = 'C:\git\DungeonHackPlayTime - Copy\packages',
    [string] $SearchRoot = '.'
)

$PackagesRoot = [IO.Path]::GetFullPath($PackagesRoot)

Write-Host "Packages root: $PackagesRoot"
Get-ChildItem -Path $SearchRoot -Recurse -Filter *.csproj | ForEach-Object {
    $projFile = $_.FullName
    $projDir = [IO.Path]::GetDirectoryName($projFile)
    $content = Get-Content -Raw -LiteralPath $projFile

    # Regex finds HintPath text containing 'packages' (case-insensitive)
    $pattern = '(?si)(<HintPath>\s*)([^<]*?\\packages\\[^<]*?)(\s*</HintPath>)'
    $modified = $false

    $newContent = [regex]::Replace($content, $pattern, {
        param($m)
        $fullHint = $m.Groups[2].Value.Trim()

        # If already relative and doesn't contain absolute drive spec, leave it
        if ($fullHint -match '^[A-Za-z]:\\') {
            try {
                $absHint = [IO.Path]::GetFullPath($fullHint)
            } catch {
                # try combine with project dir
                $absHint = [IO.Path]::GetFullPath((Join-Path $projDir $fullHint))
            }
        } else {
            $absHint = [IO.Path]::GetFullPath((Join-Path $projDir $fullHint))
        }

        if ($absHint -notlike "*\packages\*") {
            # Not a packages path — keep original
            return $m.Value
        }

        # compute relative path from project directory to the target package file
        $relative = [System.IO.Path]::GetRelativePath($projDir, $absHint)

        # Normalize to backslashes (csproj expects backslashes)
        $relative = $relative -replace '/', '\'

        Write-Host "Patch: $projFile"
        Write-Host "  -> $fullHint"
        Write-Host "  -> $relative"

        $modified = $true
        return $m.Groups[1].Value + $relative + $m.Groups[3].Value
    })

    if ($modified) {
        # backup and write changes
        Copy-Item -LiteralPath $projFile -Destination ($projFile + '.bak') -Force
        Set-Content -LiteralPath $projFile -Value $newContent -Encoding UTF8
        Write-Host "Updated and backed up: $projFile" -ForegroundColor Green
    }
}