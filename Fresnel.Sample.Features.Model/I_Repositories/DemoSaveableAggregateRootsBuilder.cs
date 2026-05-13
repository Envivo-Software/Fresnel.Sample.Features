// SPDX-FileCopyrightText: Copyright (c) 2022-2026 Envivo Software
// SPDX-License-Identifier: Apache-2.0
using Envivo.Fresnel.ModelTypes.Persistence;
using Envivo.Fresnel.ModelTypes.Services;
using Envivo.Fresnel.ModelTypes.Structural.Classes;
using Envivo.Fresnel.Sample.Features.Model.A_Objects.Aggregates;
using Envivo.Fresnel.Sample.Features.Model.A_Objects.Basics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Envivo.Fresnel.Sample.Features.Model.I_Repositories
{
    public class DemoSaveableAggregateRootsBuilder : IDomainDependency
    {
        private readonly SaveableEntityRepository _SaveableEntityRepository;
        private readonly ExampleAggregateRootRepository _ExampleAggregateRootRepository;

        public DemoSaveableAggregateRootsBuilder
        (
            SaveableEntityRepository saveableEntityRepository,
            ExampleAggregateRootRepository exampleAggregateRootRepository
        )
        {
            _SaveableEntityRepository = saveableEntityRepository;
            _ExampleAggregateRootRepository = exampleAggregateRootRepository;
        }

        public async Task<IEnumerable<SaveableAggregateRoot>> BuildAsync()
        {
            var entityQueryFilter = new QueryFilter<SaveableEntity>(pageSize: 5);
            var entityResultsPage = await _SaveableEntityRepository.GetResultsAsync(entityQueryFilter);

            var aggregateQueryFilter = new QueryFilter<ExampleAggregateRoot>(pageSize: 5);
            var aggregateResultsPage = await _ExampleAggregateRootRepository.GetResultsAsync(aggregateQueryFilter);

            var results =
                Enumerable.Range(1, 10)
                .Select(i => new SaveableAggregateRoot
                {
                    Id = Guid.NewGuid(),
                    Name = $"{nameof(SaveableAggregateRoot)} {i}",
                    Description = $"This is the description for item {i}",

                    AssociatedEntities = entityResultsPage.Items.ToList(),

                    AssociatedAggregates =
                        aggregateResultsPage.Items
                        .Select(e => new AggregateReference<ExampleAggregateRoot>
                        {
                            Id = Guid.NewGuid(),
                            AggregateId = e.Id,
                            Description = e.Name,
                            TypeName = typeof(ExampleAggregateRoot).FullName,
                        }).ToList()
                })
                .ToList();

            return results;
        }
    }
}
