param([string]$BaseUrl = 'http://localhost:5097')
$ErrorActionPreference = 'Stop'
$session = New-Object Microsoft.PowerShell.Commands.WebRequestSession
$checks = @(
    @('/', 'class="product-item"', 8),
    @('/shop-list.html', 'class="product-item"', 4),
    @('/product-list.html', 'class="product-item"', 8),
    @('/tab.html', 'role="tabpanel"', 12),
    @('/progress.html', '<progress ', 9),
    @('/accordion.html', '<details ', 12)
)
$assets = @()
foreach ($check in $checks) {
    $page = Invoke-WebRequest -UseBasicParsing -Uri ($BaseUrl + $check[0]) -WebSession $session
    $html = $page.Content
    if ([regex]::Matches($html, $check[1]).Count -ne $check[2]) { throw $check[0] }
    if ([regex]::Matches($html, 'aria-current="page"').Count -ne 1) { throw 'Navigation' }
    if ($check[0] -eq '/') {
        $sections = [regex]::Matches($html, '<section id="([^"]+)"') | ForEach-Object { $_.Groups[1].Value }
        if (($sections -join ',') -ne 'slider,products,about,experts,subscribe,blog,say,instagram') {
            throw 'Home sections'
        }
        if ([regex]::Matches($html, 'data-filter=').Count -ne 7) { throw 'Home filters' }
    } elseif ([regex]::Matches($html, 'class="page-title"').Count -ne 1) {
        throw "Page title $($check[0])"
    }
    $assets += [regex]::Matches($html, '(?:src|href)="(/assets/[^"]+)"') | ForEach-Object { $_.Groups[1].Value }
    Write-Output "PASS $($check[0])"
}
foreach ($asset in ($assets | Sort-Object -Unique)) {
    Invoke-WebRequest -UseBasicParsing -Uri ($BaseUrl + $asset) -Method Head | Out-Null
}
Write-Output 'PASS assets'
$token = [regex]::Match($html, 'name="__RequestVerificationToken"[^>]*value="([^"]+)"').Groups[1].Value
$expected = 0
foreach ($delta in 1,1,-1,-1) {
    $body = @{ __RequestVerificationToken = $token; productId = 1; delta = $delta }
    $cart = Invoke-RestMethod -Uri "$BaseUrl/cart" -Method Post -WebSession $session -Body $body
    $expected = [int]$expected + $delta
    if ($cart.count -ne $expected -or $cart.total -ne (349 * $expected)) { throw 'Cart' }
}
Write-Output 'PASS cart'
foreach ($path in 'cart','subscriptions') {
    $invalid = if ($path -eq 'cart') { @{ productId = 1; delta = 1 } } else { @{ email = 'bad'; __RequestVerificationToken = $token } }
    try {
        Invoke-WebRequest -UseBasicParsing -Uri "$BaseUrl/$path" -WebSession $session -Method Post -Body $invalid
        throw "Accepted invalid request $path"
    } catch {
        if ($_.Exception.Response.StatusCode -ne 400) { throw }
    }
}
Write-Output 'PASS validation'
