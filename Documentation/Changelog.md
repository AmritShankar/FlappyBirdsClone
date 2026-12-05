# Changelog

All significant project changes will be recorded here.

## \[Unreleased]

### Added

* Initial Unity project.
* Git and GitHub version control.
* Initial project documentation.
* Organized Unity project folder structure.
* Landscape gameplay scene.
* Physics-based bird movement.
* Cross-platform flap input.
* Ground and ceiling boundaries.
* Reusable pipe obstacles.
* Automatic pipe movement and cleanup.
* Randomized procedural pipe spawning.
* Ready, Playing and GameOver states.
* Collision-based game-over system.
* Trigger-based obstacle scoring.
* Duplicate score prevention.
* Responsive TextMeshPro score HUD.
* Ready screen and gameplay instructions.
* Game-over panel with final score.
* Restart button and scene-based restart.
* Persistent best score tracking.



* New-record notification.
* Dedicated best score storage class.
* Smooth velocity-based bird rotation.
* Configurable maximum falling speed.
* Configurable obstacle height transition limit.



* Score-based difficulty progression.
* Configurable obstacle speed limits.
* Reusable scale pulse animation component.
* Bird flap and score animations.
* Difficulty increase notifications.
* Collision flash feedback.



* Cartoon-fantasy art direction.
* Dedicated sprite sorting layers.
* Original bird sprite sheet.
* Wing-flap animation and Animator Controller.
* Event-driven animation freezing.



* Original stylized pipe artwork.
* 9-sliced obstacle sprites.
* Layered forest environment artwork.
* Reusable parallax scrolling component.
* Seamless scrolling ground.
* Difficulty-synchronized environmental movement.



* Shared unlit particle material.
* Flap, score and collision particle effects.
* Ambient forest particles.
* Event-driven particle feedback component.
* Original gameplay sound effects.
* Original looping forest soundtrack.
* Event-driven audio feedback component.
* Persistent music and SFX volume controls.
* Editor-only best score reset for gameplay testing.



* Main menu and navigation system.
* Menu game state.
* Settings menu with persistent volume controls.
* Music and sound-effect previews.
* Reset-to-default settings functionality.
* Original UI sprites.
* Reusable button feedback animations.
* Panel fade-in transitions.
* UI interaction sound.



* Multi-parameter difficulty progression.
* Dynamic pipe gap configuration.
* Progressive horizontal obstacle spacing.
* Progressive vertical obstacle variation.
* Configurable maximum difficulty level.



* Borderless responsive camera support.
* Dynamic environment tile coverage.
* Camera-relative obstacle boundaries.
* Gamepad gameplay input.
* Mobile safe-area UI component.
* Explicit keyboard and controller menu navigation.
* Automatic initial UI selection.
* Device Simulator compatibility.



* Performance profiling baseline and documentation.
* Obstacle object pooling.
* Configurable pool prewarming and capacity.
* Reusable obstacle state initialization.
* Score trigger resetting for pooled obstacles.

### Changed

* Configured consistent line endings for project files.
* Organized scripts into Core, Player, Obstacles and UI folders.
* Replaced temporary score logging with an event-driven HUD.
* Coordinated obstacle and bird behaviour through game states.
* Refactored game UI into focused presentation methods.
* Organized UI references into Inspector sections.
* Separated bird visuals from physics components.
* Improved procedural obstacle generation using previous obstacle height.
* Centered the first obstacle of each run.



* Replaced time-based obstacle spawning with distance-based spawning.
* Synchronized obstacle movement speeds.



* Replaced placeholder bird graphics with original artwork.
* Updated scene colors to match the visual palette.
* Organized artwork assets by responsibility.



* Replaced placeholder obstacle and ground graphics.
* Separated obstacle and ground visuals from collisions.



* Updated restart navigation to bypass the main menu.
* Redesigned the game-over interface.
* Replaced placeholder UI graphics with themed artwork.
* Standardized menu styling and typography.



* Replaced speed-only progression with multi-parameter difficulty.
* Updated difficulty notification feedback.
* Extended PipeMovement to configure obstacle geometry.
* Reorganized PipeSpawner difficulty settings.



* Updated gameplay input to use PassThrough actions.
* Added press filtering and same-frame input deduplication.
* Updated obstacle spawning and despawning boundaries.
* Updated parallax scrolling for wider displays.
* Reorganized UI content into safe-area containers.



* Replaced repeated obstacle creation and destruction with pooled obstacle reuse during normal gameplay.
* Centralized obstacle despawning in PipeSpawner.
* Updated difficulty handling to target active obstacles.

### Fixed

* Incorrect ceiling collider position.
* Missing pipe collision components.
* Fixed pooled obstacle cleanup during scene unloading and Play Mode termination.

