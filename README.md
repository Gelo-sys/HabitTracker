# Habit Tracker

A Windows Forms habit tracker with user accounts, daily logs, streaks, and a
MySQL database.

## Requirements

- Windows 10 or 11
- Visual Studio 2022 (17.13 or newer) or Visual Studio 2026, with the
  **.NET desktop development** workload and the **.NET 10 SDK**
- MySQL Server 8.0 or newer (MySQL Installer for Windows is the easiest way)

## 1. Create the database

Open **MySQL Workbench**, connect as `root`, and run these two scripts in
order (File → Open SQL Script, then the lightning-bolt Run button):

1. `Database/schema.sql` creates the `habit_tracker` database and its tables.
2. `Database/create_app_user.sql` creates the `habit_app` user for the app.
   Change `CHANGE_THIS_PASSWORD` to your own password first.

Or from a command prompt:

```
mysql -u root -p < Database\schema.sql
mysql -u root -p < Database\create_app_user.sql
```

## 2. Set the connection string

The app reads the connection string from an environment variable named
`HABIT_TRACKER_CONNECTION`. Keep the password out of the project folder.

1. Press the Windows key and search for **Edit environment variables for your account**.
2. Under **User variables**, click **New**.
3. Name: `HABIT_TRACKER_CONNECTION`
4. Value:

   ```
   Server=localhost;Port=3306;Database=habit_tracker;User ID=habit_app;Password=YOUR_PASSWORD;
   ```

5. Click OK on each window, then **close and reopen Visual Studio** so it
   picks up the new variable.

## 3. Run the app

1. Open `HabitTracker.slnx` in Visual Studio.
2. In Solution Explorer, right-click **HabitTrackerWinForms** → **Set as Startup Project**.
3. Choose **Build → Rebuild Solution**. NuGet packages (MySqlConnector and
   System.Security.Cryptography.ProtectedData) are restored automatically.
4. Press **F5**.

On the first run there are no accounts. Click **Register**, create an account,
and log in.

## Troubleshooting

- **"The HABIT_TRACKER_CONNECTION environment variable is not set"**: complete
  step 2, then restart Visual Studio.
- **"Access denied for user 'habit_app'"**: check the password in the connection
  string matches the one in `create_app_user.sql`.
- **"Unknown database 'habit_tracker'"**: run `schema.sql` (step 1).
- **Remember me**: stored in `Remember.json` in the build output folder. It's
  encrypted for your Windows user only, so it won't work on another PC.

## Project layout

- `HabitTrackerWinForms`: the user interface (forms and controls)
- `HabitTrackerBusinessLogic`: rules for accounts, habits, logs, and streaks
- `HabitTrackerDataLogic`: data models and MySQL repositories (`Database/`)
- `Database`: SQL scripts for the schema and the app user
