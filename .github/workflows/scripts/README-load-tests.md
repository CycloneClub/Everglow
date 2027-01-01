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

`Export-ShaderInputs.ps1` reads each effect from the built mod using tML's package reader. Example effects come from their separate Release output. The `shader-inputs` artifact includes the FX sources, compiled XNBs and the Linux FNA3D and SDL libraries from the same tML download.

Linux x64 and ARM64 runners each convert every vertex and pixel program to GLSL ES (`glsles`), GLSL and SPIR-V. Each conversion runs in a child process so that a native crash leaves the other checks running. A missing stage, timeout, conversion error or crash fails the job. The `shader-results-x64` and `shader-results-arm64` CSV artifacts identify the file, technique, pass, shader model, entry point and output profile.

The extractor expects uncompressed Windows XNB v5 effects with explicit `technique`, `pass` and `compile` declarations for shader models 2.0 or 3.0. If the source and bytecode disagree, inspect the declarations and XNA format before changing the check. This test stops before GPU compilation, linking and rendering. Android launcher builds using `glsles3` still need device testing.

To rerun locally, extract `shader-inputs` into a directory named `shader-inputs` at the repository root on Linux. Use `arm64` in place of `x64` on ARM64.

```sh
python3 .github/workflows/scripts/test_shader_check.py
python3 .github/workflows/scripts/shader_check.py shader-inputs x64 shaders.csv
```

## Coverage limits

This is a packaged-file existence check, not a graphical client test. It does not decode images, verify sprite dimensions or frame layout, run shaders, or discover arbitrary `Request` calls in drawing/gameplay code. Beyond the primary `Texture` properties and equipment registry above, other framework-managed paths (NPC head/boss icons, water `BlockTexture`, mount layers) are not covered. Vanilla assets and registrations skipped on a dedicated server are not checked. Custom content-source redirects or dynamically generated textures would need corresponding audit support.

A hosted Ubuntu client probe in [PR #443](https://github.com/CycloneClub/Everglow/pull/443) confirmed that Xvfb/Mesa software OpenGL and SDL initialization work. The unmodified release client then failed Steam initialization before loading mods. Full client testing additionally needs a supported Terraria installation and client authentication; `-nosteam` does not disable release-client Steam initialization. The audit avoids those requirements without changing Everglow or tML.

## Local verification

Run all CI check tests with PowerShell 7 and the .NET 8 SDK. Each test script runs in its own process:

```powershell
./.github/workflows/scripts/Test-CiChecks.ps1
```

For an integration run, use `Test-TModLoaderLoad.ps1` with the same parameters as the workflow and `-AuditAssets`. `RunDirectory` must not exist. Logs, a mod hash and the temporary helper remain there for inspection; no installed mods or enabled-mod list are changed. Avoid a parent directory named `runtime*`, because tML's compiler filters library paths containing `/runtime`.
