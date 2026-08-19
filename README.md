# Draw For Your Kid

Draw For Your Kid is a child-friendly 2D drawing and coloring application made with Unity. Players can choose an illustration, color individual parts, draw freehand with different tools, add stamps, undo or redo changes, and keep their work locally.

The project targets landscape mobile builds and can also be run in the Unity Editor on desktop.

## Features

- Select from a collection of drawing and coloring shapes.
- Color individual illustration parts with the fill tool.
- Draw freehand with crayons, pencils, paint tools, stamps, and adjustable stroke thickness.
- Pan and zoom the canvas for detailed work.
- Undo, redo, clear the current drawing, or clear every saved drawing.
- Save drawing progress locally and restore it when the app starts.
- Browse saved work in the album scene.
- Use mouse input in the editor and touch input on mobile devices.

## Requirements

- Unity **2022.3.62f3** (the version recorded in `ProjectSettings/ProjectVersion.txt`)
- A Unity Hub installation with Android or iOS build support if you plan to create mobile builds

## Open the project

1. Open Unity Hub.
2. Select **Add** and choose this repository folder.
3. Open the project with Unity `2022.3.62f3`.
4. Let Unity restore packages from `Packages/manifest.json`.
5. Open `Assets/DrawForYourKid/Scenes/Landscape/Logo.unity` and press Play.

## Build for mobile

1. In Unity, open **File > Build Settings**.
2. Add the landscape scenes to **Scenes In Build**; keep the `Logo` scene first.
3. Set the default orientation to **Landscape** in Player Settings.
4. Select Android or iOS, switch the active platform, then build.

## Project structure

```text
.
├── Assets/
│   ├── DrawForYourKid/
│   │   ├── Animation/       # UI and scene animation clips
│   │   ├── Animator/        # Animator controllers for UI effects
│   │   ├── Docs/            # Included project documentation
│   │   ├── Editor/          # Custom Unity Editor tooling
│   │   ├── Materials/       # Materials used by drawing tools and scenes
│   │   ├── Prefabs/         # Reusable tools, shapes, UI, and drawing prefabs
│   │   ├── Resources/       # Runtime-loaded resources
│   │   ├── Scenes/          # Logo, game, and album scenes
│   │   ├── Scripts/
│   │   │   ├── Game/        # Drawing, coloring, history, saving, and UI logic
│   │   │   └── Utility/     # Shared utilities and ad integration wrappers
│   │   ├── Sounds/          # Sound effects
│   │   └── Textures/        # Characters, tools, stamps, and artwork
│   ├── Settings/            # Universal Render Pipeline configuration
│   └── TextMesh Pro/        # TextMesh Pro assets shipped with the project
├── Packages/                # Unity package manifest and lock file
├── ProjectSettings/         # Unity project configuration
├── .gitignore               # Excludes generated Unity and IDE files
└── README.md                # Project overview and setup guide
```

## Main scripts

| Area | Purpose |
| --- | --- |
| `GameManager.cs` | Coordinates tool selection, drawing input, shapes, and canvas state. |
| `DrawingSaveManager.cs` | Persists and restores local drawing data. |
| `History.cs` | Provides undo and redo support. |
| `Tool.cs` / `ToolContent.cs` | Define drawing tools and their selectable contents. |
| `ShapesManager.cs` / `ShapePart.cs` | Manage available illustrations and colorable parts. |
| `UIEvents.cs` | Connects UI controls to drawing actions. |

## Version-control notes

The repository deliberately tracks `Assets/`, `Packages/`, and `ProjectSettings/`, which are required to open the project. It ignores generated Unity folders such as `Library/`, `Temp/`, `Logs/`, and `UserSettings/`, as well as IDE-generated solution and project files.

## License and third-party assets

No project license is included yet. Before distributing or reusing this project, confirm that you have the right to publish all artwork, audio, fonts, plugins, and other bundled assets. TextMesh Pro and Unity packages retain their respective upstream licenses.
