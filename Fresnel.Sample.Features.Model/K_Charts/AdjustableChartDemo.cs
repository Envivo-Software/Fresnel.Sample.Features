using Envivo.Fresnel.ModelAttributes;
using Envivo.Fresnel.ModelTypes.Visuals;
using Envivo.Fresnel.ModelTypes.Visuals.Classes;
using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace Envivo.Fresnel.Sample.Features.Model.K_Charts
{
    [UiExplorer(preferredSize: UiExplorerSize.Maximised)]
    public class AdjustableChartDemo
    {
        private readonly Random _Random = new();
        private readonly string[] _Colors = [
            "#e81416",
            "#ffa500",
            "#faeb36",
            "#79c314",
            "#487de7",
            "#4b369d",
            "#70369d",
        ];
        private int _Max_X_Value = 180;
        private int _Max_Y_Value = 5000;

        public AdjustableChartDemo()
        {
            UpdateChart();
        }

        public Guid Id { get; init; }

        [UI(preferredControl: UiControlType.Range)]
        [Range(0, 365)]
        public int Max_X_Value
        {
            get => _Max_X_Value;
            set
            {
                _Max_X_Value = value;
                UpdateChart();
            }
        }

        [UI(preferredControl: UiControlType.Range)]
        [Range(0, 10000)]
        public int Max_Y_Value
        {
            get => _Max_Y_Value;
            set
            {
                _Max_Y_Value = value;
                UpdateChart();
            }
        }

        /// <summary>
        /// This chart will adjust based on the Min and Max values
        /// </summary>
        [UI(UiRenderOption.InlineExpanded)]
        public IChartData LineChart { get; internal set; }

        [Method(relatedPropertyName: nameof(LineChart))]
        public void UpdateChart()
        {
            LineChart = new ChartData
            {
                Id = Guid.NewGuid(),
                Series = [CreateDataSeries($"Updated at {DateTime.Now:t}")],
                ChartType = "Line"
            };
        }

        private ChartData.DataSeries CreateDataSeries(string seriesName)
        {
            var randomNumFunc = (int i) => (int)(_Random.NextDouble() * i);

            var xValues = Enumerable.Range(1, Max_X_Value);

            var dataPoints =
                xValues
                .Select(d => new ChartData.DataPoint
                {
                    Id = Guid.NewGuid(),
                    XValue = d,
                    YValue = _Random.NextDouble() * Max_Y_Value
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
