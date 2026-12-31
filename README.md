# MADANKAR 2 | معدنکار ۲

A standalone Persian 3D mining management game for Android, built with Unity.

> This repository is independent from the original MADANKAR project.

## Unity
- Unity 2022.3 LTS
- Universal Render Pipeline (URP)
- Android target
- Package ID: `com.andromaxiran.madankar2`

## MVP prototype
The initial runtime scene is generated from C# scripts:
- 3D open-pit mine environment and geological rock piles
- Excavator and haul truck prototype models
- Ore loading/delivery interaction
- Orbit camera with pinch/scroll zoom
- Persian HUD and basic mining economy

## Open in Unity
1. Install Unity 2022.3 LTS with Android Build Support, Android SDK & NDK tools, and OpenJDK.
2. Clone this repository.
3. Open the repository folder in Unity Hub.
4. Open the scene created by `MiningGameBootstrap` at runtime (or create an empty scene and add the bootstrap component).
5. Press Play.

The first prototype uses generated 3D primitives as placeholder geometry. Replace these with optimized authored 3D assets as the project evolves.

## Android
Set the build target to Android, package name to `com.andromaxiran.madankar2`, and configure ARM64. A signed Release build requires a private keystore and credentials configured outside source control.

## Project separation
Do not copy files into or modify the original MADANKAR repository.
