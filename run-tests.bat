@echo off
setlocal

echo ============================================
echo  CDB Calculator - Testes e Cobertura
echo ============================================
echo.

:: Roda os testes com coleta de cobertura
echo [1/3] Executando testes...
dotnet test --collect:"XPlat Code Coverage" --settings coverage.runsettings
if %ERRORLEVEL% neq 0 (
    echo.
    echo [ERRO] Falha ao executar os testes.
    pause
    exit /b 1
)

echo.
echo [2/3] Gerando relatorio de cobertura...
reportgenerator -reports:"**/coverage.cobertura.xml" -targetdir:"coverage-report" -reporttypes:Html
if %ERRORLEVEL% neq 0 (
    echo.
    echo [ERRO] Falha ao gerar o relatorio. Verifique se o reportgenerator esta instalado:
    echo        dotnet tool install -g dotnet-reportgenerator-globaltool
    pause
    exit /b 1
)

echo.
echo [3/3] Abrindo relatorio no navegador...
start "" "coverage-report\index.html"

echo.
echo ============================================
echo  Concluido com sucesso!
echo ============================================
pause
