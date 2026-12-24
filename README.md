# CloudLab Works Bicep extension

Experimental native Bicep local-deploy extension for the public CloudLab Works NC2 permissions API. It performs a read-only HTTPS lookup, returns the JSON with source provenance, and does not require an Azure connection or change IAM.

Tested locally on Apple silicon with Bicep CLI 0.50.24 and .NET SDK 10.0.405. Run:

```sh
dotnet publish -c Release -r osx-arm64 -o bin/smoke
bicep publish-extension --bin-osx-arm64 ./bin/smoke/bicep-ext-cloudlabworks --target ./bin/cloudlabworks-extension
bicep local-deploy main.bicepparam --format Json
```

## Download the tested preview

On macOS ARM64, download `cloudlabworks-extension-osx-arm64` and `SHA256SUMS` from [v0.1.0-alpha.1](https://github.com/cloudlabworks/bicep-ext-cloudlabworks/releases/tag/v0.1.0-alpha.1). From this checkout, with both files in its root:

```sh
shasum -a 256 -c SHA256SUMS
mkdir -p bin
cp cloudlabworks-extension-osx-arm64 bin/cloudlabworks-extension
bicep local-deploy main.bicepparam --format Json
```

This preview was verified with Bicep CLI 0.50.24 and a live AWS onboarding lookup. [GHCR](https://github.com/cloudlabworks/bicep-ext-cloudlabworks/pkgs/container/bicep-ext-cloudlabworks) also serves the native OCI artifact, but direct `br:` restore from GHCR failed in stock Bicep. Use the downloaded local file above. No Azure login is required for the lookup. The upstream local deploy and extension commands are experimental.
