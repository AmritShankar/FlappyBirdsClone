\# Performance Report



\## Baseline — Before Object Pooling



\*\*Date:\*\* 2026-12-05

\*\*Unity Version:\*\* 6000.3.24f1 LTS

\*\*Environment:\*\* Unity Editor Play Mode

\*\*Selected Frame:\*\* 831 / 1347



\### CPU Performance



| Metric | Result |

|---|---:|

| CPU Frame Time | 11.20 ms |

| EditorLoop | 6.71 ms |

| PlayerLoop | 3.79 ms |

| UpdateScene | 2.04 ms |

| RenderPlayModeViewCameras | 1.74 ms |

| GC Allocated in Selected Frame | 0 B |



\### Rendering Performance



| Metric | Result |

|---|---:|

| Draw Calls | 19 |

| Batches | 19 |

| SetPass Calls | 7 |

| Triangles | 67 |

| Vertices | 135 |

| Shadow Casters | 0 |

| Used Textures | 6 |

| Render Texture Memory | 106.3 MB |



\### Memory Performance



| Metric | Result |

|---|---:|

| Total Tracked Memory in Use | 1.78 GB |

| Managed Heap in Use | 0.65 GB |

| Profiler Memory in Use | 0.60 GB |

| Texture Memory | 196.9 MB |

| Mesh Memory | 297.8 KB |

| Audio Memory | 2.7 MB |

| GameObjects | 108 |



\### Observations



\- Low CPU processing cost in the selected frame.

\- Low draw call and geometry counts.

\- No managed allocations reported in the selected frame.

\- Occasional CPU and allocation spikes observed.

\- Total used memory increased during the capture.

\- Editor and Profiler overhead influence measurements.



\### Limitations



\- Measurements represent a selected Editor frame, not an average across the entire session.

\- GPU timing was unavailable.

\- Standalone Windows, Android and Web performance remains unverified.

\- Causes of allocation and CPU spikes have not been established.



\### Planned Optimizations



\- Implement obstacle object pooling.

\- Compare obstacle spawning and despawning costs.

\- Investigate recurring allocations.

\- Profile standalone builds on target devices.

\- Review texture compression and rendering settings.



\## After Object Pooling



\*\*Date:\*\* 2026-12-05



\### Optimization

\- Unity ObjectPool<T>

\- Prewarm Count: 10

\- Maximum Retained Pool Size: 16

\- Reusable PipePair instances

\- Centralized active obstacle tracking



\### Results



Recorded measured CPU, rendering, memory and

garbage collection results.



\### Observations



observed changes in frame-time stability,

obstacle lifecycle costs and memory consumption.



Object pooling comparison

CPU frame time: Before 11.20 ms, After 6.76ms ms

PlayerLoop: Before 3.79 ms, After 3.16ms ms

Draw calls: Before 19 , After 16 

Batches: Before 19 , After 16 

SetPass calls: Before 7 , After 6 

GC Alloc — selected frame: Before 0 B, After 0 B

Total tracked memory: Before 1.78 GB, After 1.92gb GB

Texture memory: Before 196.9 MB, After 198.5 MB

GameObject count: Before 108 , After 150 

