# Building the KUERTOV ROLEPLAY prototype scene

The repository now includes an Editor utility:
`client/Unity/Assets/Editor/BuildPrototypeScene.cs`

## What it creates
- `Assets/Scenes/MainScene.unity`
- A flat test ground and a temporary capsule character
- A CharacterController with the existing third-person movement script
- A third-person follow camera
- An on-screen joystick connected to the player controller
- A hold-to-run button connected to the player controller
- An EventSystem for touch UI events
- A directional light
- The scene entry in Unity Build Settings

## How to run it in Unity
1. Open or create a Unity 3D project.
2. Copy the repository's `client/Unity/Assets/Scripts` folder into the project's `Assets/Scripts` folder, preserving subfolders.
3. Copy `client/Unity/Assets/Editor/BuildPrototypeScene.cs` into `Assets/Editor/BuildPrototypeScene.cs`.
4. Wait for Unity to compile. Resolve any project-specific API or input-package compatibility messages before proceeding.
5. In the Unity menu, choose **KUERTOV ROLEPLAY → Build Prototype Scene**.
6. Open `Assets/Scenes/MainScene.unity` and press Play to test.
7. For Android, switch Build Settings to Android, set the package identifier, and build only after testing on a device.

## Important limitations
- The capsule is only a temporary placeholder, not the approved realistic character model.
- The ground is a flat test area, not the finished city.
- This utility creates a scene only when run inside the Unity Editor. It does not create an APK by itself.
- The scene and scripts have not yet been compiled or device-tested in this repository. Unity version and input package compatibility must be checked.
- The current movement script uses Unity's legacy `Input.GetAxisRaw` fallback for keyboard testing. The mobile joystick path is wired in the generated scene.
