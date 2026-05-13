// SPDX-FileCopyrightText: Copyright (c) 2022-2026 Envivo Software
// SPDX-License-Identifier: Apache-2.0
using Envivo.Fresnel.ModelTypes.Persistence;
using Envivo.Fresnel.ModelTypes.Services;
using Envivo.Fresnel.ModelTypes.Structural.Classes;
using Envivo.Fresnel.Sample.Features.Model.A_Objects.Aggregates;
using Envivo.Fresnel.Sample.Features.Model.A_Objects.RelationshipExamples;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Envivo.Fresnel.Sample.Features.Model.I_Repositories
{
    public class DemoExamplesOfEagerLoadedPropertiesBuilder : IDomainDependency
    {
        private readonly ExampleAggregateRootRepository _ExampleAggregateRootRepository;

        public DemoExamplesOfEagerLoadedPropertiesBuilder(ExampleAggregateRootRepository exampleAggregateRootRepository)
        {
            _ExampleAggregateRootRepository = exampleAggregateRootRepository;
        }

        public async Task<IEnumerable<ExamplesOfEagerLoadedProperties>> BuildAsync()
        {
            var queryFilter = new QueryFilter<ExampleAggregateRoot>();
            var resultsPage = await _ExampleAggregateRootRepository.GetResultsAsync(queryFilter);

            var childrenSubset = resultsPage.Items.Take(5);
            var lastChild = resultsPage.Items.Last();

            var results =
                Enumerable.Range(1, 10)
                .Select(i => new ExamplesOfEagerLoadedProperties
                {
                    Id = Guid.NewGuid(),
                    Name = $"{nameof(SaveableAggregateRoot)} {i}",
                    Description = $"This is the description for item {i}",
                    EagerLoadedChild = CreateAggregateReference(lastChild),
                    EagerLoadedChildren =
                        childrenSubset
                        .Select(e => CreateAggregateReference(e)).ToList()
                })
                .ToList();

            return results;
        }

        private static AggregateReference<ExampleAggregateRoot> CreateAggregateReference(ExampleAggregateRoot e)
        {
            return new AggregateReference<ExampleAggregateRoot>
            {
                Id = Guid.NewGuid(),
                AggregateId = e.Id,
                Description = e.Name,
                TypeName = typeof(ExampleAggregateRoot).FullName,
            };
        }
    }
}
