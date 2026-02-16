# Script para probar las 4 APIs - verifica que cada endpoint responde correctamente
$ErrorActionPreference = "Stop"

$script:TotalOk = 0
$script:TotalFail = 0
$script:Resumen = @()

function Test-Api {
    param($Name, $Url, $Description)
    try {
        $r = Invoke-WebRequest -Uri $Url -UseBasicParsing -TimeoutSec 10
        if ($r.StatusCode -eq 200) {
            $script:TotalOk++
            Write-Host "  [OK] $Description" -ForegroundColor Green
            return $true
        } else {
            $script:TotalFail++
            Write-Host "  [FAIL] $Description (HTTP $($r.StatusCode))" -ForegroundColor Red
            return $false
        }
    } catch {
        $script:TotalFail++
        Write-Host "  [FAIL] $Description - $($_.Exception.Message)" -ForegroundColor Red
        return $false
    }
}

Write-Host "`n========================================" -ForegroundColor Cyan
Write-Host "     PRUEBAS DE LAS 4 APIs" -ForegroundColor Cyan
Write-Host "========================================`n" -ForegroundColor Cyan

# 1. Digimon API
Write-Host "--- Digimon API ---" -ForegroundColor Yellow
$d1 = Test-Api "Digimon" "https://digimon-api.vercel.app/api/digimon" "Listar todos los Digimons"
$d2 = Test-Api "Digimon" "https://digimon-api.vercel.app/api/digimon/name/Agumon" "Buscar por nombre (Agumon)"
$d3 = Test-Api "Digimon" "https://digimon-api.vercel.app/api/digimon/level/Rookie" "Buscar por nivel (Rookie)"
$script:Resumen += "Digimon: $(if ($d1 -and $d2 -and $d3) { 'OK - listado, Agumon, Rookie' } else { 'ERROR' })"

# 2. Star Wars API (SWAPI)
Write-Host "`n--- Star Wars API ---" -ForegroundColor Yellow
$s1 = Test-Api "SWAPI" "https://swapi.dev/api/people/" "Listar personas"
$s2 = Test-Api "SWAPI" "https://swapi.dev/api/people/?search=Luke" "Buscar Luke"
$s3 = Test-Api "SWAPI" "https://swapi.dev/api/people/1/" "Personaje ID 1"
$s4 = Test-Api "SWAPI" "https://swapi.dev/api/species/?search=Human" "Especies Human"
$s5 = Test-Api "SWAPI" "https://swapi.dev/api/starships/?search=Falcon" "Nave Falcon"
$script:Resumen += "Star Wars: $(if ($s1 -and $s2 -and $s3 -and $s4 -and $s5) { 'OK - Luke, Human, Falcon' } else { 'ERROR' })"

# 3. Rick and Morty API
Write-Host "`n--- Rick and Morty API ---" -ForegroundColor Yellow
$r1 = Test-Api "RickMorty" "https://rickandmortyapi.com/api/character" "Listar personajes"
$r2 = Test-Api "RickMorty" "https://rickandmortyapi.com/api/character/?name=rick" "Buscar Rick"
$r3 = Test-Api "RickMorty" "https://rickandmortyapi.com/api/character/1" "Personaje ID 1"
$r4 = Test-Api "RickMorty" "https://rickandmortyapi.com/api/character/?species=Human" "Especie Human"
$r5 = Test-Api "RickMorty" "https://rickandmortyapi.com/api/location/?name=Earth" "Ubicacion Earth"
$r6 = Test-Api "RickMorty" "https://rickandmortyapi.com/api/episode/?name=Pilot" "Episodio Pilot"
$script:Resumen += "Rick y Morty: $(if ($r1 -and $r2 -and $r3 -and $r4 -and $r5 -and $r6) { 'OK - Rick, Human, Earth, Pilot' } else { 'ERROR' })"

# 4. REST Countries API
Write-Host "`n--- REST Countries API ---" -ForegroundColor Yellow
$c1 = Test-Api "Countries" "https://restcountries.com/v3.1/region/Europe" "Region Europe"
$c2 = Test-Api "Countries" "https://restcountries.com/v3.1/name/Spain" "Buscar Spain"
$c3 = Test-Api "Countries" "https://restcountries.com/v3.1/capital/Madrid" "Capital Madrid"
$c4 = Test-Api "Countries" "https://restcountries.com/v3.1/currency/EUR" "Moneda EUR"
$script:Resumen += "Countries: $(if ($c1 -and $c2 -and $c3 -and $c4) { 'OK - Europe, Spain, Madrid, EUR' } else { 'ERROR' })"

# Resumen final
Write-Host "`n========================================" -ForegroundColor Cyan
Write-Host "           RESUMEN" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
foreach ($line in $script:Resumen) { Write-Host "  $line" }
Write-Host ""
Write-Host "  Pruebas OK: $script:TotalOk | Fallos: $script:TotalFail" -ForegroundColor $(if ($script:TotalFail -eq 0) { "Green" } else { "Yellow" })
Write-Host ""

if ($script:TotalFail -eq 0) {
    Write-Host "  RESULTADO: TODO CORRECTO" -ForegroundColor Green
} else {
    Write-Host "  RESULTADO: HAY ERRORES - Revisar arriba" -ForegroundColor Red
}
Write-Host "========================================`n" -ForegroundColor Cyan
