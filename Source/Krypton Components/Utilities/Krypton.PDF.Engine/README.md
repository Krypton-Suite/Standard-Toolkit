# Krypton.PDF.Engine

`Krypton.PDF.Engine` is the platform-independent PDF foundation for the Krypton Suite. The M02 implementation provides an in-memory document/page model and geometry/metadata contracts only.

## Current capabilities

- Create an empty in-memory document.
- Add, insert, remove, move, duplicate, and clone pages.
- Set page media/crop boxes and quarter-turn rotation.
- Store common document information metadata.
- Report stable diagnostics and typed validation, unsupported-feature and limit exceptions.
- Use platform-neutral geometry types measured in PDF points.
- Dispose document instances deterministically.

## Explicit non-capabilities

This milestone does not parse or load PDF files, serialize or save PDF files, render page content, print, interpret fonts/images, execute document actions, or expose editor/viewer controls. Those capabilities are reserved for later milestones and must not be inferred from the presence of the document model.

## Coordinate and geometry conventions

- One PDF point is 1/72 of an inch.
- Coordinates use the unrotated page coordinate system with the origin at the bottom-left.
- Rectangle width and height must be finite and greater than zero.
- MediaBox must contain CropBox.
- Rotation is clockwise and limited to 0, 90, 180, or 270 degrees.
- Page dimensions and boxes are represented as double-precision values to avoid premature rounding.

## Ownership and lifecycle

- A document owns its page collection and metadata object.
- The page collection is exposed as a read-only collection; page instances expose validated geometry setters.
- Removing a page detaches it from the document; it does not dispose external resources because M02 introduces none.
- Clone creates a new document identity and new page identities while copying metadata and page geometry.
- Dispose is idempotent and clears the document's page collection. Public document operations that require a live instance throw ObjectDisposedException after disposal.
- There are no stream, font, image, native-handle, or unmanaged-resource ownership contracts in M02. Those are defined alongside their actual implementation in later milestones.

## Threading

Document instances are not thread-safe. Callers must synchronize concurrent reads and writes externally. The core makes no UI-thread, synchronization-context, STA, or message-loop assumption.

## Compatibility and dependency boundary

The project targets .NET Standard 2.0 and C# 7.3, has no package or project dependencies, and must remain free of WinForms, WindowsDesktop, GDI+, System.Drawing, and Krypton UI assembly references. This target-framework compatibility is not considered verified until the required Windows build and net472 consumer test have run.

## Validation

Run the PDF NUnit tests through `Source/Unit Tests/Krypton.UnitTests.slnx` using the repository's documented net472 command. The full Visual Studio suite solution build remains mandatory under the root `AGENTS.md`.
