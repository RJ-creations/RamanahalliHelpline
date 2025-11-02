RamanahalliHelpline - Final (SQLite + Firebase Admin)

Open RamanahalliHelpline.csproj in Visual Studio 2022.

Install these NuGet packages (Package Manager Console):
  Install-Package Microsoft.EntityFrameworkCore.Sqlite -Version 8.0.0
  Install-Package Microsoft.EntityFrameworkCore.Tools -Version 8.0.0
  Install-Package Microsoft.EntityFrameworkCore.Design -Version 8.0.0
  Install-Package FirebaseAdmin -Version 3.4.0

Build and Run (F5). The app will create rama.db and apply migrations.
Open https://localhost:xxxxx, click 'Enable' to register for notifications (allow prompts).
Press HELP NOW to send push to all registered devices stored in rama.db.
Service account JSON is placed in Keys/ - keep it secure.
