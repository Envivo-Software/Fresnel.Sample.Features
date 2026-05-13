using Envivo.Fresnel.Bootstrap.WebServer;
using Envivo.Fresnel.Features;
using Envivo.Fresnel.Sample.Features.Model;
using Envivo.Fresnel.Sample.Features.Model.A_Objects.Basics;
using Envivo.Fresnel.UI.Blazor.Telemetry;
using OpenTelemetry.Trace;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddResponseCompression();

builder.AddFresnel(opt =>
{
    opt
    .WithModelAssemblyFrom<ExampleBasicObject>()
    .WithFeature(Feature.UI_DoodleMode, FeatureState.On)
    .WithFeature(Feature.UI_UserFeedback, FeatureState.On)
    .WithFeature(Feature.UI_DataCharts, FeatureState.On)
    .WithFeature(Feature.Telemetry, FeatureState.On)
    .WithFeature(Feature.WebServer_RestApi, FeatureState.On)
    .WithDefaultFileLogging()
    ;

    builder.Services.AddLogging();

    builder.Services
        .AddOpenTelemetry()
        .WithTracing(builder =>
        {
            builder.AddSource(ActivityFactory.SourceNames);
            builder.AddAspNetCoreInstrumentation();
            builder.AddConsoleExporter(op =>
            {
                op.Targets =
                    OpenTelemetry.Exporter.ConsoleExporterOutputTargets.Debug |
                    OpenTelemetry.Exporter.ConsoleExporterOutputTargets.Console;
            });
        });

    builder.Services.AddModelDependencies();
});

var app = builder.Build();

app.UseResponseCompression();

app.UseFresnel();

// Antiforgery must come at the end.
// See https://github.com/dotnet/aspnetcore/issues/49654#issuecomment-1654754907
app.UseHttpsRedirection();
app.UseAntiforgery();

// Setup demo data before the application starts:
var demoInitialiser = app.Services.GetService<DemoInitialiser>();
if (demoInitialiser != null)
{
    await demoInitialiser.SetupDemoDataAsync();
}

await app.RunAsync();
