# Screenshots

The main [README](../README.md) shows the images in this folder. Save each
screenshot here as a PNG with **exactly** the file name below, so the links
in the README work without any edits.

| File name               | What to capture                                                                 |
| ----------------------- | ------------------------------------------------------------------------------- |
| `01-login.png`          | The **Login Here** screen (`frmLogin`)                                          |
| `02-register.png`       | The **Get Started** / create-account screen (`frmRegister`)                     |
| `03-smartphone-list.png` | The **Smartphone Management System** window with the grid filled with phones    |
| `04-add-smartphone.png` | The form filled in, with the "Smartphone has been added successfully" message  |
| `05-edit-delete.png`    | A row loaded into the form (row-header click) and the delete confirmation      |
| `06-database.png`       | SSMS (or Visual Studio) showing the `dbo.Smartphones` table and its data       |

## How to take them

1. Run `database/sample-data.sql` first so the grid has data.
2. Start the app, open the screen you need, and press **Win + Shift + S**.
3. Select the app window, open the copied image from the notification, and
   save it into this folder under the name from the table.
4. Commit and push:

   ```powershell
   git add screenshots/*.png
   git commit -m "Add application screenshots"
   git push
   ```

Tips: crop to the app window only, keep each image under about 1 MB, and don't
capture real passwords or personal data.
