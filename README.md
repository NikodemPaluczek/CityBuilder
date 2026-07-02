# City Builder Prototype

A Unity city-builder prototype focused on modular gameplay systems, building placement, AI pedestrians, traffic behavior, economy, and quest-driven progression.

The project was created as a programming portfolio piece, with an emphasis on clean system separation, reusable base classes, ScriptableObject-driven data, and communication between independent gameplay systems.

## Quick Showcase

Quick showcase - YouTube : https://youtu.be/lRlUh68Cvb8

## Dependency / Code Interaction Graph

<img width="3706" height="3266" alt="Image" src="https://github.com/user-attachments/assets/7f6f4c4e-40d0-47ae-b7e9-10d65e008f41" />

## Main Features

### Building Placement System

The building system allows the player to select and place different building types on the map.

Before placement, the system validates:

- sidewalk connection,
- collision overlap with other buildings,
  
Buildings are first placed as construction sites and then converted into finished buildings after a build timer.

### ScriptableObject-Based Building Data

Building types are defined through ScriptableObjects, making the system easier to expand without hardcoding every building.

Each building uses shared base data such as:

- building name,
- buy price,
- sell price,
- build time,
- placement prefab,
- finished building prefab.

Specific building types extend this data with their own values, such as income generation, customer income, or resident limits.

### Shared Building UI

All finished buildings share a single UI canvas through a common `FinishedBuilding` base class.

This allows different building types to display their own stats while reusing the same interface system.

Examples:

- Bank displays income generation.
- Cafe displays customer-based income.
- Residential buildings display resident-related stats.

### Pedestrian System

Citizens move around the city using Unity NavMesh.

Residential buildings can spawn new citizens, while citizens can also interact with other systems, such as entering the coffee shop or triggering crosswalk logic.

### Coffee Shop Interaction

Pedestrians can enter the coffee shop, stay inside for a short amount of time, and generate money when they leave.


### Traffic System

Cars use predefined routes and NavMesh navigation to move through the city.

The traffic system includes:

- car spawning,
- route following,
- car blockers,
- crosswalk detection,
- pedestrian-aware stopping behavior.

Cars stop for pedestrians at crosswalks and continue driving once the crosswalk is clear.

### Spline-Based Road Support

Road-related systems are connected to spline-based road generation.

Road colliders follow the spline structure, and the NavMesh can be rebuilt on the updated road surface so vehicles can navigate correctly.

### Quest System

The project includes a modular quest system based on ScriptableObject quest templates and reusable quest objectives.

Each quest is defined as a `QuestTemplate`, which contains a list of objectives. Objectives are separated into their own ScriptableObject classes, allowing new quest goals to be added without rewriting the whole quest flow.

Current objective examples include:

- earning a required amount of money,
- building a road,
- placing a building.

The quest system uses events to communicate with gameplay systems. For example, building placement and road construction can notify quest objectives when progress is made, while money-based objectives read the current value from the economy system.

The UI updates automatically when quest objectives progress or complete, making the system usable for both gameplay progression and player guidance.

## Technical Highlights

- Modular building system based on inheritance.
- ScriptableObject-driven building and quest data.
- Shared UI system for multiple building types.
- Event-based communication between gameplay systems.
- Runtime building placement validation.
- Construction site flow before spawning finished buildings.
- NavMesh-based pedestrian and vehicle movement.
- Modular quest objectives connected to gameplay events.
- Clear separation between placement, construction, finished buildings, UI, economy, traffic, citizens, and quests.
