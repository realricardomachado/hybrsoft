var builder = DistributedApplication.CreateBuilder(args);

var api = builder.AddDotnetProject(
		"hybrsoftfoundationapi",
		"../Hybrsoft.FoundationAPI/Hybrsoft.FoundationAPI.csproj");

builder.Build().Run();
