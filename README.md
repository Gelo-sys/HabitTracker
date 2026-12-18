## 1. Create the database

- Run the schema.sql

## 2. Set the connection string

The app reads its database connection from an environment variable named
`HABIT_TRACKER_CONNECTION`. Keep the password out of the project folder.

1. Press the Windows key and search for **Edit environment variables for your account**.
2. Variable name: `HABIT_TRACKER_CONNECTION`
3. Variable value (use your own password):

   ```
   Server=localhost;Port=3306;Database=habit_tracker;User ID=root;Password=root;
   ```

   If you skipped step 2, use `User ID=root` and your root password instead.

## 3. Run the app