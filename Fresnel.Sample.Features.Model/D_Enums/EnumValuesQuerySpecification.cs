// SPDX-FileCopyrightText: Copyright (c) 2022-2026 Envivo Software
// SPDX-License-Identifier: Apache-2.0
using Envivo.Fresnel.ModelTypes.Persistence;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Envivo.Fresnel.Sample.Features.Model.D_Enums
{
    /// <summary>
    ///
    /// </summary>
    public class EnumValuesQuerySpecification : IQuerySpecification<EnumValues.IndividualOptions>
    {
        private IEnumerable<EnumValues.IndividualOptions> _FilterItems = new List<EnumValues.IndividualOptions>
        {
            EnumValues.IndividualOptions.Red,
            EnumValues.IndividualOptions.Blue
        };

        /// <summary>
        ///
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<EnumValues.IndividualOptions>> GetResultsAsync(CancellationToken cancellationToken = default)
        {
            // The requesting object may be used to determine which results to return
            return await Task.FromResult(_FilterItems);
        }
    }
}