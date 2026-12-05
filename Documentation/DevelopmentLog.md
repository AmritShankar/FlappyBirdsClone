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
## 2026-11-28 — Game States, Scoring and HUD

### Completed
- Implemented Ready, Playing and GameOver states.
- Added collision-based game-over functionality.
- Coordinated bird input, physics and obstacle movement.
- Implemented trigger-based scoring.
- Prevented duplicate points from individual obstacles.
- Created a resolution-independent score HUD.
- Organized scripts by responsibility.
- Removed temporary gameplay debugging logs.

### Decisions
- Event-driven communication between gameplay systems.
- Explicit gameplay state control instead of global time scaling.
- GameManager owns the current score.
- UI updates only when the score changes.
- Canvas reference resolution of 1920x1080.

### Next Steps
- Implement ready and game-over UI.
- Implement restart functionality.
- Implement persistent best score tracking.
[200~## 2026-11-28 — Complete Core Gameplay Loop

### Completed
- Implemented ready screen instructions.
- Created game-over interface.
- Implemented scene-based restart functionality.
- Configured Input System UI interaction.
- Implemented persistent best score tracking.
- Added new-record feedback.
- Separated best score storage from gameplay logic.

### Decisions
- Asynchronous scene reloading for restart.
- PlayerPrefs for lightweight local persistence.
- Save best scores only when a new record is achieved.
- Event-driven UI updates.
- Separate persistence and presentation responsibilities.

### Next Steps
- Improve bird movement feedback and animation.
- Refine gameplay difficulty and obstacle generation.
- Introduce artwork, audio and visual polish.
- Prepare platform-specific builds.
## 2026-11-28 — Gameplay Refinement

### Completed
- Separated bird visuals from physics.
- Implemented smooth velocity-based bird rotation.
- Added a configurable maximum falling speed.
- Implemented controlled procedural obstacle generation.
- Limited height differences between consecutive obstacles.
- Centered the first obstacle of each run.

### Decisions
- Retain responsive arcade-style flap mechanics.
- Rotate visual objects independently of physics colliders.
- Generate random heights within calculated valid ranges.
- Avoid unnecessary procedural generation complexity.

### Next Steps
- Implement dynamic difficulty progression.
- Improve gameplay feedback and responsiveness.
- Begin visual and audio polish.
## 2026-11-28 — Difficulty Progression and Gameplay Feedback

### Completed
- Implemented score-based difficulty progression.
- Replaced time-based spawning with distance-based spawning.
- Synchronized movement speed across active obstacles.
- Implemented a reusable scale pulse animation component.
- Added bird flap and score feedback.
- Added difficulty increase notifications.
- Added collision flash feedback.

### Decisions
- Preserve consistent player controls and obstacle spacing.
- Cap obstacle movement speed.
- Separate visual effects from gameplay logic.
- Use event-driven feedback and lightweight procedural animations.
- Defer multi-parameter difficulty balancing until further playtesting.

### Next Steps
- Establish the game's visual direction.
- Introduce original game artwork and animations.
- Implement scrolling environments and parallax.
- Introduce sound effects and music.
## 2026-12-02 — Particle Effects and Audio

### Completed
- Implemented flap particle effects.
- Added score and collision particle bursts.
- Introduced ambient forest particles.
- Created reusable event-driven particle feedback.
- Added original gameplay sound effects.
- Introduced looping background music.
- Implemented event-driven audio playback.
- Prepared persistent music and SFX volume controls.

### Decisions
- Reuse existing particle systems and audio sources.
- Keep particle effects independent of gameplay physics.
- Use world-space simulation for gameplay particles.
- Use lightweight 2D audio playback.
- Preserve separate music and sound-effect volume settings.
- Defer advanced audio mixing until required.

### Next Steps
- Redesign and polish the gameplay interface.
- Implement main menu and settings interface.
- Complete gameplay balancing and visual refinement.
## 2026-12-03 — Main Menu, Settings and UI Polish

### Completed
- Implemented the main menu and Menu game state.
- Added navigation between menu, ready and game-over screens.
- Implemented persistent music and sound-effect settings.
- Added audio previews and reset-to-default controls.
- Introduced original UI artwork.
- Configured scalable 9-sliced buttons and panels.
- Added reusable button interaction animations.
- Added smooth panel entry transitions.
- Integrated UI interaction sounds.

### Decisions
- Retain a single-scene menu architecture.
- Treat settings as a sub-screen of the main menu.
- Separate UI animations from navigation logic.
- Reuse the existing audio and persistence systems.
- Preserve a consistent cartoon-fantasy visual style.

### Next Steps
- Implement multi-parameter difficulty progression.
- Complete gameplay balancing and visual refinement.
- Prepare cross-platform builds and performance testing.
## 2026-12-03 — Multi-Parameter Difficulty and Gameplay Balancing

### Completed
- Implemented dynamic pipe gap sizes.
- Introduced progressive horizontal obstacle spacing.
- Added progressive vertical height variation.
- Implemented capped difficulty levels.
- Synchronized movement speed across active obstacles.
- Preserved existing obstacle geometry during difficulty changes.
- Updated difficulty notifications.
- Defined initial and maximum difficulty parameters.

### Decisions
- Preserve consistent player controls.
- Increase difficulty every five points.
- Cap difficulty at Level 6.
- Apply gap and height changes only to newly spawned obstacles.
- Retain configurable difficulty values in the Inspector.
- Prioritize reasonably navigable obstacle transitions.

### Next Steps
- Cross-platform testing.
- Responsive camera and UI adjustments.
- Performance profiling and optimization.
- Release build preparation.
## 2026-12-05 — Performance Profiling and Object Pooling

### Completed
- Established an initial Unity Profiler baseline.
- Investigated CPU, rendering and memory performance.
- Implemented obstacle object pooling.
- Added configurable pool prewarming and capacity.
- Implemented pooled obstacle state resetting.
- Added active obstacle lifecycle management.
- Centralized offscreen obstacle recycling.
- Preserved responsive spawning and difficulty progression.

### Decisions
- Use Unity's built-in ObjectPool<T>.
- Prewarm ten obstacle instances.
- Retain a maximum of sixteen inactive pooled obstacles.
- Track active obstacles separately.
- Preserve visible obstacles during game over.
- Keep obstacle pools local to the gameplay scene.

### Next Steps
- Compare performance before and after pooling.
- Prepare Windows, Android and Web builds.
- Profile standalone applications on target devices.
