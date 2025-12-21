# 🎮 Collector: Scalable Mobile Architecture Demo

> **A high-performance Unity arcade game built to demonstrate clean architecture, memory management, and SOLID principles in a mobile context.**

![Unity Version](https://img.shields.io/badge/Unity-2022.3%2B-black?style=flat&logo=unity) ![Language](https://img.shields.io/badge/C%23-10.0-blue?style=flat&logo=c-sharp) ![Platform](https://img.shields.io/badge/Platform-Android%20%7C%20iOS-green) ![License](https://img.shields.io/badge/License-MIT-lightgrey)

## 📖 Overview
**Collector** is a 2.5D arcade survival game where the player navigates a procedural field to collect targets while managing speed and size modifiers.

While the gameplay is simple, the codebase is engineered to scale. It avoids common Unity pitfalls (like excessive `Update()` calls or tight coupling) in favor of industry-standard design patterns suitable for enterprise-level development.

## 🏗 Technical Highlights

### 1. Robust Object Pooling System
Located in `Assets/Game/Scripts/Core/`, the custom pooling solution allows for zero-allocation runtime performance.
* **Generic Implementation:** `ObjectPool<T>` uses a LIFO Stack for CPU cache optimization.
* **Auto-Expansion & Shrinking:** Pools dynamically resize based on load and clean up resources during idle times.
* **Lifecycle Management:** `AutoReturnToPool.cs` handles automated recycling of particles and debris.

### 2. Decoupled Architecture (SOLID)
* **UI Architecture (MVP - Passive View):**
    * **Model:** `PlayerController`, `LevelSpawner` (Holds the State & Logic).
    * **View:** `GameUI` (Dumb display, zero logic, no references to the Model).
    * **Presenter:** `GameSession` (Mediator that listens to View events and updates the Model).
    * *Why?* This strictly separates the interface from the logic. The UI can be completely reskinned or replaced without breaking any game rules.
* **Strategy Pattern:** Win conditions are defined as ScriptableObjects in `Core/Rules`. This allows designers to swap game rules (e.g., "Collect 10" vs "Survive 60s") without touching code.
* **Dependency Inversion:** `Interfaces/ICollectable` and `IMovable` ensure high-level modules are not coupled to low-level implementations.

### 3. Mobile Optimization
* **Audio Architecture:** `SFX_Pool_Manager` uses a circular buffer with "Voice Stealing" to strictly cap audio channels (limit: 32) and prevent Android audio engine crashes.

## 📂 Project Structure
The project follows a domain-driven separation of concerns:

```text
Assets/Game/
├── Prefabs/
│   ├── Managers/       # Global singletons (GameManager, Audio, VFX)
│   └── Environment/    # Poolable entities (Items)
├── Scripts/
│   ├── Core/           # Domain-agnostic systems
│   │   ├── Interfaces/ # Contracts (ICollectable, IMovable)
│   │   ├── Rules/      # ScriptableObject Logic (Strategy Pattern)
│   │   ├── SFX/VFX/    # Pooling Managers & Circular Buffers
│   │   ├── ObjectPool  # Generic Pooling Logic
│   │   └── GameSession # Main Loop Mediator (Presenter)
│   ├── Content/        # Game-specific logic (LevelSpawner)
│   ├── Data/           # Configuration files (GameConfig SO)
│   ├── Player/         # Controller & Physics logic
│   └── UI/             # View layer (Passive View)
└── Art/                # Optimized assets
```
