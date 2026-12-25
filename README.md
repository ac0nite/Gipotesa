# Gipotesa

English | [Русский](README.ru.md)

A Unity project implementing a **universal server-authoritative trap and
activator system for Mirror**, built as an embedded UPM package:
[`Packages/com.template.traps`](Packages/com.template.traps).

The task came with a customer spec: traps that work standalone or bind to
one or more activators, react to signals, carry their own damage/effect
logic, and interact with game objects through a unified event system,
all without changing the base architecture when adding new types.
Reference points given by the customer: Rust, Fallout 3/4.

## Repository layout

- `Packages/com.template.traps`: the system itself, split into asmdef
  layers (Core / Net / Content / Editor / Tests). See its
  [README](Packages/com.template.traps/README.md) for architecture details.
- `Assets/TrapsExtension`: demo content, configs and prefabs.
- `Assets/Scenes`: `TrapsDemo` (sandbox scene) and `HostClient`
  (host runs in Editor Play Mode, a headless build connects as client).
- `docs/trap-system`: the working process behind the code: brief,
  clarifying questions, implementation plan, estimate, architecture
  reasoning (in Russian).
- `tools/trap-scenario`: acceptance scenario tooling.
- `.devin`: agent-harness configuration used during development
  ([devin-gamedev-harness](https://github.com/ac0nite/devin-gamedev-harness)).

## Stack

Unity 6000.3.28f1 (URP), Mirror 96.11.4, UniTask, NUnit EditMode tests.

## Quick start

1. Open the project in Unity 6000.3.x.
2. Make sure Mirror 96.11.x is available in the project. In this repository,
   Mirror is located in `Assets/Mirror`.
3. Open `Assets/Scenes/TrapsDemo.unity` and press Play.
