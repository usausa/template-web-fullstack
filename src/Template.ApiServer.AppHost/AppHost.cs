// ReSharper disable StringLiteralTypo
using Aspire.Hosting.Dotnet;
using Aspire.Hosting.Yarp;

using Yarp.ReverseProxy.Configuration;
using Yarp.ReverseProxy.LoadBalancing;

var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres")
    .WithDataVolume()
    .WithPgWeb();
var database = postgres.AddDatabase("template");

var cache = builder.AddValkey("cache")
    .WithDataVolume();

var initializer = builder.AddDotnetProject("initializer", "../Template.ApiServer.Initializer/Template.ApiServer.Initializer.csproj")
    .WithReference(database, connectionName: "Default")
    .WaitFor(database);

// API server
var apiserver1 = AddApiServer("apiserver1", 8081);
var apiserver2 = AddApiServer("apiserver2", 8082)
    .WithEnvironment("Prometheus__Uri", "http://localhost:9465");

// Gateway
builder.AddYarp("gateway")
    .WithHostPort(8080)
    .WithConfiguration(yarp =>
    {
        var cluster = yarp.AddCluster("apiserver", [apiserver1.GetEndpoint("http"), apiserver2.GetEndpoint("http")])
            .WithLoadBalancingPolicy(LoadBalancingPolicies.RoundRobin)
            .WithHealthCheckConfig(new HealthCheckConfig
            {
                Active = new ActiveHealthCheckConfig
                {
                    Enabled = true,
                    Interval = TimeSpan.FromSeconds(10),
                    Path = "/health"
                }
            });
        yarp.AddRoute("/api/{**catch-all}", cluster);
    })
    .WithReference(apiserver1)
    .WithReference(apiserver2)
    .WaitFor(apiserver1)
    .WaitFor(apiserver2);

builder.Build().Run();

IResourceBuilder<DotnetProjectResource> AddApiServer(string name, int port) =>
    builder.AddDotnetProject(name, "../Template.ApiServer.Host/Template.ApiServer.Host.csproj")
        .WithEndpoint("http", endpoint => endpoint.Port = port)
        .WithReference(database, connectionName: "Default")
        .WithReference(cache)
        .WithEnvironment("Database__Initialize", "false")
        .WaitForCompletion(initializer)
        .WaitFor(cache)
        .WithHttpHealthCheck("/health");
