# Project Agent Instructions

These instructions apply to the Unity project in this repository.

## Code Style
- Before editing C# code, read and follow `.agents/CODE_STYLE.md`.

## Scope and Safety
- Make the smallest change that satisfies the task. Do not refactor, rename, or reformat unrelated code.
- Check `git status` before editing. Preserve existing user changes; never discard them. Do not run destructive Git commands (including `reset --hard` or force-push). Commit only when explicitly requested.
- Do not add, remove, or upgrade UPM, Git, or Asset Store packages unless explicitly requested or approved.
- Proceed independently on routine implementation details. Ask before risky operations, major architectural changes, or decisions blocked by ambiguous requirements.

## Unity Workflow
- Prefer Unity CLI + Pipeline for actions requiring the Editor (scenes, prefabs, assets, Play Mode). Check connectivity with `unity status` and discover available commands instead of guessing syntax.
- If Unity CLI or Pipeline is unavailable or fails, tell the user what failed and ask them to restore it. Pause any steps blocked by the failure until the user confirms it is fixed. Do not fall back to Computer Use or other desktop UI automation.
- Preserve existing asset `.meta` files and GUIDs. Prefer Unity Editor APIs over manual edits to serialized scene/prefab files.
- Keep `UnityEditor` APIs out of runtime assemblies. Respect `.asmdef` boundaries and use Unity APIs on the main thread unless explicitly supported otherwise.
- Avoid obvious per-frame overhead (unnecessary allocations, repeated `GetComponent`, and expensive object searches). Optimize based on actual needs, not speculation.

## Obsidian Tasks
- Use the specific Markdown file in `Docs/Tasks` referenced by the user as the task source. These files are maintained in Obsidian; edit them directly, without requiring an Obsidian integration. If no file is specified and the intended source is unclear, ask which file to use.
- For requests such as "do the first three tasks," select the first three unchecked, actionable tasks in the specified file, in their listed order. Read linked task notes and their acceptance criteria. Respect dependencies; do not claim blocked tasks are complete.
- Implement each task against its acceptance criteria. If criteria are missing, choose the smallest reasonable interpretation and report assumptions; ask when ambiguity materially affects the result.
- Mark a task complete (`[x]`) only after implementation and applicable verification. If it cannot be verified or is blocked, leave it unchecked and explain why. Preserve unrelated task entries and notes.

## Completion Report
- Briefly summarize completed tasks, important files changed, checks performed and their results, and any unresolved issues or blockers. Never claim a check passed unless it actually ran.
