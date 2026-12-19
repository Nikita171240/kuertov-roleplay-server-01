# KUERTOV ROLEPLAY — Unity client

This folder is the Unity project root for the Android prototype.

## Editor version

Use **Unity 6000.7.1f1 (Unity 6.7 LTS)**. Install Android Build Support with Android SDK & NDK Tools and OpenJDK.

## First editor setup

1. Open this folder (`client/Unity`) as a project in Unity Hub / Unity Editor.
2. Wait for package resolution and script compilation.
3. In the Editor menu, choose **KUERTOV ROLEPLAY → Build Prototype Scene**.
4. Open `Assets/Scenes/MainScene.unity` and test the temporary capsule, camera, joystick and sprint button.
5. Configure Android in Build Profiles / Build Settings and build an APK only after the Editor reports no compile errors.

## Current limitations

- The scene generator creates a temporary capsule, not the final character model.
- This is an offline movement prototype. No multiplayer networking, account system, map content, or production server is included yet.
- The project has not been opened, compiled, device-tested, or built into an APK in this repository workflow. Verify it in Unity Editor before treating it as working.
