using Envivo.Fresnel.ModelTypes.Services;
using Envivo.Fresnel.ModelTypes.Visuals;
using Envivo.Fresnel.ModelTypes.Visuals.Classes;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Envivo.Fresnel.Sample.Features.Model.K_Charts
{
    public class ChartDemoFactory : IFactory<ChartDemo>
    {
        private readonly Random _Random = new();
        private readonly CalendarFactory _CalendarFactory;

        private readonly string[] _Colors = [
            "#e81416",
            "#ffa500",
            "#faeb36",
            "#79c314",
            "#487de7",
            "#4b369d",
            "#70369d",
        ];

        public ChartDemoFactory(CalendarFactory calendarFactory)
        {
            _CalendarFactory = calendarFactory;
        }

        public ChartDemo Create()
        {
            var daysInOneYear = Enumerable.Range(1, 365).ToArray();

            var result = new ChartDemo()
            {
                Id = Guid.NewGuid(),

                LineChart = CreateLineChart(daysInOneYear),
                ColumnChart = CreateColumnChart(daysInOneYear),
                BarChart = CreateBarChart(),
                BubbleChart = CreateBubbleChart(daysInOneYear),
                TreeMapChart = CreateTreeMapChart(daysInOneYear),
                GaugeChart = CreateGaugeChart(),
                Calendar = _CalendarFactory.Create(),
            };

            var chartsSet = new List<IChartData>
                {
                    result.LineChart,
                    result.ColumnChart,
                    result.BarChart,
                    result.BubbleChart,
                    result.GaugeChart
                }
                .Select(c => new EmbeddedChart
                {
                    Id = Guid.NewGuid(),
                    Chart = c
                })
                .ToList();

            result.CollectionOfCharts = chartsSet;

            result.ExpandedCharts = new()
            {
                Id = Guid.NewGuid(),
                CollectionOfCharts = chartsSet
            };

            return result;
        }

        private ChartData CreateLineChart(int[] daysInOneYear)
        {
            var randomNumFunc = (int i) => (int)(_Random.NextDouble() * i);

            var chartData = new ChartData
            {
                Id = Guid.NewGuid(),
                ChartType = "Line",
                Series =
                [
                    CreateDataSeries("2024", daysInOneYear, randomNumFunc),
                    CreateDataSeries("2025", daysInOneYear, randomNumFunc)
                ]
            };
            return chartData;
        }

        private ChartData CreateBarChart()
        {
            var randomNumFunc = (int i) => (int)(_Random.NextDouble() * i);
            var monthsInOneYear = Enumerable.Range(1, 12).ToArray();

            var chartData = new ChartData
            {
                Id = Guid.NewGuid(),
                ChartType = "Bar",
                Series =
                [
                    CreateDataSeries("2020", monthsInOneYear, randomNumFunc),
                    CreateDataSeries("2021", monthsInOneYear, randomNumFunc)
                ]
            };
            return chartData;
        }

        private ChartData CreateBubbleChart(int[] daysInOneYear)
        {
            var randomNumFunc = (int i) => (int)(_Random.NextDouble() * i);

            var chartData = new ChartData
            {
                Id = Guid.NewGuid(),
                ChartType = "Bubble",
                Series = [
                    CreateBubbleChartDataSeries("2021", daysInOneYear, randomNumFunc),
                    CreateBubbleChartDataSeries("2022", daysInOneYear, randomNumFunc),
                    CreateBubbleChartDataSeries("2023", daysInOneYear, randomNumFunc)
                ]
            };
            return chartData;

            IChartData.IDataSeries CreateBubbleChartDataSeries(string seriesName, int[] daysInOneYear, Func<int, int> randomNumFunc)
            {
                var dataPoints =
                    daysInOneYear
                    .Select(d => new ChartData.DataPoint
                    {
                        Id = Guid.NewGuid(),
                        XValue = d,
                        YValue = randomNumFunc(d),
                        PointName = $"Day {d}",
                        Size = d,
                        HexColour = GetRandomColour()
                    })
                    .OrderBy(d => d.Id)
                    .Take(15)
                    .ToArray();

                var result = new ChartData.DataSeries
                {
                    Id = Guid.NewGuid(),
                    SeriesName = seriesName,
                    Points = dataPoints,
                    HexColour = GetRandomColour()
                };
                return result;
            }
        }

        private ChartData CreateColumnChart(int[] daysInOneYear)
        {
            var randomNumFunc = (int i) => (int)(_Random.NextDouble() * i);

            var chartData = new ChartData
            {
                Id = Guid.NewGuid(),
                ChartType = "Column",
                Series =
                [
                    CreateDataSeries("2021", daysInOneYear, randomNumFunc),
                    CreateDataSeries("2022", daysInOneYear, randomNumFunc),
                    CreateDataSeries("2023", daysInOneYear, randomNumFunc)
                ]
            };
            return chartData;
        }

        private IChartData CreateGaugeChart()
        {
            var series =
                Enumerable.Range(1, 5)
                .Select(i => new ChartData.DataSeries
                {
                    Id = Guid.NewGuid(),
                    SeriesName = $"Series {i}",
                    Points = [new ChartData.DataPoint
                    {
                        Size = _Random.NextDouble()
                    }]
                })
                .ToArray();

            var chartData = new ChartData
            {
                Id = Guid.NewGuid(),
                ChartType = "Gauge",
                Series = series
            };

            return chartData;
        }

        private ChartData CreateTreeMapChart(int[] daysInOneYear)
        {
            var randomNumFunc = (int i) => (int)(_Random.NextDouble() * i);

            var points =
                daysInOneYear
                .Take(90)
                .Select(d => new ChartData.DataPoint
                {
                    Id = Guid.NewGuid(),
                    PointName = $"Day {d}",
                    Size = randomNumFunc(100),
                })
                .ToArray();

            var series = new ChartData.DataSeries
            {
                Id = Guid.NewGuid(),
                SeriesName = "Q1 Breakdown",
                Points = points
            };

            var chartData = new ChartData
            {
                Id = Guid.NewGuid(),
                ChartType = "Treemap",
                Series = [series]
            };

            return chartData;
        }

        private ChartData.DataSeries CreateDataSeries(string seriesName, int[] xValues, Func<int, int> randomNumFunc)
        {
            var dataPoints =
                xValues
                .Select(d => new ChartData.DataPoint
                {
                    Id = Guid.NewGuid(),
                    XValue = d,
                    YValue = randomNumFunc(d)
                })
                .ToArray();

            var result = new ChartData.DataSeries
            {
                Id = Guid.NewGuid(),
                SeriesName = seriesName,
                Points = dataPoints,
                HexColour = GetRandomColour()
            };
            return result;
        }

        private string GetRandomColour()
        {
            return _Colors[_Random.Next(_Colors.Length - 1)];
        }

    }
}
