:: Last updated: Thursday 3rd December, 2026

@echo off

setlocal EnableExtensions

title Krypton Toolkit Build System

set "REPO_ROOT=%~dp0"
set "VS_VERSION="
set "VS_SCRIPTS_DIR="

goto selectvsversion

:: ===================================================================================================

:selectvsversion
cls

@echo Welcome to the Krypton Toolkit Build system, version: 4.1.
@echo Please select the Visual Studio toolset to target.
echo:
@echo ==============================================================================================
echo:
echo 1. Visual Studio 2022 (Scripts\VS2022)
echo 2. Visual Studio 2026 (Scripts\Current)
echo 3. End
echo:
set /p answer="Enter number (1 - 3): "
if "%answer%"=="1" (goto usevs2022)
if "%answer%"=="2" (goto usevscurrent)
if "%answer%"=="3" (goto exitbuildsystem)

@echo Invalid input, please try again.

pause

goto selectvsversion

:usevs2022
call :configurevsversion VS2022
if errorlevel 1 (goto selectvsversion)
goto mainmenu

:usevscurrent
call :configurevsversion Current
if errorlevel 1 (goto selectvsversion)
goto mainmenu

:configurevsversion
set "VS_VERSION=%~1"
set "VS_SCRIPTS_DIR=%REPO_ROOT%Scripts\%~1"
if not exist "%VS_SCRIPTS_DIR%" (
    echo.
    echo ERROR: Could not find "%VS_SCRIPTS_DIR%".
    echo Please ensure the scripts are available before continuing.
    echo.
    pause
    set "VS_VERSION="
    set "VS_SCRIPTS_DIR="
    exit /b 1
)
echo.
echo Using %VS_VERSION% scripts located at "%VS_SCRIPTS_DIR%".
echo.
exit /b 0

:: ===================================================================================================
:: Workspace clean helpers (use "call :label"; returns via exit /b)

:cleanbinandobj
echo Deleting the 'Bin' folder
if exist "%REPO_ROOT%Bin\" rd /s /q "%REPO_ROOT%Bin"
echo Deleted the 'Bin' folder
echo Deleting the 'Krypton.Docking\obj' folder
if exist "%REPO_ROOT%Source\Krypton Components\Core\Krypton.Docking\obj\" rd /s /q "%REPO_ROOT%Source\Krypton Components\Core\Krypton.Docking\obj"
echo Deleted the 'Krypton.Docking\obj' folder
echo Deleting the 'Krypton.Navigator\obj' folder
if exist "%REPO_ROOT%Source\Krypton Components\Core\Krypton.Navigator\obj\" rd /s /q "%REPO_ROOT%Source\Krypton Components\Core\Krypton.Navigator\obj"
echo Deleted the 'Krypton.Navigator\obj' folder
echo Deleting the 'Krypton.Ribbon\obj' folder
if exist "%REPO_ROOT%Source\Krypton Components\Core\Krypton.Ribbon\obj\" rd /s /q "%REPO_ROOT%Source\Krypton Components\Core\Krypton.Ribbon\obj"
echo Deleted the 'Krypton.Ribbon\obj' folder
echo Deleting the 'Krypton.Toolkit\obj' folder
if exist "%REPO_ROOT%Source\Krypton Components\Core\Krypton.Toolkit\obj\" rd /s /q "%REPO_ROOT%Source\Krypton Components\Core\Krypton.Toolkit\obj"
echo Deleted the 'Krypton.Toolkit\obj' folder
echo Deleting the 'Krypton.Workspace\obj' folder
if exist "%REPO_ROOT%Source\Krypton Components\Core\Krypton.Workspace\obj\" rd /s /q "%REPO_ROOT%Source\Krypton Components\Core\Krypton.Workspace\obj"
echo Deleted the 'Krypton.Workspace\obj' folder
exit /b 0

:cleanlogs
echo Deleting the 'Logs' folder
if exist "%REPO_ROOT%Logs\" rd /s /q "%REPO_ROOT%Logs"
echo Deleted the 'Logs' folder
exit /b 0

:cleanrootbuildlog
echo Deleting the 'build.log' file
del /f "%REPO_ROOT%build.log"
echo Deleted the 'build.log' file
exit /b 0

:: ===================================================================================================

:mainmenu

cls

if "%VS_SCRIPTS_DIR%"=="" (goto selectvsversion)

echo Current Visual Studio target: %VS_VERSION%
echo Script directory..........: %VS_SCRIPTS_DIR%
echo:
echo 1. Clean project
echo 2. Build Krypton Toolkit
echo 3. Create NuGet packages
echo 4. Build and Pack Toolkit
echo 5. Debug project
echo 6. NuGet Tools
echo 7. Create Archives (ZIP/TAR)
echo 8. WebView2 SDK Tools
echo 9. Run unit tests
echo 10. Change Visual Studio target
echo 11. End
echo:
set /p answer="Enter number (1 - 11): "
if "%answer%"=="1" (goto cleanproject)
if "%answer%"=="2" (goto buildproject)
if "%answer%"=="3" (goto createnugetpackages)
if "%answer%"=="4" (goto buildandpacktoolkit)
if "%answer%"=="5" (goto debugproject)
if "%answer%"=="6" (goto nugettools)
if "%answer%"=="7" (goto createarchives)
if "%answer%"=="8" (goto webview2tools)
if "%answer%"=="9" (goto unittestmenu)
if "%answer%"=="10" (goto selectvsversion)
if "%answer%"=="11" (goto exitbuildsystem)

@echo Invalid input, please try again.

pause

goto mainmenu

:buildmenu
cls

echo 1. Build nightly version
echo    a. Rebuild project
echo 2. Build canary version
echo 3. Build RC version (gold)
echo 4. Build stable version
echo 5. Build long term stable version (LTS)
echo 6. Go back to main menu
echo:
set /p answer="Enter number or letter (1 - 6, a - *): "
if "%answer%"=="1" (goto buildnightly)
if /i "%answer%"=="a" (goto rebuildproject)
if "%answer%"=="2" (goto buildcanary)
if "%answer%"=="3" (goto buildrc)
if "%answer%"=="4" (goto buildstable)
if "%answer%"=="5" (goto buildlts)
if "%answer%"=="6" (goto mainmenu)

@echo Invalid input, please try again.

pause

goto buildmenu

:packmenu
cls

echo 1. Pack nightly version
echo 2. Pack canary version
echo 3. Pack RC version (gold)
echo 4. Pack stable version
echo 5. Pack long term stable version (LTS)
echo 6. Go back to main menu
echo:
set /p answer="Enter number (1 - 6): "
if "%answer%"=="1" (goto packnightly)
if "%answer%"=="2" (goto packcanary)
if "%answer%"=="3" (goto packrc)
if "%answer%"=="4" (goto packstable)
if "%answer%"=="5" (goto packltsmenu)
if "%answer%"=="6" (goto mainmenu)

@echo Invalid input, please try again.

pause

goto packmenu

:debugmenu
cls

echo 1. Debug
echo 2. Run TestForm project
echo 3. Debug solution
echo 4. Go back to main menu
echo:
set /p answer="Enter number (1 - 4): "
if "%answer%"=="1" (goto debug)
if "%answer%"=="2" (goto runtestform)
if "%answer%"=="3" (goto debugsolution)
if "%answer%"=="4" (goto mainmenu)

@echo Invalid input, please try again.

pause

goto debugmenu

:buildandpacktoolkitmenu

cls

echo 1. Build and pack nightly
echo 2. Build and pack canary
echo 3. Build and pack RC (gold)
echo 4. Build and pack stable
echo 5. Build and pack long term stable (LTS)
echo 6. Go back to main menu
echo:
set /p answer="Enter number (1 - 6): "
if "%answer%"=="1" (goto buildandpacknightly)
if "%answer%"=="2" (goto buildandpackcanary)
if "%answer%"=="3" (goto buildandpackrc)
if "%answer%"=="4" (goto buildandpackstable)
if "%answer%"=="5" (goto buildandpacklts)
if "%answer%"=="6" (goto mainmenu)

@echo Invalid input, please try again.

pause

goto buildandpacktoolkitmenu

:miscellaneoustasksmenu

cls

echo 1. Install prerequisites
echo 2. Update prerequisites
echo 3. Go to main menu
echo:
set /p answer="Enter number (1 - 3): "
if "%answer%"=="1" (goto installprerequisites)
if "%answer%"=="2" (goto updateprerequisites)
if "%answer%"=="3" (goto mainmenu)

@echo Invalid input, please try again.

pause

goto miscellaneoustasksmenu

:installprerequisites
cls

echo Install prerequisites is not available from this menu yet.
echo.

pause

goto miscellaneoustasksmenu

:updateprerequisites
cls

echo Update prerequisites is not available from this menu yet.
echo.

pause

goto miscellaneoustasksmenu

:: ===================================================================================================

:clearscreen
cls
goto hold

:hold
pause
goto mainmenu

:cleanproject
cls

call :cleanbinandobj
call :cleanlogs

pause

goto mainmenu

:clearproject

call :cleanbinandobj
call :cleanlogs
exit /b 0

:: ===================================================================================================

:buildproject
goto buildmenu

:createnugetpackages
goto packmenu

:debugproject
goto debugmenu

:createarchives
cls

echo 1. Create ZIP archive (Nightly)
echo 2. Create TAR archive (Nightly)
echo 3. Create both ZIP and TAR archives (Nightly)
echo 4. Create ZIP archive (Canary)
echo 5. Create TAR archive (Canary)
echo 6. Create both ZIP and TAR archives (Canary)
echo 7. Create ZIP archive (RC)
echo 8. Create TAR archive (RC)
echo 9. Create both ZIP and TAR archives (RC)
echo 10. Create ZIP archive (Stable)
echo 11. Create TAR archive (Stable)
echo 12. Create both ZIP and TAR archives (Stable)
echo 13. Update NuGet tools
echo 14. Go back to main menu
echo:
set /p answer="Enter number (1 - 14): "
if "%answer%"=="1" (goto createzipnightly)
if "%answer%"=="2" (goto createtarnightly)
if "%answer%"=="3" (goto createallarchivesnightly)
if "%answer%"=="4" (goto createzipcanary)
if "%answer%"=="5" (goto createtarcanary)
if "%answer%"=="6" (goto createallarchivescanary)
if "%answer%"=="7" (goto createziprc)
if "%answer%"=="8" (goto createtarrc)
if "%answer%"=="9" (goto createallarchivesrc)
if "%answer%"=="10" (goto createzipstable)
if "%answer%"=="11" (goto createtarstable)
if "%answer%"=="12" (goto createallarchivesstable)
if "%answer%"=="13" (goto updatenuget)
if "%answer%"=="14" (goto mainmenu)

@echo Invalid input, please try again.

pause

goto createarchives

:: ===================================================================================================

:updatenuget
cls


call "%VS_SCRIPTS_DIR%\update-nuget.cmd"
set "UPDATE_NUGET_EC=%errorlevel%"
if "%UPDATE_NUGET_EC%"=="2" goto mainmenu


pause

goto mainmenu

:: ===================================================================================================

:createzipnightly
cls


call "%VS_SCRIPTS_DIR%\build-nightly.cmd" CreateNightlyZip


pause

goto mainmenu

:createtarnightly
cls


call "%VS_SCRIPTS_DIR%\build-nightly.cmd" CreateNightlyTar


pause

goto mainmenu

:createallarchivesnightly
cls


call "%VS_SCRIPTS_DIR%\build-nightly.cmd" CreateAllArchives


pause

goto mainmenu

:: ===================================================================================================

:createzipcanary
cls


call "%VS_SCRIPTS_DIR%\build-canary.cmd" CreateCanaryZip


pause

goto mainmenu

:createtarcanary
cls


call "%VS_SCRIPTS_DIR%\build-canary.cmd" CreateCanaryTar


pause

goto mainmenu

:createallarchivescanary
cls


call "%VS_SCRIPTS_DIR%\build-canary.cmd" CreateAllCanaryArchives


pause

goto mainmenu

:: ===================================================================================================

:createziprc
cls


call "%VS_SCRIPTS_DIR%\build-release-candidate.cmd" CreateReleaseCandidateZip


pause

goto mainmenu

:createtarrc
cls


call "%VS_SCRIPTS_DIR%\build-release-candidate.cmd" CreateReleaseCandidateTar


pause

goto mainmenu

:createallarchivesrc
cls


call "%VS_SCRIPTS_DIR%\build-release-candidate.cmd" CreateAllReleaseCandidateArchives


pause

goto mainmenu

:: ===================================================================================================

:createzipstable
cls


call "%VS_SCRIPTS_DIR%\build-stable.cmd" CreateReleaseZip


pause

goto mainmenu

:createtarstable
cls


call "%VS_SCRIPTS_DIR%\build-stable.cmd" CreateReleaseTar


pause

goto mainmenu

:createallarchivesstable
cls


call "%VS_SCRIPTS_DIR%\build-stable.cmd" CreateAllReleaseArchives


pause

goto mainmenu

:: ===================================================================================================

:buildandpacktoolkit
goto buildandpacktoolkitmenu

:miscellaneoustasks
goto miscellaneoustasksmenu

:exitbuildsystem
@echo Exiting the build system, have a good day. Bye!

pause

exit

:: ===================================================================================================

:buildnightly
cls


call "%VS_SCRIPTS_DIR%\build-nightly.cmd"
goto buildmenu


:buildcanary
cls


call "%VS_SCRIPTS_DIR%\build-canary.cmd"
goto buildmenu


:buildrc
cls


call "%VS_SCRIPTS_DIR%\build-release-candidate.cmd"
goto buildmenu


:buildinstaller
cls


call "%VS_SCRIPTS_DIR%\build-installer.cmd"
cls
goto buildmenu


:buildstable
cls


call "%VS_SCRIPTS_DIR%\build-stable.cmd"
goto buildmenu

:buildlts
cls

call "%VS_SCRIPTS_DIR%\build-lts.cmd"
goto buildmenu


:: ===================================================================================================

:packnightly
cls


call "%VS_SCRIPTS_DIR%\build-nightly.cmd" Pack
goto packmenu

:packcanary
cls


call "%VS_SCRIPTS_DIR%\build-canary.cmd" Pack
goto packmenu

:packrc
cls


call "%VS_SCRIPTS_DIR%\build-release-candidate.cmd" Pack
goto packmenu

:packinstaller
cls


call "%VS_SCRIPTS_DIR%\build-installer.cmd" Pack
goto packmenu

:packstable
cls

echo 1. Produce 'Lite' stable packages
echo 2. Produce 'full' stable packages
echo 3. Produce 'full/lite' stable packages
echo 4. Go back to main menu
echo:
set /p answer="Enter number (1 - 4): "
if "%answer%"=="1" (goto packstablelite)
if "%answer%"=="2" (goto packstablefull)
if "%answer%"=="3" (goto packstableboth)
if "%answer%"=="4" (goto mainmenu)

@echo Invalid input, please try again.

pause

goto packstable

:packltsmenu

cls

echo 1. Produce 'Lite' LTS packages
echo 2. Produce 'full' LTS packages
echo 3. Produce 'full/lite' LTS packages
echo 4. Go back to main menu

echo:
set /p answer="Enter number (1 - 4): "

if "%answer%"=="1" (goto packltslite)
if "%answer%"=="2" (goto packltsfull)
if "%answer%"=="3" (goto packltsboth)
if "%answer%"=="4" (goto mainmenu)

@echo Invalid input, please try again.

pause

goto packltsmenu

:: ===================================================================================================

:packstablelite
cls


call "%VS_SCRIPTS_DIR%\build-stable.cmd" PackLite
goto packmenu

:packstablefull
cls


call "%VS_SCRIPTS_DIR%\build-stable.cmd" PackAll
goto packmenu

:packstableboth
cls


call "%VS_SCRIPTS_DIR%\build-stable.cmd" Pack
goto packmenu

:packltslite
cls

call "%VS_SCRIPTS_DIR%\build-lts.cmd" PackLite
goto packltsmenu

:packltsfull
cls

call "%VS_SCRIPTS_DIR%\build-lts.cmd" PackAll
goto packltsmenu

:packltsboth
cls

call "%VS_SCRIPTS_DIR%\build-lts.cmd" Pack
goto packltsmenu

:: ===================================================================================================

:debug
cls

call :cleanbinandobj
call :cleanrootbuildlog

cls


call "%VS_SCRIPTS_DIR%\build-nightly.cmd"

goto debugmenu

:: ===================================================================================================

:debugsolution

cls

dotnet build "%REPO_ROOT%Source\Krypton Components\Krypton Toolkit Suite 2022 - VS2022.sln" -c Debug

pause

goto debugmenu

:: ===================================================================================================

:nugettools
cls

echo 1. Update NuGet tools
echo 2. Build and create packages
echo 3. Go back to main menu
echo:
set /p answer="Enter number (1 - 3): "
if "%answer%"=="1" (goto updatenuget)
if "%answer%"=="2" (goto buildandcreatenugetpackages)
if "%answer%"=="3" (goto mainmenu)

@echo Invalid input, please try again.

pause

goto nugettools

:buildandcreatenugetpackages
cls

echo 1. Build nightly packages
echo 2. Build canary packages
echo 3. Build RC packages (gold)
echo 4. Build stable packages
echo 5. Build stable (lite) packages
echo 6. Build LTS packages
echo 7. Go back to main menu
echo:
set /p answer="Enter number (1 - 7): "

if "%answer%"=="1" (goto buildnightlypackages)
if "%answer%"=="2" (goto buildcanarypackages)
if "%answer%"=="3" (goto buildrcpackages)
if "%answer%"=="4" (goto buildstablepackages)
if "%answer%"=="5" (goto buildstablelitepackages)
if "%answer%"=="6" (goto buildltspackages)
if "%answer%"=="7" (goto mainmenu)

@echo Invalid input, please try again.

pause

goto buildandcreatenugetpackages

:: ===================================================================================================

:buildnightlypackages
cls

echo Step 1: Clean

call :cleanbinandobj
call :cleanrootbuildlog

cls

echo Step 2: Build


call "%VS_SCRIPTS_DIR%\build-nightly-custom.cmd"

pause

cls

echo Step 3: Pack

call "%VS_SCRIPTS_DIR%\build-nightly-custom.cmd" Pack

pause

goto buildandcreatenugetpackages

:: ===================================================================================================

:buildcanarypackages
cls

echo Step 1: Clean

call :cleanbinandobj
call :cleanrootbuildlog

cls

echo Step 2: Build and pack

call "%VS_SCRIPTS_DIR%\build-canary.cmd" Pack

pause

goto buildandcreatenugetpackages

:: ===================================================================================================

:buildrcpackages
cls

echo Step 1: Clean

call :cleanbinandobj
call :cleanrootbuildlog

cls

echo Step 2: Build and pack

call "%VS_SCRIPTS_DIR%\build-release-candidate.cmd" Pack

pause

goto buildandcreatenugetpackages

:: ===================================================================================================

:buildstablepackages
cls

echo Step 1: Clean

call :cleanbinandobj
call :cleanrootbuildlog

cls

echo Step 2: Build and pack

call "%VS_SCRIPTS_DIR%\build-stable.cmd" Pack

pause

goto buildandcreatenugetpackages

:: ===================================================================================================

:buildstablelitepackages
cls

echo Step 1: Clean

call :cleanbinandobj
call :cleanrootbuildlog

cls

echo Step 2: Build and pack ^(lite^)

call "%VS_SCRIPTS_DIR%\build-stable.cmd" PackLite

pause

goto buildandcreatenugetpackages

:: ===================================================================================================

:buildltspackages
cls

echo Step 1: Clean

call :cleanbinandobj
call :cleanrootbuildlog

cls

echo Step 2: Build and pack

call "%VS_SCRIPTS_DIR%\build-lts.cmd" Pack

pause

goto buildandcreatenugetpackages

:: ===================================================================================================

:rebuildproject
cls


call "%VS_SCRIPTS_DIR%\rebuild-build-nightly.cmd"

goto buildmenu

:: ===================================================================================================

:buildandpacknightly
cls

:: goto clearproject


:: build-nightly.cmd

call "%VS_SCRIPTS_DIR%\build-nightly.cmd" Pack

pause

goto mainmenu

:buildandpackcanary
cls


call "%VS_SCRIPTS_DIR%\build-canary.cmd" Pack

pause

goto mainmenu

:buildandpackrc
cls


call "%VS_SCRIPTS_DIR%\build-release-candidate.cmd" Pack

pause

goto mainmenu

:buildandpackstable
cls


call "%VS_SCRIPTS_DIR%\build-stable.cmd" Pack

pause

goto mainmenu

:buildandpacklts
cls


call "%VS_SCRIPTS_DIR%\build-lts.cmd" Pack

pause

goto mainmenu

:: ===================================================================================================

:webview2tools
cls

echo WebView2 SDK Tools
echo.
echo 1. Setup WebView2 SDK
echo 2. Update WebView2 SDK
echo 3. Check WebView2 Version
echo 4. Go back to main menu
echo:
set /p answer="Enter number (1 - 4): "
if "%answer%"=="1" (goto setupwebview2sdk)
if "%answer%"=="2" (goto updatewebview2sdk)
if "%answer%"=="3" (goto checkwebview2version)
if "%answer%"=="4" (goto mainmenu)

@echo Invalid input, please try again.

pause

goto webview2tools

:: ===================================================================================================

:setupwebview2sdk
cls

echo Setting up WebView2 SDK for KryptonWebView2 control...
echo This will install the latest stable WebView2 SDK version.
echo.

pushd "%~dp0Scripts\WebVew2"

call Setup-WebView2SDK.cmd

popd

pause

goto webview2tools

:: ===================================================================================================

:updatewebview2sdk
cls

echo Updating WebView2 SDK to latest version...
echo This will check for updates and install the newest stable version.
echo.

pushd "%~dp0Scripts\WebVew2"

call Update-WebView2SDK.cmd

popd

pause

goto webview2tools

:: ===================================================================================================

:checkwebview2version
cls

echo Checking WebView2 SDK version...
echo.

pushd "%~dp0Scripts\WebVew2"

call Check-WebView2Version.cmd

popd

pause

goto webview2tools

:clearlogfiles

:clearbinaries

:: ===================================================================================================

:runtestform

cls

echo Running TestForm project...

:: Allows running the TestForm project without needing to open the solution in Visual Studio.
dotnet run --project "%REPO_ROOT%Source\TestHarnesses\TestForm\TestForm.csproj" -c Debug

pause

goto debugmenu

:: ===================================================================================================

:unittestmenu
cls

echo Unit tests ^(Debug, net472^)
echo NUnit runs the suite. Option 7 builds TestForm, then runs the CI PowerShell assert scripts.
echo:
echo 1. Run all NUnit tests
echo 2. Run all NUnit tests except InteractiveDesktop
echo 3. Run RightToLeft tests
echo 4. Run Integration tests
echo 5. Run Toolkit tests
echo 6. Run designer serialization defaults
echo 7. Run CI PowerShell assert scripts
echo 8. Go back to main menu
echo:
set /p answer="Enter number (1 - 8): "
if "%answer%"=="1" (goto runallnunit)
if "%answer%"=="2" (goto runnunitexceptinteractivedesktop)
if "%answer%"=="3" (goto runrighttolefttests)
if "%answer%"=="4" (goto runintegrationtests)
if "%answer%"=="5" (goto runtoolkittests)
if "%answer%"=="6" (goto rundesignerserializationtests)
if "%answer%"=="7" (goto runpowershellunittests)
if "%answer%"=="8" (goto mainmenu)

@echo Invalid input, please try again.

pause

goto unittestmenu

:runallnunit
cls

echo Running all NUnit tests ^(Debug, net472^)...
set "UNITTEST_PROJECT=%REPO_ROOT%Source\Unit Tests\Krypton.UnitTests.slnx"
set "UNITTEST_FILTER="
goto invokedotnettest

:runnunitexceptinteractivedesktop
cls

echo Running NUnit tests except InteractiveDesktop ^(Debug, net472^)...
set "UNITTEST_PROJECT=%REPO_ROOT%Source\Unit Tests\Krypton.UnitTests.slnx"
set "UNITTEST_FILTER=TestCategory!=InteractiveDesktop"
goto invokedotnettest

:runrighttolefttests
cls

echo Running RightToLeft tests ^(Debug, net472^)...
set "UNITTEST_PROJECT=%REPO_ROOT%Source\Unit Tests\Krypton.UnitTests.slnx"
set "UNITTEST_FILTER=TestCategory=RightToLeft"
goto invokedotnettest

:runintegrationtests
cls

echo Running Integration tests ^(Debug, net472^)...
set "UNITTEST_PROJECT=%REPO_ROOT%Source\Unit Tests\Krypton.UnitTests.slnx"
set "UNITTEST_FILTER=TestCategory=Integration"
goto invokedotnettest

:runtoolkittests
cls

echo Running Toolkit tests ^(Debug, net472^)...
set "UNITTEST_PROJECT=%REPO_ROOT%Source\Unit Tests\Core\Krypton.Toolkit.Tests\Krypton.Toolkit.Tests.csproj"
set "UNITTEST_FILTER="
goto invokedotnettest

:rundesignerserializationtests
cls

echo Running designer serialization defaults ^(Debug, net472^)...
set "UNITTEST_PROJECT=%REPO_ROOT%Source\Unit Tests\Core\Krypton.Toolkit.Tests\Krypton.Toolkit.Tests.csproj"
set "UNITTEST_FILTER=FullyQualifiedName~DesignerSerializationDefaultsTests"
goto invokedotnettest

:invokedotnettest
echo.
if "%UNITTEST_FILTER%"=="" (
    dotnet test "%UNITTEST_PROJECT%" -c Debug -f net472 --nologo
) else (
    dotnet test "%UNITTEST_PROJECT%" -c Debug -f net472 --nologo --filter "%UNITTEST_FILTER%"
)
set "UNITTEST_EC=%errorlevel%"
echo.
if not "%UNITTEST_EC%"=="0" (
    echo Unit tests failed. Exit code: %UNITTEST_EC%
) else (
    echo Unit tests passed.
)
pause
goto unittestmenu

:runpowershellunittests
cls

echo Building TestForm ^(Debug, net472^) for the PowerShell assert scripts...
echo.
dotnet build "%REPO_ROOT%Source\TestHarnesses\TestForm\TestForm.csproj" -c Debug -f net472 --nologo
set "UNITTEST_EC=%errorlevel%"
if not "%UNITTEST_EC%"=="0" (
    echo.
    echo TestForm build failed. Exit code: %UNITTEST_EC%
    echo PowerShell assert scripts were not run.
    pause
    goto unittestmenu
)

echo.
echo Running CI PowerShell assert scripts...
echo.
powershell -NoProfile -ExecutionPolicy Bypass -File "%REPO_ROOT%Scripts\UnitTests\Invoke-AllUnitTests.ps1" -Strict
set "UNITTEST_EC=%errorlevel%"
echo.
if not "%UNITTEST_EC%"=="0" (
    echo PowerShell assert scripts failed. Exit code: %UNITTEST_EC%
) else (
    echo PowerShell assert scripts passed.
)
pause
goto unittestmenu
