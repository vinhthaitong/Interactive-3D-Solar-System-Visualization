# Interactive 3D Solar System Visualization

**CS 4361 Computer Graphics — Team 3**

Unity **6000.6.8f1** · C# · Built-In Render Pipeline

An interactive solar system with a textured Sun and eight planets, planetary
revolution and axial rotation, orbit paths, first-person camera controls, and
information panels. Select the Sun or a planet in the scene or through its
button to display facts and matching visual highlights.

## Run the project

1. Install Unity Hub and **Unity 6000.6.8f1**, matching
   [ProjectVersion.txt](ProjectSettings/ProjectVersion.txt). Install Git if needed.
2. Download the complete repository, or clone the submitted feature branch:

   ```bash
   git clone --branch feature/thai-scene-visuals https://github.com/vinhthaitong/Interactive-3D-Solar-System-Visualization.git
   cd Interactive-3D-Solar-System-Visualization
   ```

   For an existing checkout, commit local work before updating:

   ```bash
   git switch feature/thai-scene-visuals
   git pull --ff-only origin feature/thai-scene-visuals
   ```

3. In Unity Hub, add the folder containing `Assets`, `Packages`, and
   `ProjectSettings`, then open it with the required Editor version. Wait for
   package restoration, asset imports, and compilation to finish. An internet
   connection may be needed for the first package restoration.
4. Open **Assets → Scenes → Main** and select a **16:9 Game view**.
5. Press **Play**, then click inside the Game view to give it keyboard focus.
   Stop Play before changing saved scene settings.

`Main.unity` is the single demonstration scene and the only enabled build scene.
Materials, textures, UI, and references are already saved; setup commands are not
required to run it. Keep all `.meta` files when copying the project. This repository
contains the Unity project; a standalone desktop build has not been verified.

## Controls

| Action | Control |
| --- | --- |
| Move forward, left, backward, right | W, A, S, D |
| Move down / up | Q / E |
| Move faster | Hold left Shift |
| Look around | Hold right mouse button and drag |
| Zoom | Mouse wheel |
| Display Sun or planet information | Left-click the object or its picker button |
| Clear selection | Click empty space or the information panel's X button |
| Adjust motion speed | Drag the upper-left slider from 1× to 500× |
| Pause / resume motion | Upper-left Pause / Resume button |

The simulation starts at **25×**. The selected object has a mint halo, and its
button has a matching border and fill. The lower-left picker contains the Sun
and eight planets in a **3×3 grid**. The information panel shows usage
instructions whenever nothing is selected. Pausing motion leaves the camera
and information UI usable. Slider spacing is logarithmic for finer adjustment
at lower speeds.

For a short demonstration, select Earth, switch to the Sun, increase the speed,
pause motion, inspect the facts, then clear the selection to show the instructions.

## Implemented features

- Nine textured celestial bodies, illustrative orbital spacing, Sun lighting,
  Earth day/night maps, and tilted Saturn rings.
- Planetary revolution, axial rotation, visible orbit paths, and Sun rotation.
- First-person navigation, zoom, and collider-based object picking.
- Planet facts covering type, diameter, mean distance from the Sun, orbital
  period, and a short description. Sun facts cover type, approximate diameter,
  surface temperature, and equatorial rotation period.
- Synchronized object/button highlights, pause/resume, and continuous speed control.
- Reusable celestial/UI prefabs and Editor setup and verification tools.

Planet measurements and rotation/orbital periods use rounded values from the
[NASA Planetary Fact Sheet](https://nssdc.gsfc.nasa.gov/planetary/factsheet/).
Planet context is supported by [NASA's planet overview and linked planet pages](https://science.nasa.gov/solar-system/planets/).
Sun facts use [NASA's Sun facts](https://science.nasa.gov/sun/facts/).

## Motion scale and simplifications

All motion shares one accelerated clock. At **1×**, Earth's 23.9-hour sidereal
rotation is represented by a 7.2-second turn (50 degrees/second). Other planetary
rates are calculated from the rounded periods:

```text
spin speed (degrees/second) = -50 × 23.9 / signed rotation period (hours)
orbit speed (degrees/second) = 50 × 23.9 / (orbital period (days) × 24)
```

Negative Y spin follows the orbital direction in this project's XZ coordinates.
Venus and Uranus rotate in the opposite direction. The Sun uses an approximate
25-day equatorial period on the same clock. An Earth orbit takes about **44
minutes at 1×**, or **26 seconds at 100×**. Higher settings make revolution
more obvious but can make fast axial spins difficult to follow visually.

Sizes, distances, orbital phases, and axis orientations are illustrative. Orbits
are circular and coplanar, rather than a gravity simulation. The rigid Sun sphere
does not model differential rotation. Earth's emissive city lights are not masked
at the day/night terminator. Saturn's surface rotates separately from its ring
child; orbit paths follow the Sun if its position changes.

## Project structure

```text
Assets/
  Data/PlanetInfoDatabase.asset        # Editable eight-planet facts
  Materials/CelestialBodies/           # Nine body materials and Saturn rings
  Meshes/CelestialBodies/              # Saturn ring geometry
  Prefabs/CelestialBodies/             # Sun and eight planet prefabs
  Prefabs/UI/PlanetInformationUI.prefab # Facts panel and object picker
  Scenes/Main.unity                   # Integrated demo/build scene
  Scripts/CameraSelection/            # Navigation, zoom, and picking
  Scripts/Core/                       # Shared IDs, bodies, references, selection
  Scripts/Motion/                     # Revolution, spin, paths, and speed controls
  Scripts/SceneSetup/Editor/           # Visual setup and verification
  Scripts/UI/                         # Information database and panel
  Scripts/UI/Editor/                  # UI setup defaults
  Textures/CelestialBodies/            # Eleven supplied 2K source images
Screenshots/                          # Earlier visual reference captures
```

`PlanetId` and `SolarSystemReferences.planets` retain Mercury–Neptune order.
The Sun remains a separate Transform. Planet selections use
`SelectionService`; the information panel handles Sun selection locally while
clearing any planet selection. Existing planet roots, colliders, asset GUIDs,
and serialized references are preserved. The halo has no collider.

## Team contributions

| Member | Primary responsibility | Feature branch |
| --- | --- | --- |
| Thai Tong | Celestial visuals, materials/textures, lighting, prefabs, Main integration; subsequent control and highlight refinements | `feature/thai-scene-visuals` |
| Shivansh Vaidhyanathan | Revolution, axial rotation, and orbit paths | `feature/shivansh-motion` |
| Jose Beltran Gonzalez | Camera movement, zoom, and raycast selection | `feature/jose-camera-selection` |
| Denny Dat Tran | Planet data, information panel, and selection-driven UI | `feature/denny-ui` |

Integration refinements include the shared speed control, Sun selection, and
synchronized highlights. Develop on the assigned feature branch, preserve shared
contracts, and coordinate scene changes. Review changes and their `.meta` files
before committing. Merge through pull requests; do not force-push shared history.

## Verification and known limitations

Checks observed through **November 28, 2026**, using Unity 6000.6.8f1 on macOS:

| Check | Observed result |
| --- | --- |
| Compilation | Passed for the integrated project |
| Visual assets and contracts | Earlier Editor checks passed for IDs/references, materials, textures, prefabs, ring geometry, orbital clearance, reload, and setup repeatability |
| Motion | Play checks passed for revolution, spin, pause, period ratios, Sun position, and Saturn surface/root behavior |
| Selection and information | Isolated Play checks passed for all eight planet raycasts, Sun raycast/button selection, fact titles, halos/button borders, switching, and clearing |
| Slider | Value-change checks passed at minimum, midpoint, and maximum, alongside pause/resume |
| Presentation | A real Game view was observed before the latest restyling; isolated renders inspected the instruction layout and selection highlights |

Manual pointer dragging, a full walkthrough of the final Overlay UI, and Windows
compatibility remain to be checked. Some temporary RenderTexture preview captures
omitted unrelated UI graphics; those captures are not final presentation evidence.
The isolated runs logged a Unity Editor Search indexing
`ArgumentOutOfRangeException`; no project-script exception was observed in the
latest selection checks. The older starter generator also has a nonblocking
`externalVersionControl` deprecation warning.

For a reproducible visual-contract check, stop Play, open Main, and choose
**Solar System → Verify Thai Scene Visuals**. For batch checks, close the Editor
and pass these arguments to your installed Unity executable:

```text
-batchmode -quit -projectPath <repository-folder> -executeMethod SceneVisualVerification.RunBatch -logFile <log-file>
```

`-nographics` supports structural checks but does not establish appearance.
`SceneVisualVerification.PlayModeBatch` checks the first observed Play frame;
omit `-quit` for that method. Recent isolated integration checks exercised
additional frames and UI events; they are reported separately above.

## Editor maintenance tools

The saved scene is ready to open without generation. If maintenance is needed,
stop Play and use the relevant **Solar System** menu command:

| Command | Purpose |
| --- | --- |
| Apply Thai Scene Visuals | Restore missing owned visual assets while preserving later integration edits |
| Apply Supplied Planet Maps | Reapply supplied planet textures and ring UVs; resets those material settings |
| Apply Supplied Sun Map | Reapply the Sun texture |
| Apply Denny Planet Information UI | Restore missing data/UI assets; reuse existing assets and facts |

Setup tools preserve existing object identities and asset GUIDs. The UI setup
command reuses an existing prefab; it does not restyle that prefab automatically.
Do not delete Main to run the legacy Create Starter Scene command.

## Texture attribution and visual references

The eleven included 2K image maps are by
**[Solar System Scope — Solar Textures](https://www.solarsystemscope.com/textures/)**,
distributed under **[CC BY 4.0](https://creativecommons.org/licenses/by/4.0/)**.
Source image files were copied unchanged. This project configures Unity imports,
materials, spherical/radial UVs, and emission using those images.

Earlier scene captures are available as [overview](Screenshots/SceneOverview.png),
[Sun and planet surface closeups](Screenshots/PlanetSurfaces.png), and
[Earth night hemisphere](Screenshots/EarthNight.png). They illustrate the visual
assets; the current controls and picker differ from those earlier captures.

## References

Sources checked November 28, 2026. Scientific values are rounded educational
references, not a claim that the displayed geometry is to scale.

| Source | Use in this project |
| --- | --- |
| NASA/NSSDC, [Planetary Fact Sheet — Metric](https://nssdc.gsfc.nasa.gov/planetary/factsheet/) | Planet diameters, mean distances, spin periods/directions, and orbital periods |
| NASA Science, [About the Planets](https://science.nasa.gov/solar-system/planets/) | Planet classifications and context; links to individual planet facts |
| NASA Science, [Sun: Facts](https://science.nasa.gov/sun/facts/) | Sun type, approximate diameter, photosphere temperature, and equatorial rotation |
| Solar System Scope, [Solar Textures](https://www.solarsystemscope.com/textures/) | Sun, planet, Earth day/night, and Saturn ring image maps |
| Creative Commons, [Attribution 4.0 International](https://creativecommons.org/licenses/by/4.0/) | License terms for the supplied texture maps |
| Unity Technologies, [Physics.Raycast](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/Physics.Raycast.html) | API reference for collider-based object picking |
| Unity Technologies, [uGUI Slider](https://docs.unity3d.com/Packages/com.unity.ugui@2.0/manual/script-Slider.html) | UI slider setup and value-change event reference |
