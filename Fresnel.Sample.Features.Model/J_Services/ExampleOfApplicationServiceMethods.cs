// SPDX-FileCopyrightText: Copyright (c) 2022-2026 Envivo Software
// SPDX-License-Identifier: Apache-2.0
using Envivo.Fresnel.ModelTypes.Rules.Classes;
using Envivo.Fresnel.ModelTypes.Services;
using Envivo.Fresnel.Sample.Features.Model.A_Objects.Aggregates;
using System;
using System.Threading.Tasks;

namespace Envivo.Fresnel.Sample.Features.Model.J_Services
{
    /// <summary>
    /// These Application Service methods are exposed on the Domain Object instance
    /// </summary>
    public class ExampleOfApplicationServiceMethods : IApplicationService<ExampleAggregateRoot>
    {
        /// <summary>
        /// Performs some long running operation for the given object
        /// </summary>
        /// <param name="context"></param>
        /// <returns></returns>
        public async Task<Assertion> LongRunningAsyncMethod(ExampleAggregateRoot context)
        {
            ArgumentNullException.ThrowIfNull(context);

            // Some long running async task here:
            await Task.Delay(1000);

            return Assertion.Pass;
        }
    }
}
