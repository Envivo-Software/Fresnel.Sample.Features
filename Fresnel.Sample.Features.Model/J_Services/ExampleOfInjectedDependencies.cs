// SPDX-FileCopyrightText: Copyright (c) 2022-2026 Envivo Software
// SPDX-License-Identifier: Apache-2.0
using Envivo.Fresnel.ModelTypes.Structural;
using System;
using System.Threading.Tasks;

namespace Envivo.Fresnel.Sample.Features.Model.J_Services
{
    /// <summary>
    /// This object has an Application Service automatically injected into it
    /// </summary>
    public class ExampleOfInjectedDependencies : IEntity
    {
        public Guid Id { get; init; }

        /// <summary>
        /// This service is injected, and will not appear in the UI
        /// </summary>
        public ExampleApplicationService InjectedService { get; set; }

        /// <summary>
        /// Invokes a method using the injected Domain Service
        /// </summary>
        /// <returns></returns>
        public Task<string?> InvokeService()
        {
            return InjectedService?.DownloadFile();
        }
    }
}