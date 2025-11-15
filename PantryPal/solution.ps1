# ================================
# PantryPal Project File Scanner (Chunked Output by Token Interval) — Fixed
# ================================

# Parameters
$projectRoot     = $PSScriptRoot
$outputBaseName  = 'solution'          # Output files: solution_001.txt, solution_002.txt, ...
[int]$tokenInterval   = 10000         # Switch to a new output file after this many tokens
[int]$bufferSize      = 100            # Line buffer for efficient writes
[int]$script:totalTokens = 0           # Global token counter (script-scoped)

# Get script file name
$scriptFileName = $MyInvocation.MyCommand.Name

# Define AI-readable extensions
$allowedExtensions = @(
    '.cs', '.razor', '.razor.css',
    '.csproj', '.json', '.xml', '.sql', '.txt',
    '.xaml', '.config', '.html', '.htm',
    '.css', '.js', '.md', '.yml', '.yaml'
)

# Prepare chunked output management (script-scoped for consistency across functions)
[int]$script:currentChunkIndex = 1
[int]$script:nextIntervalEnd   = $tokenInterval    # First rollover threshold

function Get-ChunkFileName {
    param([int]$index)
    $suffix = '{0:D3}' -f $index
    return "$outputBaseName" + '_' + $suffix + '.txt'
}

# Remove previous chunked outputs (solution_*.txt)
Get-ChildItem -Path $projectRoot -Filter "$outputBaseName*.txt" -File -ErrorAction SilentlyContinue | ForEach-Object {
    Remove-Item $_.FullName -Force -ErrorAction SilentlyContinue
}

Write-Host "Starting file scan..." -ForegroundColor Cyan

# Helper function: approximate token count in a line
function Get-TokenCount {
    param($line)
    $words = ($line -split '\s+') | Where-Object { $_ -ne '' }
    $punctCount = ([regex]::Matches($line, '[.,;:!?\-]')).Count
    return [int]($words.Count + $punctCount)
}

# Process a single file (writes entirely to the current chunk file; chunk may advance AFTER the file finishes)
function Process-File {
    param($filePath)

    $currentOutputFile = Get-ChunkFileName -index $script:currentChunkIndex
    Write-Host "Processing file: $filePath -> $currentOutputFile" -ForegroundColor Yellow

    $outputLines = @()
    $outputLines += "`n$filePath"

    # Track tokens before processing this file to detect interval crossings robustly
    [int]$tokensBeforeFile = $script:totalTokens

    try {
        $reader = [System.IO.File]::OpenText($filePath)
    } catch {
        Write-Host "ERROR reading file: $($_.Exception.Message)" -ForegroundColor Red
        return
    }

    while (-not $reader.EndOfStream) {
        $line = $reader.ReadLine()
        [int]$tokenCount = Get-TokenCount $line

        $outputLines += $line
        $script:totalTokens += $tokenCount

        if ($outputLines.Count -ge $bufferSize) {
            $outputLines | Out-File -FilePath $currentOutputFile -Append -Encoding UTF8
            $outputLines.Clear()
        }
    }

    $reader.Close()

    if ($outputLines.Count -gt 0) {
        $outputLines | Out-File -FilePath $currentOutputFile -Append -Encoding UTF8
        $outputLines.Clear()
    }

    # After finishing THIS file, evaluate if we crossed one or more token intervals.
    # This ensures no mid-file splits. Use a robust loop that advances multiple intervals if needed.
    while ($script:totalTokens -ge $script:nextIntervalEnd) {
        $script:currentChunkIndex += 1
        $script:nextIntervalEnd   += $tokenInterval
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
Write-Host ("Total Tokens Used: {0}" -f $script:totalTokens)
Write-Host ("Token Interval: {0}" -f $tokenInterval)
Write-Host ("Next Interval End: {0}" -f $script:nextIntervalEnd)
Write-Host ("Chunks created (up to): {0}" -f $script:currentChunkIndex)
Write-Host ("Output files pattern: {0} ... {1}" -f (Get-ChunkFileName -index 1), (Get-ChunkFileName -index $script:currentChunkIndex))
