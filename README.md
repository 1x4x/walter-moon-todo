# Moon Todo

<img src="wwwroot/moon-todo-logo.png" alt="Moon Todo crescent moon logo" width="160">

Moon Todo is a C# and Blazor Server app for managing tasks on shareable, nine-slot boards. It runs on .NET 9 and uses a GitHub-inspired dark palette.

## Board screenshots

### Moon Todo

![Moon Todo board with a pizza background, eight tasks, and one empty slot](docs/moon-todo-current-board.png)

### Walter

![Walter board with a blueberry background, three tasks, and six empty slots](docs/walter-board.png)

## Features

- 🗂️ **Boards** · Create, rename, delete, and switch between boards. Each board has nine reusable task slots.
- ✅ **Tasks** · Add, edit, complete, reopen, and delete tasks without reloading the page. Completed tasks stay visible with muted colors and struck-through titles.
- 🎨 **Colors** · Set background and border colors for each board and task. Borders are 4 px wide and default to dark gray.
- 🖼️ **Board backgrounds** · Upload, replace, or remove a PNG, JPEG, WebP, or GIF up to 2 MB in **Board settings**.
- 🔗 **Board links** · Use **Copy link** to share a stable `/boards/{id}` URL that opens the selected board directly.

## Color themes

Open **Color themes** to create, rename, recolor, or delete reusable themes. The 43 presets include **Dark Mode**, **Dark Blue**, and **Pink and Purple**. Select a theme when creating a board or in **Board settings**. Use **Use custom colors** on a board or task to override its background and border.

Themes are saved beside the board data in `themes.json`. Set `MOON_TODO_THEMES` to use a different file.

## ▶️ Run locally

From the repository folder, with the .NET 9 SDK installed, run:

```sh
dotnet run
```

Open the URL printed in the terminal. The app creates **My board** on first run. Choose **Add task** in an empty slot, or choose **New board** to start a separate list.

## ✏️ Edit a task

Choose **Edit** on a card to update its title, notes, completion state, or colors. Use the checkbox on the card to complete or reopen it directly from the board.

![Task editor with title, notes, completion checkbox, background and border color pickers, and save and delete controls](docs/task-editor.png)

## 💾 Storage and access

The app saves boards, tasks, colors, and uploaded images in `App_Data/boards.json`. Set `MOON_TODO_DATA` to an alternate file path for persistent hosting or backups. Run one app instance per data file.

Anyone who can reach the running app can view and edit its boards. A board link uses the address of that running instance.
