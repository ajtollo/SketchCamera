# Sketch Camera

Photographs real 3D objects and redraws them by hand, as a still or live.

![Sketch Camera](docs/SketchCamera-2-postcard.jpg)

The demo is a postcard booth with a 3D lighthouse.

**[See it moving and read the guide](https://claude.ai/artifact/SzBFzU7QzjyhRjT73rabr7#sketch-camera)**

## Looks

**Pen, Pencil, Crayon, Blueprint, Manga.**

## Use it

1. Add **Sketch Lens** to any object. Set `Source` (the camera to copy), `Subjects` (what to draw) and a `Spare Layer` nothing else uses.
2. Add **UI > Effects > Sketch View** to the UI.
3. `view.Picture = lens.Capture(); view.Draw();` For moving drawings, turn on `Live` and assign the lens to `view.Live`.

**Try changing:** `Boil` and `Hatching` on the Sketch View.

## Which part does what

| File | Job |
|---|---|
| `Assets/SketchCamera/Runtime/SketchCamera.shader` | Shader: outlines, hatching, paper grain, dots |
| `Assets/SketchCamera/Runtime/SketchLens.cs` | Render setup: films only the chosen objects on a clear background |
| `Assets/SketchCamera/Runtime/SketchView.cs` | UI: draws itself in, keeps the picture's shape |

## Get it

- **In another project:** import `Export/SketchCamera.unitypackage`
- **Here:** open this folder in Unity and play `Assets/SketchCamera/Demo/Demo.unity`
- **Rebuild the demo or the package:** use the **Sketch Camera** menu in Unity

## Needs

- Unity 6 with TextMesh Pro's standard files (**Window > TextMeshPro > Import TMP Essential Resources**)
- The demo also needs the Input System package
- Tested only in Unity 6000.7.1f1 with URP, on Windows

## Credits

Demo font: Bangers, SIL Open Font License (`Assets/SketchCamera/Demo/Font`). You can delete the `Demo` and `Editor` folders; the effect doesn't need them.
