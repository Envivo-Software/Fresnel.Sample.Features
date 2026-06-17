// SPDX-FileCopyrightText: Copyright (c) 2022-2026 Envivo Software
// SPDX-License-Identifier: Apache-2.0
using Envivo.Fresnel.ModelTypes.Persistence;
using Envivo.Fresnel.Sample.Features.Model.A_Objects.Aggregates;
using Envivo.Fresnel.Sample.Features.Model.A_Objects.Basics;
using Envivo.Fresnel.Sample.Features.Model.B_Collections;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Envivo.Fresnel.Sample.Features.Model.H_Queries
{
    public class SaveableEntityQuerySpecification : IQuerySpecification<SaveableEntity>
    {
        private List<SaveableEntity> _SaveableEntities;

        public SaveableEntityQuerySpecification()
        {
            _SaveableEntities =
                Enumerable.Range(1, 10)
                .Select(i => new SaveableEntity
                {
                    Id = Guid.NewGuid(),
                    Name = $"{nameof(SaveableEntity)} {i}",
                    Description = "A description goes here"
                })
                .ToList();
        }

        public async Task<IEnumerable<SaveableEntity>> GetResultsAsync(CancellationToken cancellationToken = default)
        {
            return await Task.FromResult(_SaveableEntities.AsEnumerable());
        }

        public async Task<IEnumerable<SaveableEntity>> GetResultsAsync(ExampleOfCollectionProperties requestor, CancellationToken cancellationToken = default)
        {
            // Here we may use the requestor as part of the query clause:
            if (requestor != null)
            {
                // Execute custom filtering here
            }

            return await Task.FromResult(_SaveableEntities.AsEnumerable());
        }

        public async Task<IEnumerable<SaveableEntity>> GetResultsAsync(SaveableAggregateRoot requestor)
        {
            // Here we may use the requestor as part of the query clause:
            if (requestor != null)
            {
                // Execute custom filtering here
            }

            return await Task.FromResult(_SaveableEntities.AsEnumerable());
        }

        public async Task<IEnumerable<SaveableEntity>> GetResultsAsync(SaveableAggregateRoot requestor1, ExampleOfCollectionProperties requestor2)
        {
            // We could also use multiple requestors as part of the query clause:
            if (requestor1 != null && requestor2 != null)
            {
                // Execute custom filtering here
            }

            return await Task.FromResult(_SaveableEntities.AsEnumerable());
        }
    }
}