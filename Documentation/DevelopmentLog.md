\# Development Log

\## 2026-11-27 — Project Initialization

\### Completed

\- Created Unity project.

\- Configured Git and GitHub.

\- Verified remote repository connection.

\- Verified initial commit and clean working tree.

\- Verified Unity-generated folder exclusions.

\- Verified essential Unity project files are tracked.

\- Decided to recreate classic Flappy Bird first.

\### Decisions

\- Git Bash and GitHub website for version control.

\- Unity 6000.3.24f1 LTS.

\- Classic gameplay first, creative expansion later.

\### Problems

\- None currently identified.

\### Next Steps

\- Establish project documentation.

\- Plan the Unity project architecture.

\- Begin core gameplay implementation.

## 2026-11-27 — Core Gameplay Prototype

### Completed
- Established the Unity project folder structure.
- Configured a landscape 16:9 gameplay scene.
- Implemented bird physics and flap mechanics.
- Integrated keyboard, mouse and touchscreen input.
- Created ground and ceiling boundaries.
- Created a reusable pipe pair prefab.
- Implemented pipe movement and off-screen cleanup.
- Implemented randomized obstacle spawning.

### Decisions
- Landscape orientation for greater gameplay flexibility.
- Unity Input System for cross-platform controls.
- Kinematic rigidbodies for moving obstacles.
- Separate scripts for bird control, pipe movement and spawning.
- Instantiate and Destroy instead of premature object pooling.

### Resolved Problems
- Corrected the ceiling collider position.
- Added missing pipe colliders.
- Investigated side collisions with frozen horizontal movement.

### Next Steps
- Implement game state management.
- Implement game-over behaviour.
- Implement scoring and restart functionality.
