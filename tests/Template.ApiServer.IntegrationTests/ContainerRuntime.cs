namespace Template.ApiServer;

using System.Runtime.CompilerServices;

using DotNet.Testcontainers.Configurations;

public static class ContainerRuntime
{
    private const string PodmanEndpoint = "npipe://./pipe/podman-machine-default";

    private const string NotAvailable = "コンテナランタイム(Docker / Podman)に接続できないため結合テストを実行しない。TEST_CONTAINER=docker|podman|none で明示できる";

    public static bool IsAvailable { get; }

    public static string Reason { get; }

    static ContainerRuntime()
    {
        var setting = Environment.GetEnvironmentVariable("TEST_CONTAINER");
        var mode = String.IsNullOrWhiteSpace(setting) ? Detect() : setting.Trim().ToUpperInvariant();
        switch (mode)
        {
            case "DOCKER":
                break;
            case "PODMAN":
                UsePodman();
                break;
            default:
                IsAvailable = false;
                Reason = NotAvailable;
                return;
        }

        IsAvailable = TestcontainersSettings.OS.DockerEndpointAuthConfig is not null;
        Reason = IsAvailable ? string.Empty : NotAvailable;
    }

    [ModuleInitializer]
    internal static void Initialize()
    {
        _ = IsAvailable;
    }

    private static string Detect()
    {
        // Explicit endpoint
        if (!String.IsNullOrEmpty(Environment.GetEnvironmentVariable("DOCKER_HOST")))
        {
            return "DOCKER";
        }

        if (OperatingSystem.IsWindows())
        {
            var pipes = Directory.EnumerateFiles(@"\\.\pipe\").Select(Path.GetFileName).ToHashSet(StringComparer.OrdinalIgnoreCase);
            if (pipes.Contains("docker_engine"))
            {
                return "DOCKER";
            }

            return pipes.Contains("podman-machine-default") ? "PODMAN" : "NONE";
        }

        // Unix
        var runtimeDir = Environment.GetEnvironmentVariable("XDG_RUNTIME_DIR");
        return File.Exists("/var/run/docker.sock") || (!String.IsNullOrEmpty(runtimeDir) && File.Exists(Path.Combine(runtimeDir, "podman", "podman.sock")))
            ? "DOCKER"
            : "NONE";
    }

    private static void UsePodman()
    {
        if (OperatingSystem.IsWindows() && String.IsNullOrEmpty(Environment.GetEnvironmentVariable("DOCKER_HOST")))
        {
            Environment.SetEnvironmentVariable("DOCKER_HOST", PodmanEndpoint);
        }

        // Disable Ryuk
        if (String.IsNullOrEmpty(Environment.GetEnvironmentVariable("TESTCONTAINERS_RYUK_DISABLED")))
        {
            Environment.SetEnvironmentVariable("TESTCONTAINERS_RYUK_DISABLED", "true");
        }
    }
}
