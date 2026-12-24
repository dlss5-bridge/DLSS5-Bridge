# DLSS5-Bridge v1.4.13 — C# .NET 8 NGX Pipeline Bridge

<img width="1672" height="941" alt="images1" src="https://github.com/user-attachments/assets/8e545093-c151-41e7-8578-205feae0a920" />

**DLSS5-Bridge** (`v1.4.13`) bridges titles built for older NGX 3 / 4 / 4.5 runtimes into a unified neural rendering and frame-generation pipeline on current RTX drivers, keeping optional RenoDX and ReShade stages cleanly ordered.
<img width="738" height="414" alt="images2" src="https://github.com/user-attachments/assets/8dde80f2-6f30-4c7c-aba5-ca42d52414ec" />

## Legacy Runtime Bridging and Deterministic Stage Ordering

The bridge decouples runtime detection from post-processing plugins so titles stay recoverable and log every stage transition clearly.

- **RTX 30 / 40 / 50 Validation**: Verifies Tensor-capable GPU families and blocks incompatible adapters early with descriptive errors.
- **Per-Title Manifests**: Ships clean presets for GTA V, Cyberpunk 2077, Skyrim, Witcher 3, and World of Warcraft.
- **Structured Bridge Logging**: Emits timestamped pipeline state summaries for easy troubleshooting.

<img width="640" height="267" alt="images3" src="https://github.com/user-attachments/assets/49dcdf02-c9a5-4b0a-8a40-f5809e0a5c1d" />
<img width="1280" height="720" alt="images4" src="https://github.com/user-attachments/assets/3c801ec0-c555-4f4b-af4c-229adccc290b" />

## .NET 8 Bridge Configurator and Load-Order Verifier

Inspect or generate a bridge configuration JSON using the bundled C# .NET 8 console tool (`files/`).

<img width="739" height="415" alt="images5" src="https://github.com/user-attachments/assets/fccc2df9-e14e-4986-b954-a09e82889ad9" />
<img width="480" height="360" alt="images6" src="https://github.com/user-attachments/assets/a0c3685f-9fa5-4579-b7df-0fda8f44cf45" />
<img width="1280" height="720" alt="images7" src="https://github.com/user-attachments/assets/a9f8f178-bf7e-4da1-bbc6-32f99aaf662e" />

### Build & Run

```bash
dotnet run --project DLSS5Bridge.csproj -- --title skyrim --mode Quality
```

### Requirements

- Windows 10 / 11 (x64)
- .NET 8 Runtime & GeForce RTX 30 / 40 / 50 GPU

<img width="739" height="415" alt="images8" src="https://github.com/user-attachments/assets/120db393-e0a3-4c9d-9eea-e2a5c4249d83" />
