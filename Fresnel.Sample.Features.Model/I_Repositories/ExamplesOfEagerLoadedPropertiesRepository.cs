// SPDX-FileCopyrightText: Copyright (c) 2022-2026 Envivo Software
// SPDX-License-Identifier: Apache-2.0
using Envivo.Fresnel.ModelTypes.Persistence;
using Envivo.Fresnel.ModelTypes.Persistence.Classes;
using Envivo.Fresnel.Sample.Features.Model.A_Objects.RelationshipExamples;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Envivo.Fresnel.Sample.Features.Model.I_Repositories
{
    /// <summary>
    /// An example of a simple in-memory Repository
    /// </summary>
    public class ExamplesOfEagerLoadedPropertiesRepository : IRepository<ExamplesOfEagerLoadedProperties>
    {
        private readonly InMemoryRepository<ExamplesOfEagerLoadedProperties> _InMemoryRepository = new();

        /// <inheritdoc/>
        /// <param name="aggregateRoot"></param>
        /// <returns></returns>
        public async Task DeleteAsync(ExamplesOfEagerLoadedProperties aggregateRoot)
        {
            await _InMemoryRepository.DeleteAsync(aggregateRoot);
        }

        /// <inheritdoc/>
        public Task<QueryResult<ExamplesOfEagerLoadedProperties>> GetResultsAsync(QueryFilter<ExamplesOfEagerLoadedProperties> queryFilter, CancellationToken cancellationToken = default)
        {
            return _InMemoryRepository.GetResultsAsync(queryFilter, cancellationToken);
        }

        /// <inheritdoc/>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ExamplesOfEagerLoadedProperties> LoadAsync(Guid id)
        {
            return await _InMemoryRepository.LoadAsync(id);
        }

        /// <inheritdoc/>
        /// <param name="aggregateRoot"></param>
        /// <param name="newObjects"></param>
        /// <param name="modifiedObjects"></param>
        /// <param name="deletedObjects"></param>
        /// <returns></returns>
        public async Task<int> SaveAsync(ExamplesOfEagerLoadedProperties aggregateRoot, IEnumerable<object> newObjects, IEnumerable<object> modifiedObjects, IEnumerable<object> deletedObjects)
        {
            return await _InMemoryRepository.SaveAsync(aggregateRoot, newObjects, modifiedObjects, deletedObjects);
        }
    }
}
