#pragma warning disable ASPIREDOTNETPROJECT001

var builder = DistributedApplication.CreateBuilder(args);


builder.AddDotnetProject("architecture-webapi", @"..\..\4.EndPoints\Architecture.WebApi\Architecture.WebApi.csproj");

builder.AddDotnetProject("architecture-webapp", @"..\..\4.EndPoints\Architecture.WebApp\Architecture.WebApp.csproj");

builder.Build().Run();
