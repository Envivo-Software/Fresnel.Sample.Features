using Envivo.Fresnel.ModelTypes.Persistence;
using Envivo.Fresnel.ModelTypes.Services;
using Envivo.Fresnel.Sample.Features.Model.A_Objects.Aggregates;
using Envivo.Fresnel.Sample.Features.Model.I_Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Envivo.Fresnel.Sample.Features.Model
{
    public class DemoInitialiser : IDomainDependency
    {
        private readonly SaveableAggregateRootRepository _SaveableAggregateRootRepository;
        private readonly DemoSaveableAggregateRootsBuilder _DemoSaveableAggregateRootsBuilder;
        private readonly SaveableEntityRepository _SaveableEntityRepository;
        private readonly ExamplesOfEagerLoadedPropertiesRepository _ExamplesOfEagerLoadedPropertiesRepository;
        private readonly DemoExamplesOfEagerLoadedPropertiesBuilder _DemoExamplesOfEagerLoadedPropertiesBuilder;
        private readonly DemoSaveableEntitiesBuilder _DemoSaveableEntitiesBuilder;
        private readonly ExampleAggregateRootRepository _ExampleAggregateRootRepository;
        private readonly DemoExampleAggregateRootsBuilder _DemoExampleAggregateRootsBuilder;
        private readonly ExampleOfNestedObjectsRepository _ExampleOfNestedObjectsRepository;
        private readonly DemoExampleOfNestedObjectsBuilder _DemoExampleOfNestedObjectsBuilder;

        public DemoInitialiser
        (
            ExampleAggregateRootRepository anotherAggregateRootRepository,
            DemoExampleAggregateRootsBuilder demoExampleAggregateRootsBuilder,

            ExampleOfNestedObjectsRepository nestedExampleObjectRepository,
            DemoExampleOfNestedObjectsBuilder demoExampleOfNestedObjectsBuilder,

            SaveableAggregateRootRepository saveableAggregateRootRepository,
            DemoSaveableAggregateRootsBuilder demoSaveableAggregateRootsBuilder,

            SaveableEntityRepository saveableEntityRepository,
            DemoSaveableEntitiesBuilder demoSaveableEntitiesBuilder,

            ExamplesOfEagerLoadedPropertiesRepository examplesOfEagerLoadedPropertiesRepository,
            DemoExamplesOfEagerLoadedPropertiesBuilder demoExamplesOfEagerLoadedPropertiesBuilder
        )
        {
            _ExampleAggregateRootRepository = anotherAggregateRootRepository;
            _DemoExampleAggregateRootsBuilder = demoExampleAggregateRootsBuilder;
            _ExampleOfNestedObjectsRepository = nestedExampleObjectRepository;
            _DemoExampleOfNestedObjectsBuilder = demoExampleOfNestedObjectsBuilder;
            _SaveableAggregateRootRepository = saveableAggregateRootRepository;
            _DemoSaveableAggregateRootsBuilder = demoSaveableAggregateRootsBuilder;
            _SaveableEntityRepository = saveableEntityRepository;
            _DemoSaveableEntitiesBuilder = demoSaveableEntitiesBuilder;
            _ExamplesOfEagerLoadedPropertiesRepository = examplesOfEagerLoadedPropertiesRepository;
            _DemoExamplesOfEagerLoadedPropertiesBuilder = demoExamplesOfEagerLoadedPropertiesBuilder;
        }

        public async Task SetupDemoDataAsync()
        {
            if (!await HasAnyAsync(_ExampleAggregateRootRepository))
                await SaveToRepo(_ExampleAggregateRootRepository, _DemoExampleAggregateRootsBuilder.Build());

            if (!await HasAnyAsync(_ExampleOfNestedObjectsRepository))
                await SaveToRepo(_ExampleOfNestedObjectsRepository, _DemoExampleOfNestedObjectsBuilder.Build());

            if (!await HasAnyAsync(_SaveableEntityRepository))
                await SaveToRepo(_SaveableEntityRepository, _DemoSaveableEntitiesBuilder.Build());

            if (!await HasAnyAsync(_SaveableAggregateRootRepository))
                await SaveToRepo(_SaveableAggregateRootRepository, await _DemoSaveableAggregateRootsBuilder.BuildAsync());

            if (!await HasAnyAsync(_ExamplesOfEagerLoadedPropertiesRepository))
                await SaveToRepo(_ExamplesOfEagerLoadedPropertiesRepository, await _DemoExamplesOfEagerLoadedPropertiesBuilder.BuildAsync());
        }

        private async Task<bool> HasAnyAsync<T>(IRepository<T> repository)
            where T : class
        {
            var queryFilter = new QueryFilter<T>(pageSize: 100);
            var resultsPage = await repository.GetResultsAsync(queryFilter);

            return resultsPage.Items.Any();
        }

        private async Task SaveToRepo<T>(IRepository<T> repo, IEnumerable<T> items)
            where T : class
        {
            foreach (var singleItem in items)
            {
                await repo.SaveAsync(singleItem, new[] { singleItem }, Array.Empty<object>(), Array.Empty<object>());
            }
        }
    }
}
