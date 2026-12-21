using Envivo.Fresnel.Bootstrap.WebAssembly;
using Envivo.Fresnel.Features;
using Envivo.Fresnel.Sample.Features.Model;
using Envivo.Fresnel.Sample.Features.Model.G_Factories;
using WebAssemblyHostBuilder = Microsoft.AspNetCore.Components.WebAssembly.Hosting.WebAssemblyHostBuilder;

var builder = WebAssemblyHostBuilder.CreateDefault(args);


builder.AddFresnel(opt =>
{
    opt
    .WithModelAssemblyFrom<ExampleObject>()
    .WithFeature(Feature.UI_DoodleMode, FeatureState.Off)
    .WithFeature(Feature.UI_UserFeedback, FeatureState.On)
    .WithFeature(Feature.UI_DataCharts, FeatureState.On)
    .WithFeature(Feature.UI_ErrorDetailsOpenedAutomatically, FeatureState.On)
    .WithFeature(Feature.UI_ErrorExceptionsIncludeStackTraces, FeatureState.On)
    .WithFeature(Feature.UI_ErrorExceptionsIncludeInternalFrames, FeatureState.On)
    .WithFeature(Feature.UI_Ontology_Explorer, FeatureState.On)
    .WithFeature(Feature.Persistence_AutoSave, FeatureState.On)
    .WithFeature(Feature.Telemetry, FeatureState.On)
    .WithDefaultFileLogging()
    .WithSessionConfig((sc, sp) =>
    {
        sc.StartWithDarkTheme();
    })
    ;

    builder.Services.AddModelDependencies();
});

builder.Services.AddScoped(sp =>
{
    var client = new HttpClient
    {
        BaseAddress = new Uri(builder.HostEnvironment.BaseAddress),
        Timeout = TimeSpan.FromMinutes(15)
    };
    return client;
});

var host = builder.Build();

host.UseFresnel();

// Setup demo data before the application starts:
var demoInitialiser = host.Services.GetService<DemoInitialiser>();
if (demoInitialiser != null)
{
    await demoInitialiser.SetupDemoDataAsync();
}

await host.RunAsync();
