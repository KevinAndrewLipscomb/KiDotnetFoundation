# Derived from KiZeroBuild/0build.ps1
#
# Remove unneeded lines.
#
Write-Host ""
Write-Host "*"
Write-Host "* Make sure any instance of Visual Studio that has touched ki.sln has been shut down."
Write-Host "*"
Pause
Write-Host ""
Write-Host "OPERATING AT LOCAL ENVIRONMENT LEVEL..."
Write-Host ""
Write-Host "-- Running dotnet nuget locals all --clear"
Write-Host ""
& dotnet nuget locals all --clear
Write-Host ""
Write-Host "-- Running npm cache clean -f"
  # Notwithstanding official documentation saying this is unneeded, it keeps the project's package-lock.json consistent.  See
  # https://github.com/npm/cli/issues/4263 .
Write-Host ""
npm cache clean --force
Write-Host ""
Write-Host "OPERATING AT SOLUTION LEVEL..."
Write-Host ""
$removalTargets =
  "*.*proj.user",
  ".vs",
  "bin",
  "lib",
  "node_modules",
  "obj",
  "package-lock.json",
  "packages"
Write-Host "-- Searching for these removal targets: $removalTargets"
$derivedItems = Get-ChildItem -Recurse -Force | Where-Object Name -in $removalTargets
if ($derivedItems.Length -eq 0)
  {
  Write-Host "No derived items found."
  }
else
  {
  Write-Host "-- Removing derived items..."
  $derivedItems | Get-Item -ErrorAction:SilentlyContinue | Remove-Item -Recurse -Force
  }
Write-Host ""
Write-Host "*"
Write-Host "* ki.sln will now open in Visual Studio. Manually launch a Build Solution operation."
Write-Host "*"
Pause
Invoke-Item ki.sln
