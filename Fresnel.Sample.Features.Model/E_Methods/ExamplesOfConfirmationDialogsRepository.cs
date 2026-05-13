using Envivo.Fresnel.ModelTypes.Persistence;
using Envivo.Fresnel.ModelTypes.Persistence.Classes;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Envivo.Fresnel.Sample.Features.Model.E_Methods
{
    public class ExamplesOfConfirmationDialogsRepository : IRepository<ExamplesOfConfirmationDialogs>
    {
        private readonly InMemoryRepository<ExamplesOfConfirmationDialogs> _InMemoryRepository = new();

        public async Task DeleteAsync(ExamplesOfConfirmationDialogs aggregateRoot)
        {
            await _InMemoryRepository.DeleteAsync(aggregateRoot);
        }

        public Task<QueryResult<ExamplesOfConfirmationDialogs>> GetResultsAsync(QueryFilter<ExamplesOfConfirmationDialogs> queryFilter, CancellationToken cancellationToken = default)
        {
            return _InMemoryRepository.GetResultsAsync(queryFilter, cancellationToken);
        }

        public async Task<ExamplesOfConfirmationDialogs> LoadAsync(Guid id)
        {
            return await _InMemoryRepository.LoadAsync(id);
        }

        public async Task<int> SaveAsync(ExamplesOfConfirmationDialogs aggregateRoot, IEnumerable<object> newObjects, IEnumerable<object> modifiedObjects, IEnumerable<object> deletedObjects)
        {
            return await _InMemoryRepository.SaveAsync(aggregateRoot, newObjects, modifiedObjects, deletedObjects);
        }
    }
}
