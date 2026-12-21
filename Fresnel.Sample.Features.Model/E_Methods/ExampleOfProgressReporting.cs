// SPDX-FileCopyrightText: Copyright (c) 2022-2026 Envivo Software
// SPDX-License-Identifier: Apache-2.0
using Envivo.Fresnel.ModelAttributes;
using System;
using System.ComponentModel.DataAnnotations;
using System.Threading;
using System.Threading.Tasks;

namespace Envivo.Fresnel.Sample.Features.Model.E_Methods
{
    /// <summary>
    /// This example shows how a long-running method can update a progress bar:
    /// </summary>
    public class ExampleOfProgressReporting
    {
        /// <summary>
        /// The unique Id for this entity
        /// </summary>
        public Guid Id { get; init; }

        /// <summary>
        /// The interval (in milliseconds) between each increment
        /// </summary>
        [Range(100, 1000)]
        public int IntervalBetweenUpdates { get; set; } = 250;

        [UI(preferredControl: UiControlType.Progress)]
        public int Progress { get; set; }

        /// <summary>
        /// This will update while the method executes
        /// </summary>
        public string Message { get; private set; }

        /// <summary>
        /// This method allows a Command Object to be initialsed before opening
        /// </summary>
        /// <returns></returns>
        public async Task LongRunningMethod(
            [Visible(false)]
            IProgress<int> progressReporter, 
            CancellationToken cancellationToken)
        {
            for (int i = 0; i < 100; i++)
            {
                if (cancellationToken.IsCancellationRequested)
                    break;

                await Task.Delay(IntervalBetweenUpdates);
                Progress = i;
                Message = $"Working on step number {i}";

                progressReporter.Report(i);
            }
        }
    }
}
