# CloudLab Works Bicep extension

Experimental native Bicep local-deploy extension for the public CloudLab Works NC2 permissions API. It performs a read-only HTTPS lookup, returns the JSON with source provenance, and does not require an Azure connection or change IAM.

Tested locally on Apple silicon with Bicep CLI 0.50.24 and .NET SDK 10.0.405. Run:

```sh
dotnet publish -c Release -r osx-arm64 -o bin/smoke
bicep publish-extension --bin-osx-arm64 ./bin/smoke/bicep-ext-cloudlabworks --target ./bin/cloudlabworks-extension
bicep local-deploy main.bicepparam --format Json
```

The example uses a local artifact. The extension is not yet published to an Azure Container Registry. The upstream local deploy and extension commands are experimental.
