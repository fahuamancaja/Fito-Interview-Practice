@echo off
echo ========================================
echo    C# Interview Examples Runner
echo ========================================
echo.

echo Building the project...
dotnet build

if %ERRORLEVEL% NEQ 0 (
    echo Build failed! Please check your .NET installation.
    pause
    exit /b 1
)

echo.
echo Build successful! Running the program...
echo.

dotnet run

echo.
echo Program completed. Press any key to exit...
pause > nul 