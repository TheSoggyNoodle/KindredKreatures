# Kindred Kreatures — Codex Integration & Project Hygiene

## Folder layout
```
KindredKreatures/
├── Assets/
├── ProjectSettings/
├── Packages/
├── .gitignore
├── .editorconfig
└── CODING_NOTES.md
```

## Purpose
This repo scaffolding keeps Unity clean and Codex-friendly for iterative AI-assisted refactoring.

## .gitignore
Prevents Library, Temp, and build artifacts from bloating commits.

## .editorconfig
Ensures consistent indentation, spacing, and C# style across VS Code, Rider, and Unity editors.

## Workflow recap
1. Commit v9.2 baseline:  
   ```bash
   git add .
   git commit -m "baseline: v9.2 imported"
   ```

2. Run Codex Session Script (see tutorial Word doc).
3. After each accepted patch, play-test in Unity, then commit.

## Quick Copilot reminder
- `@workspace` tells Copilot/Codex to use repo context.
- Always review diffs before accepting.  
- Commit early and often to preserve working states.

## Quality targets before adding new features
- Movement: smooth accel/decel, slope handling.
- Pulse: charge cue, visible ring, strong feedback.
- AI: delayed helpful echo, not mirroring.
- Wind & bloom: natural transitions, no jitter.
- Combo: readable decay, momentum-aware.
