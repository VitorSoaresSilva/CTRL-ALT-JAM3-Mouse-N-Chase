# Android perf / audio QA (Fase 5)

Code-side budgets landed without a connected device. Validate on mid-range + low-end phones before AAB.

## Quality

- Project default Android quality remains **Balanced** (`QualitySettings` index 1 → URP-Balanced).
- `MobileRuntimeHardening` clamps away from High Fidelity on mobile and **auto-drops to Performant** if smoothed FPS stays under ~28 for ~4s.
- Manual fallback (e.g. future settings button): `MobileRuntimeHardening.DropToPerformant()`.

## Budgets applied in code

| Area | Mobile behavior |
|------|-----------------|
| Traffic | `amountSpawn` × 0.5 (min 4); Rescue can reduce further |
| Traffic engines | Max 3 looping `AudioSource`s; extras disabled; traffic `AudioListener`s off |
| Point Grass | Balanced: lower LOD/density, no grass shadows; Performant: disabled |
| Hit VFX | Skipped on Performant |
| App pause | `AudioListener.pause` on `OnApplicationPause` |
| Music import | Hub / PoliceStation / GameOver loops set to **Streaming** |

## Device checklist

- [ ] MainMenu → PoliceStation → mission → biome: target ≥30 FPS on mid-range, playable on low-end
- [ ] If FPS tanks, confirm auto drop to Performant (log `[MobileRuntimeHardening] Quality set to Performant`) and grass off
- [ ] Home/recents app pause: music/SFX stop; resume continues cleanly
- [ ] No audio crackle with many traffic cars; player engine still audible
- [ ] Biomes still readable with reduced/disabled Point Grass
- [ ] Optional: Unity Profiler (CPU/GPU/Audio/Particles) + Project Auditor on device build

## Skipped here

- Live Profiler / ADB (no device / `adb` not on PATH)
- Full Project Auditor pass (rules package present; run in Editor when convenient)
- Texture max-size / ASTC audit (plan item; do if Profiler shows memory pressure)
