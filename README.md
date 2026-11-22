# Adaptive Enemy AI

Experimental Unity prototype developed as part of a Bachelor's Thesis (TFG), exploring how enemy tactical decisions can adapt to observed player behaviour.

## Project Objective

Develop and evaluate an enemy AI system capable of adapting its tactical decisions based on player behaviour observed during gameplay.

The project investigates whether incorporating behavioural information allows an enemy to respond differently to player actions compared to a baseline system that relies only on game state and environmental information.

## Technologies

- Unity 6.3 LTS
- C#
- Visual Studio 2026
- Git and GitHub
- Unity Built-In Render Pipeline

## Project Status

**PEC3 — Alpha implemented and tested.**

The current prototype includes player behaviour tracking, enemy detection, tactical decision-making using Utility AI, experimental data logging, and an in-game selector for switching between AI configurations.

### Player Behaviour Tracking

The system collects gameplay metrics, including:

- Total movement distance.
- Movement time.
- Movement speed.
- Direction changes.
- Jump count.
- Airborne time.
- Player position samples with timestamps.

These metrics are collected exclusively during gameplay and are used by the enemy AI to evaluate player behaviour.

### Enemy AI

The enemy uses Utility AI to evaluate and select between four tactical decisions:

- `DirectChase` — directly approaches the player.
- `Flank` — responds to predictable movement patterns.
- `KeepDistance` — maintains distance or responds to player approach.
- `Retreat` — reacts to sustained close-range pressure.

Two AI configurations are available:

- **Baseline:** evaluates game state and environmental information without incorporating player behaviour metrics.
- **Adaptive:** additionally uses observed player behaviour to influence tactical decision scores.

Both configurations share the same decision-making framework, allowing their behaviour to be compared under equivalent gameplay scenarios.

### Configuration Selector

The prototype includes an in-game selector to switch between Baseline and Adaptive without accessing the Unity Editor.

Changing configuration restarts the gameplay session, resetting the experiment and allowing a new test to begin.

### Experimental Data

The prototype exports gameplay and AI data to CSV files for subsequent analysis.

Data includes player behaviour metrics, position samples, enemy tactical decisions and Utility AI scores. Exported data is stored locally and can be used to analyse decision selection, behavioural adaptation and differences between configurations.

## Repository Structure

- `Assets/Art/` — Art resources.
- `Assets/Materials/` — Materials.
- `Assets/Prefabs/` — Reusable game objects.
- `Assets/Scenes/` — Unity scenes.
- `Assets/Scripts/Player/` — Player movement, behaviour tracking and data export.
- `Assets/Scripts/Enemy/` — Enemy detection, tactical decision-making, movement and decision logging.
- `Packages/` — Unity package configuration.
- `ProjectSettings/` — Unity project settings.

## Research Scope

The project focuses on player behaviour modelling and adaptive enemy decision-making.

The experimental design compares Baseline and Adaptive configurations to investigate how observed player behaviour influences enemy tactical choices.

The evaluation considers decision selection, utility scores, behavioural responses and adaptation to different player behaviours. The collected data is used to analyse the differences between configurations and identify the system's limitations.

## Releases

Playable builds are available in the repository's [Releases](../../releases) section.

Each release corresponds to a project milestone and includes a downloadable build when applicable.