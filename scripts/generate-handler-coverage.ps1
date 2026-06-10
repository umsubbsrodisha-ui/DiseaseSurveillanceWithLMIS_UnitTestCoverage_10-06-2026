$cov = Get-ChildItem -Recurse -Filter 'coverage.cobertura.xml' |
    Sort-Object LastWriteTime -Descending |
    Select-Object -First 1

if (-not $cov) {
    Write-Error 'coverage.cobertura.xml not found under workspace'
    exit 1
}

[xml]$xml = Get-Content $cov.FullName -Raw

function Get-AttrDouble($node, $attrName) {
    $value = $node.GetAttribute($attrName)

    if ([string]::IsNullOrWhiteSpace($value)) {
        return 0
    }

    return [double]::Parse(
        $value,
        [System.Globalization.CultureInfo]::InvariantCulture
    )
}

$overallLine = Get-AttrDouble $xml.coverage "line-rate"
$overallBranch = Get-AttrDouble $xml.coverage "branch-rate"

Write-Output "Coverage file: $($cov.FullName)"
Write-Output "Overall - Lines: $('{0:N2}' -f ($overallLine * 100))%  Branches: $('{0:N2}' -f ($overallBranch * 100))%"

$pkgs = @($xml.coverage.packages.package)

$pkg = $pkgs |
    Where-Object { $_.GetAttribute("name") -eq "Surveillance.Application" } |
    Select-Object -First 1

if (-not $pkg) {
    $pkg = $pkgs | Select-Object -First 1
}

$pkgLine = Get-AttrDouble $pkg "line-rate"
$pkgBranch = Get-AttrDouble $pkg "branch-rate"

Write-Output "Package: $($pkg.GetAttribute("name"))"
Write-Output "Package Lines: $('{0:N2}' -f ($pkgLine * 100))%  Branches: $('{0:N2}' -f ($pkgBranch * 100))%"
Write-Output ""

$classes = @($pkg.classes.class)

$handlers = @()

foreach ($c in $classes) {
    $name = $c.GetAttribute("name")

    if ($name -match "Handler") {
        $lineRate = Get-AttrDouble $c "line-rate"
        $branchRate = Get-AttrDouble $c "branch-rate"

        $handlers += [PSCustomObject]@{
            Handler = $name
            File = $c.GetAttribute("filename")
            Lines = "{0:N2}" -f ($lineRate * 100)
            Branches = "{0:N2}" -f ($branchRate * 100)
        }
    }
}

if ($handlers.Count -eq 0) {
    Write-Output "No handlers found."
    exit 0
}

Write-Output "Handler-wise coverage:"
$handlers |
    Sort-Object Handler |
    Format-Table Handler, File, Lines, Branches -AutoSize