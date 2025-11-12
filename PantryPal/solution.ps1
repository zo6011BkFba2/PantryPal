# ================================
# PantryPal Project File Scanner
# ================================

# Parameters
$projectRoot    = $PSScriptRoot
$outputFile     = 'solution.txt'
$homeOutputFile = 'Home.txt'
$maxTokensTotal = 100000
$bufferSize     = 100
$totalTokens    = 0

# Get script file name
$scriptFileName = $MyInvocation.MyCommand.Name

# Define AI-readable extensions
$allowedExtensions = @(
    '.cs', '.razor', '.razor.css',
    '.csproj', '.json', '.xml', '.sql', '.txt',
    '.xaml', '.config', '.html', '.htm',
    '.css', '.js', '.md', '.yml', '.yaml'
)

# Remove output files if they exist
if (Test-Path $outputFile)     { Remove-Item $outputFile -Force }
if (Test-Path $homeOutputFile) { Remove-Item $homeOutputFile -Force }

Write-Host "Starting file scan..." -ForegroundColor Cyan

# Helper function: approximate token count in a line
function Get-TokenCount {
    param($line)
    $words = ($line -split '\s+') | Where-Object { $_ -ne '' }
    $punctCount = ([regex]::Matches($line, '[.,;:!?\-]')).Count
    return $words.Count + $punctCount
}

# Process a single file
function Process-File {
    param($filePath)
    Write-Host "Processing file: $filePath" -ForegroundColor Yellow
    $outputLines = @()
    $outputLines += "`n$filePath"

    try {
        $reader = [System.IO.File]::OpenText($filePath)
    } catch {
        Write-Host "ERROR reading file: $($_.Exception.Message)" -ForegroundColor Red
        return
    }

    while (-not $reader.EndOfStream) {
        $line = $reader.ReadLine()
        $tokenCount = Get-TokenCount $line

        $outputLines += $line
        $script:totalTokens += $tokenCount

        if ($outputLines.Count -ge $bufferSize) {
            if ($filePath -like "*Home.razor") {
                $outputLines | Out-File -FilePath $homeOutputFile -Append -Encoding UTF8
            } else {
                $outputLines | Out-File -FilePath $outputFile -Append -Encoding UTF8
            }
            $outputLines.Clear()
        }
    }

    $reader.Close()

    if ($outputLines.Count -gt 0) {
        if ($filePath -like "*Home.razor") {
            $outputLines | Out-File -FilePath $homeOutputFile -Append -Encoding UTF8
        } else {
            $outputLines | Out-File -FilePath $outputFile -Append -Encoding UTF8
        }
    }
}

# ================================
# Exclusion Filters
# ================================

# Excluded folders (junk, build, IDE, vendor, bootstrap)
$excludedPattern = '\\(bin|obj|lib|node_modules|wwwroot\\lib|wwwroot\\css\\bootstrap|.vs|packages|dist|out|.idea|.vscode)(\\|$)'

# Excluded extensions (binaries, caches, logs, IDE junk)
$excludedExtensions = @(
    '.dll', '.exe', '.pdb', '.cache', '.log',
    '.user', '.suo', '.db', '.ini'
)

# Excluded file name patterns (auto-generated, vendor CSS, local configs)
$excludedFilePatterns = @(
    '.*\.g\.cs$', '.*\.g\.i\.cs$', '.*AssemblyAttributes\.cs$',
    'TemporaryGeneratedFile_.*\.cs$', '.*\.lock\.json$',
    'launchSettings.json',
    'bootstrap.css$', 'bootstrap.min.css$'
)

# Compile regex patterns once
$compiledPatterns = $excludedFilePatterns | ForEach-Object { [regex]$_ }

# ================================
# File Scan
# ================================

$allFiles = Get-ChildItem -Path $projectRoot -Recurse -File |
    Where-Object {
        $_.FullName -notmatch $excludedPattern -and
        $_.Name -ne $scriptFileName -and
        -not ($excludedExtensions -contains $_.Extension.ToLower()) -and
        -not ($compiledPatterns | Where-Object { $_.IsMatch($_.Name) }) -and
        $allowedExtensions -contains $_.Extension.ToLower()
    }

foreach ($file in $allFiles) {
    Process-File $file.FullName
}

# ================================
# Final Diagnostics
# ================================

Write-Host "`n========== Final Diagnostics ==========" -ForegroundColor Cyan
Write-Host "Total Tokens Used: $totalTokens"
Write-Host "Output saved to: $outputFile"
Write-Host "Home.razor output saved to: $homeOutputFile"

if ($totalTokens -gt $maxTokensTotal) {
    Write-Host "`nWARNING: Token limit of $maxTokensTotal exceeded during processing." -ForegroundColor Red
}
