# Adaptive Enemy AI

Experimental Unity prototype developed as part of a Bachelor's Thesis (TFG), exploring how enemy tactical decisions can adapt to observed player behaviour.

## Project objective

Develop and evaluate an AI system capable of adjusting enemy tactical decisions based on player behaviour observed during gameplay.

## Technologies

- Unity 6.3 LTS
- C#
- Visual Studio 2026
- Git and GitHub

## Project status

**PEC2 — Initial prototype implemented and tested.**

The current prototype collects player behaviour metrics, including movement distance, movement time, direction changes, jumps and position samples.

An enemy detection system uses this information to select tactical decisions through a simple rule-based mechanism.

Two AI configurations are available:

- **Baseline:** makes decisions without considering player behaviour history.
- **Adaptive:** uses observed player behaviour to adjust its tactical decisions.

The prototype currently includes three tactical decisions: `Normal`, `AntiJump` and `TrackMovement`.

Player metrics, position samples and enemy decisions are exported to CSV files for subsequent analysis.

## Repository structure

- `Assets/Art/` — Art resources.
- `Assets/Data/` — Generated experimental data (excluded from version control).
- `Assets/Materials/` — Materials.
- `Assets/Prefabs/` — Reusable game objects.
- `Assets/Scenes/` — Unity scenes.
- `Assets/Scripts/Player/` — Player movement, behaviour tracking and data export.
- `Assets/Scripts/Enemy/` — Enemy detection, decision-making and decision logging.
- `Packages/` — Unity package configuration.
- `ProjectSettings/` — Unity project settings.

## Research scope

The project focuses on player behaviour modelling and adaptive enemy decision-making.

Utility AI is planned as the decision-making mechanism for a later development phase. It will allow enemy actions to be evaluated using different considerations, including information collected about player behaviour.

The research will compare a baseline configuration with an adaptive configuration to study how player behaviour information influences enemy tactical decisions.