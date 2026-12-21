// SPDX-FileCopyrightText: Copyright (c) 2022-2026 Envivo Software
// SPDX-License-Identifier: Apache-2.0
using Envivo.Fresnel.Bootstrap.WinForms;
using Envivo.Fresnel.Features;
using Envivo.Fresnel.Sample.Features.Model;
using Envivo.Fresnel.Sample.Features.Model.G_Factories;
using Envivo.Fresnel.UI.Blazor.Telemetry;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OpenTelemetry;
using OpenTelemetry.Trace;
using System;
using System.Threading;
using System.Windows.Forms;

// WinForms needs STA:
Thread.CurrentThread.SetApartmentState(ApartmentState.Unknown);
Thread.CurrentThread.SetApartmentState(ApartmentState.STA);

ApplicationConfiguration.Initialize();

var tracerProvider =
    Sdk
    .CreateTracerProviderBuilder()
    .AddSource(ActivityFactory.SourceNames)
    .AddConsoleExporter(op =>
    {
        op.Targets =
            OpenTelemetry.Exporter.ConsoleExporterOutputTargets.Debug |
            OpenTelemetry.Exporter.ConsoleExporterOutputTargets.Console;
    })
    .Build();

var builder = new HostApplicationBuilder(args);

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

var host = builder.Build();

host.UseFresnel();

// Setup demo data before the application starts:
var demoInitialiser = host.Services.GetService<DemoInitialiser>();
if (demoInitialiser != null)
{
    await demoInitialiser.SetupDemoDataAsync();
}

var mainForm = host.Services.GetRequiredService<BlazorWinForm>();
Application.Run(mainForm);
