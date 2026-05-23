var builder = DistributedApplication.CreateBuilder(args);

var api = builder.AddProject<Projects.api>("api");

builder.AddNpmApp("frontend", "../../frontend/app")
    .WithReference(api)
    .WithHttpEndpoint(env: "PORT")
    .PublishAsDockerFile();

builder.Build().Run();
