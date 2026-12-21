using Envivo.Fresnel.ModelAttributes;
using Envivo.Fresnel.ModelTypes.Temporal;
using Envivo.Fresnel.ModelTypes.Visuals;
using System;
using System.Collections.Generic;

namespace Envivo.Fresnel.Sample.Features.Model.K_Charts
{
    [UiExplorer(preferredSize: UiExplorerSize.FullScreen)]
    public class ChartDemo
    {
        public Guid Id { get; init; }

        public IChartData LineChart { get; internal set; }

        public ICalendar Calendar { get; internal set; }

        public IChartData ColumnChart { get; internal set; }

        public IChartData BarChart { get; internal set; }

        public IChartData BubbleChart { get; internal set; }

        public IChartData GaugeChart { get; internal set; }

        public IChartData TreeMapChart { get; internal set; }

        /// <summary>
        /// This collection of charts is displayed inside a table
        /// </summary>
        [AllowedOperations(canAdd: false, canModify: false)]
        [Collection(
            canExpandRows: true,
            visibleColumnNames: [nameof(EmbeddedChart.ChartType)])]
        public ICollection<EmbeddedChart> CollectionOfCharts { get; internal set; }

        /// <summary>
        /// This collection of charts is displayed fully expanded
        /// </summary>
        public ExpandedCharts ExpandedCharts { get; internal set; }
    }

    [Visible(isVisibleInLibrary: false)]
    public class EmbeddedChart
    {
        public Guid Id { get; init; }

        public string ChartType => Chart?.ChartType;

        [UI(renderOption: UiRenderOption.InlineExpanded)]
        public IChartData Chart { get; internal set; }

        public override string ToString()
        {
            return ChartType;
        }
    }
}
