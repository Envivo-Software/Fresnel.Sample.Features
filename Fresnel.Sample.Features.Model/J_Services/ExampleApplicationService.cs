// SPDX-FileCopyrightText: Copyright (c) 2022-2026 Envivo Software
// SPDX-License-Identifier: Apache-2.0
using Envivo.Fresnel.ModelAttributes;
using Envivo.Fresnel.ModelTypes.Services;
using System.Threading.Tasks;

namespace Envivo.Fresnel.Sample.Features.Model.J_Services
{
    /// <summary>
    /// This Application Service provides access to logic without instantiating an object
    /// </summary>
    public class ExampleApplicationService : IApplicationService
    {
        /// <summary>
        /// Uploads a file to the server
        /// </summary>
        /// <param name="file">Provide the file to be uploaded to the server</param>
        public Task UploadFile([UI(preferredControl: UiControlType.File)] string file)
        {
            return Task.CompletedTask;
        }

        public Task<string?> DownloadFile()
        {
            return Task.FromResult<string?>("Done!");
        }
    }
}
