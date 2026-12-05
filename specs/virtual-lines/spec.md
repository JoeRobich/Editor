# Virtual Lines

## Goal

Render document-external annotation rows before a source line without changing `TextDocument`
offsets, saved bytes, undo history, diagnostics, or LSP positions.

## Public surface

- `Editor.VirtualLines`: an `IReadOnlyList<VirtualLine>`.
- `VirtualLine` carries a 1-based source `LineNumber`, `Text`, optional `Attribute`, and
  consumer-owned `Tag`.
- `Editor.VirtualLineActivated`: raised for a single-click on a virtual row.

## Invariants

- A virtual line never has a document offset.
- Caret, selection, folding, search, wrapping, gutters, and mouse hit-testing map through visual
  rows back to the associated source line.
- Replacing `VirtualLines` invalidates visual-row layout and content size.
- Multiple virtual lines may precede the same document line.
- Clicking a virtual line activates it and does not change the document or caret.
- Word-wrap continuation rows remain source rows; virtual rows occur only before the first
  segment.

## Consumers

The first consumers are CodeLens and source annotations. The same mechanism is intended for
Git merge-conflict resolution, where the `Tag` identifies the conflict block and available
actions.

## Verification

Integration coverage requires an ANSI snapshot proving that a virtual row consumes terminal
height while source text remains unchanged, plus activation and caret-stability assertions.
