# TestApis.ps1 – Guía de uso

## Abrir el script

Para abrir `TestApis.ps1` en el editor de Cursor:

- Con el archivo visible en el explorador: clic derecho → **Open** o doble clic
- O abrir desde terminal: `code "TestApis.ps1"` (si `code` está en el PATH)

---

## Ejecutar todas las pruebas

Desde la consola integrada de Cursor (Terminal → New Terminal o `Ctrl+ñ`), con la carpeta `Apis` como directorio actual:

```powershell
.\TestApis.ps1
```

Si aparece error de política de ejecución:

```powershell
powershell -ExecutionPolicy Bypass -File .\TestApis.ps1
```

---

## Ejecutar cada API por separado

Puedes probar cada API ejecutando estas llamadas una a una.

### 1. Digimon API

```powershell
Invoke-WebRequest -Uri "https://digimon-api.vercel.app/api/digimon" -UseBasicParsing
Invoke-WebRequest -Uri "https://digimon-api.vercel.app/api/digimon/name/Agumon" -UseBasicParsing
Invoke-WebRequest -Uri "https://digimon-api.vercel.app/api/digimon/level/Rookie" -UseBasicParsing
```

### 2. Star Wars API (SWAPI)

```powershell
Invoke-WebRequest -Uri "https://swapi.dev/api/people/" -UseBasicParsing
Invoke-WebRequest -Uri "https://swapi.dev/api/people/?search=Luke" -UseBasicParsing
Invoke-WebRequest -Uri "https://swapi.dev/api/people/1/" -UseBasicParsing
Invoke-WebRequest -Uri "https://swapi.dev/api/species/?search=Human" -UseBasicParsing
Invoke-WebRequest -Uri "https://swapi.dev/api/starships/?search=Falcon" -UseBasicParsing
```

### 3. Rick and Morty API

```powershell
Invoke-WebRequest -Uri "https://rickandmortyapi.com/api/character" -UseBasicParsing
Invoke-WebRequest -Uri "https://rickandmortyapi.com/api/character/?name=rick" -UseBasicParsing
Invoke-WebRequest -Uri "https://rickandmortyapi.com/api/character/1" -UseBasicParsing
Invoke-WebRequest -Uri "https://rickandmortyapi.com/api/character/?species=Human" -UseBasicParsing
Invoke-WebRequest -Uri "https://rickandmortyapi.com/api/location/?name=Earth" -UseBasicParsing
Invoke-WebRequest -Uri "https://rickandmortyapi.com/api/episode/?name=Pilot" -UseBasicParsing
```

### 4. REST Countries API

```powershell
Invoke-WebRequest -Uri "https://restcountries.com/v3.1/region/Europe" -UseBasicParsing
Invoke-WebRequest -Uri "https://restcountries.com/v3.1/name/Spain" -UseBasicParsing
Invoke-WebRequest -Uri "https://restcountries.com/v3.1/capital/Madrid" -UseBasicParsing
Invoke-WebRequest -Uri "https://restcountries.com/v3.1/currency/EUR" -UseBasicParsing
```

Para ver solo el contenido JSON de una llamada:

```powershell
(Invoke-WebRequest -Uri "URL_AQUI" -UseBasicParsing).Content
```
