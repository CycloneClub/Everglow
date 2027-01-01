# tModLoader load checks

After the Windows build and unit tests, `build-and-test.yml` runs shader conversion and the content audit in parallel. The audit and server-load matrix use the same packaged `Everglow.tmod`, tML archive and Workshop dependencies produced by the build. If the audit fails, the server-load matrix is skipped.

- `Content names, textures and map templates` runs on Ubuntu with `Test-TModLoaderLoad.ps1 -AuditAssets`. It builds the small `../asset-audit/` helper into a fresh temporary save directory and loads it alongside Everglow. The helper is never added to the shared inputs or the published mod.
- After the audit succeeds, the existing server matrix checks loading on each supported environment in parallel.

The audit reads `Texture` from loaded items, NPCs, projectiles and `ModTexturedType` instances. It also checks every entry in Everglow's equipment registry, including `AutoloadEquip` and explicit `EquipLoader.AddEquipTexture` registrations. Thus an armor inventory icon does not substitute for its `_Head`, `_Body` or `_Legs` sprite.

Paths are checked case-sensitively against the **loaded mod packages**, including cross-mod references and `.png`, `.rawimg` and `.xnb` entries. Missing files are reported with the content/equipment owner and full resource path.

The audit also checks registered internal names and each packaged `.mapio` content index. Everglow names must use uppercase initials after underscores; tile, wall and tile-entity references must resolve to loaded content. Other mods retain their own naming conventions. Template payloads are not interpreted or rewritten.

A failed audit fails the job. One completion marker reports positive counts for internal names, textures, equipment and templates; a normal server load or partial audit cannot satisfy it.

Repository checks reject UTF-8 BOMs and invalid code/resource filenames while preserving external asset and publishing conventions. Roslyn checks type names using `.editorconfig`: PascalCase, uppercase underscore segments and numeric segments are accepted. Naming diagnostics appear as IDE warnings and are enforced as build errors in CI.

The helper accesses tML's internal equipment registry using reflection. If its shape changes, the check fails explicitly and must be updated for that tML version.

## Shader conversion

The Windows job runs `Export-ShaderInputs.ps1` once. It reads packaged effects with tML's reader and takes Example effects from their separate Release output. All four jobs use the same `shader-inputs` artifact, including the FX sources, compiled XNBs and matching tML FNA3D and SDL libraries. The two macOS jobs load different slices of the universal dylibs.

| Target | Runner | Additional check |
| --- | --- | --- |
| Linux-x64 | ubuntu-24.04 | Translate to HLSL and compile with glslang |
| Linux-arm64 | ubuntu-24.04-arm | Run the shared profiles on native ARM64 |
| macOS-x64 | macos-15-intel | Translate validated SPIR-V to Metal source |
| macOS-arm64 | macos-15 | Translate validated SPIR-V to Metal source |

Each job checks the host OS and CPU architecture and converts every vertex and pixel program to GLSL ES 1.00 (`glsles`), GLSL 1.10 (`glsl`), GLSL 1.20 (`glsl120`), Vulkan SPIR-V (`spirv`) and OpenGL SPIR-V (`glspirv`). The Linux x64 library also implements the HLSL emitter. These profiles are required on their designated targets. A newly unsupported profile fails the job.

- glslang checks the emitted source for the corresponding shader stage. HLSL validation uses its SPIR-V compilation mode.
- SPIRV-Tools checks both binary formats using `spirv-val`. The bundled MojoShader appends a 287-word `SpirvPatchTable` for linking. The extractor recognizes this layout only after an `OpFunctionEnd` instruction. Check the tML library version and table layout if the binary format changes.
- On macOS, SPIRV-Cross translates the validated Vulkan module to Metal Shading Language and the test checks the vertex or fragment entry point. This does not invoke Apple's Metal compiler.

A dedicated child process isolates each native conversion. Missing stages, crashes, timeouts and invalid outputs fail the job after the remaining cases run. The `shader-results-<OS>-<arch>` CSV artifacts identify the file, technique, pass, shader model, entry point, profile and error. Metal translation failures appear on the corresponding `spirv` row.

The extractor expects uncompressed Windows XNB v5 effects with explicit `technique`, `pass` and `compile` declarations for shader models 2.0 or 3.0. Validation is offline and per stage. Driver compilation, stage linking, rendering and Android launcher builds using `glsles3` still need client or device tests.

### Run locally

Extract `shader-inputs` into the repository root. Install Python 3 and the validation tools with `sudo apt-get install glslang-tools spirv-tools` on Ubuntu or `brew install glslang spirv-tools spirv-cross` on macOS. Choose the matching target from the table.

```sh
python3 .github/workflows/scripts/test_shader_check.py
# Linux x64
python3 .github/workflows/scripts/shader_check.py shader-inputs Linux-x64 shaders.csv

# Apple Silicon (use macOS-x64 on Intel). FNA3D needs the bundled SDL2 at startup.
DYLD_LIBRARY_PATH="$PWD/shader-inputs/OSX" python3 .github/workflows/scripts/shader_check.py shader-inputs macOS-arm64 shaders.csv
```

## Asset audit coverage limits

The asset audit checks for files in the package. It does not decode images, verify sprite dimensions or frame layout, run shaders, or discover arbitrary `Request` calls in drawing/gameplay code. Beyond the primary `Texture` properties and equipment registry above, other framework-managed paths (NPC head/boss icons, water `BlockTexture`, mount layers) are not covered. Vanilla assets and registrations skipped on a dedicated server are not checked. Custom content-source redirects or dynamically generated textures would need corresponding audit support.

A hosted Ubuntu client probe in [PR #443](https://github.com/CycloneClub/Everglow/pull/443) confirmed that Xvfb/Mesa software OpenGL and SDL initialization work. The unmodified release client then failed Steam initialization before loading mods. Full client testing additionally needs a supported Terraria installation and client authentication; `-nosteam` does not disable release-client Steam initialization. The audit avoids those requirements without changing Everglow or tML.

## Local verification

Run all CI check tests with PowerShell 7 and the .NET 8 SDK. Each test script runs in its own process:

```powershell
./.github/workflows/scripts/Test-CiChecks.ps1
```

For an integration run, use `Test-TModLoaderLoad.ps1` with the same parameters as the workflow and `-AuditAssets`. `RunDirectory` must not exist. Logs, a mod hash and the temporary helper remain there for inspection; no installed mods or enabled-mod list are changed. Avoid a parent directory named `runtime*`, because tML's compiler filters library paths containing `/runtime`.
