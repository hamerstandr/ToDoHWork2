# Task workspace visual refresh

- Compact Persian RTL title, searchable-by-eye tab headers with full-title tooltip, empty states, input and list cards, vector icons and visible action text.
- Completion count, progress and completed task strikethrough; native taskbar progress and new-list thumbnail button; existing workbook XML format and normal dashboard service preserved.
- Shared restrained dark glass palette; original application icon used on primary and dialog windows.
- Reproduce: build Release with .NET 10 SDK and invoke `dotnet exec ToDoHWork2.dll --test-layout <new-output-directory>`. The test uses an in-memory workbook; no database or publisher is created. It checks 420x480, 620x520, 760x560 and 1200x750, synthetic add, progress, new list, modal-window icon and size. Exit 0. Existing CS8604 nullable warning in Database.cs remains.
- Layout files generated using RenderTargetBitmap; RTL offscreen rendering may mirror the image. Actual physical taskbar thumbnail click and live persisted user workflow are not tested here.