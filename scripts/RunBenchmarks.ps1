# Define the relative path to the .csproj file
$projectPath = "..\src\ZeroRedact.Benchmark\ZeroRedact.Benchmark.csproj"

# Get the full path to the .csproj file
$fullProjectPath = Resolve-Path $projectPath

# Resolve the library project before changing directory, so the version can be read from it
$libraryProjectPath = Resolve-Path "..\src\ZeroRedact\ZeroRedact.csproj"

# The JSON results go in benchmarks\<version>\, which GenerateBenchmarkPages.cs reads to
# build the version comparison charts
$versionMatch = Select-String -Path $libraryProjectPath -Pattern '<Version>(.*?)</Version>' | Select-Object -First 1
if ($null -eq $versionMatch) {
    Write-Error "Could not read <Version> from $libraryProjectPath"
    exit 1
}
$version = $versionMatch.Matches[0].Groups[1].Value
Write-Host "Benchmarking version $version"

# Extract the directory containing the .csproj file
$projectDirectory = Split-Path $fullProjectPath

# Navigate to the project directory
Set-Location $projectDirectory

# Run the benchmark
dotnet run -c Release --project $fullProjectPath

# Define the source and destination directories
$sourceDir = "BenchmarkDotNet.Artifacts\results"
$destinationDir = "..\..\benchmarks"

# Ensure the destination directory exists
if (-not (Test-Path -Path $destinationDir)) {
    New-Item -ItemType Directory -Path $destinationDir
}

# Get all .md files from the source directory
$mdFiles = Get-ChildItem -Path $sourceDir -Filter *.md

# Move each .md file to the destination directory, overwriting if it exists
foreach ($file in $mdFiles) {
    $destinationPath = Join-Path -Path $destinationDir -ChildPath $file.Name
    Move-Item -Path $file.FullName -Destination $destinationPath -Force

    # Read the content of the file
    $content = Get-Content -Path $destinationPath

    # Remove all occurrences of "**"
    $updatedContent = $content -replace "\*\*", ""

    # Write the updated content back to the file
    Set-Content -Path $destinationPath -Value $updatedContent
}

# Copy the brief JSON results into the version folder. Simple benchmarks are excluded
# because they compare hand-written implementations against each other, not library
# versions, so they have no place in the version comparison charts.
$versionDestinationDir = Join-Path -Path $destinationDir -ChildPath $version

if (-not (Test-Path -Path $versionDestinationDir)) {
    New-Item -ItemType Directory -Path $versionDestinationDir | Out-Null
}

$jsonFiles = Get-ChildItem -Path $sourceDir -Filter "*-report-brief.json" | Where-Object { $_.Name -notmatch "Simple" }

foreach ($file in $jsonFiles) {
    Copy-Item -Path $file.FullName -Destination $versionDestinationDir -Force
}

Write-Host "Copied $($jsonFiles.Count) JSON files to $versionDestinationDir"

