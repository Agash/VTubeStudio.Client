# Tests

```bash
dotnet test --solution VTubeStudio.Client.slnx --filter "TestCategory!=Integration"
```

`LiveTests` runs against a real VTube Studio and leaves it as it was. Turn on the plugin API in VTube Studio's
settings, load a model that has an expression with a hotkey, close its settings windows, and set:

| Variable | Value |
| --- | --- |
| `VTS_LIVE_TESTS` | `1`. Without it the tests are skipped. |
| `VTS_ENDPOINT` | The address, when it is not `ws://localhost:8001`. |
| `VTS_TOKEN` | The token a first run prints after you allow the plugin. Without it VTube Studio asks again. |

```bash
VTS_LIVE_TESTS=1 dotnet test --solution VTubeStudio.Client.slnx --filter "TestCategory=Integration"
```
