## 2026-11-29 — Art Direction and Bird Animation

### Completed
- Established the cartoon-fantasy visual direction.
- Organized artwork directories.
- Configured sprite sorting layers.
- Updated global lighting configuration.
- Introduced original bird artwork.
- Implemented sprite-based wing animation.
- Integrated animation with existing gameplay feedback.
- Added game-over animation freezing.

### Decisions
- Maintain separation between physics and visuals.
- Use consistent sprite dimensions and pivots.
- Use a lightweight looping sprite animation.
- Preserve existing gameplay collision dimensions.

### Next Steps
- Replace placeholder obstacle artwork.
- Create ground and environment artwork.
- Implement scrolling backgrounds and parallax.
## 2026-11-30 — Obstacle Artwork and Parallax Environment

### Completed
- Introduced original stylized pipe artwork.
- Configured 9-sliced obstacle sprites.
- Separated obstacle visuals from collision geometry.
- Created layered forest environment artwork.
- Implemented reusable parallax scrolling.
- Implemented seamless scrolling ground.
- Synchronized scenery movement with obstacle speed.
- Preserved gameplay state behaviour during scrolling.

### Decisions
- Separate environmental visuals from physics.
- Reuse two sprite tiles per scrolling layer.
- Use lightweight unlit materials for scenery.
- Derive scrolling speed from the current obstacle speed.
- Preserve the existing gameplay dimensions.

### Next Steps
- Introduce particles and environmental effects.
- Implement sound effects and music.
- Polish gameplay UI and menus.
