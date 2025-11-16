README - PantryPal Project
==========================

Project: PantryPal (.NET MAUI Blazor Hybrid)
Package: COSC3370_CodeCarts_PantryPal_Source_Code.zip

------------------------------------------------------------
PREREQUISITES
------------------------------------------------------------
1. Visual Studio 2022 (version 17.10 or later)
2. Installed Workloads (via Visual Studio Installer):
   - .NET Multi-platform App UI development (MAUI)
   - ASP.NET and web development
3. Required Components:
   - .NET 9.0 SDK and runtime
   - Windows 10 SDK (10.0.19041.0 or later)
   - Android SDK 24+ and Android Emulator (for Pixel 7 testing)
   - XAML Hot Reload (optional, for faster UI iteration)
   - SQLite

------------------------------------------------------------
UNPACKING THE PROJECT
------------------------------------------------------------
1. Download and extract the file:
   COSC3370_CodeCarts_PantryPal_Source_Code.zip

2. After extraction, navigate to:
   COSC3370_CodeCarts_PantryPal_Source_Code\PantryPal\PantryPal.sln

------------------------------------------------------------
RUNNING ON WINDOWS MACHINE
------------------------------------------------------------
1. Open Visual Studio 2022.
2. Select "Open a project or solution" and open PantryPal.sln.
3. In the Solution Explorer, right-click the solution and select "Restore NuGet Packages".
4. In the toolbar, select the run target:
   - Choose "Windows Machine".
5. Press F5 (or click the green Run button).
6. The PantryPal app will launch as a Windows desktop application.

------------------------------------------------------------
RUNNING ON ANDROID EMULATOR (Pixel 7)
------------------------------------------------------------
1. Ensure Android SDK and Emulator are installed (via Visual Studio Installer).
2. Open Visual Studio 2022 and load PantryPal.sln.
3. In the toolbar run target dropdown, select:
   - "Android Emulator" and then choose "Pixel 7 - API XX" (where XX is the installed API level).
   - If Pixel 7 is not listed, create a new emulator in Android Device Manager:
     Tools > Android > Android Device Manager > New Device > Pixel 7.
4. Start the Pixel 7 emulator.
5. Press F5 in Visual Studio.
6. The PantryPal app will deploy and run inside the Pixel 7 emulator.

------------------------------------------------------------
NOTES
------------------------------------------------------------
- The project targets multiple platforms (Windows, Android, iOS, MacCatalyst).
- For this course delivery, only Windows and Android (Pixel 7 emulator) are required.
- If build errors occur, confirm that the correct workloads and SDK versions are installed.

------------------------------------------------------------
CONTACT
------------------------------------------------------------
If you encounter issues running the project, please verify:
- Visual Studio 2022 version is 17.10 or later.
- Required workloads are installed.
- NuGet packages are restored.

End of README
