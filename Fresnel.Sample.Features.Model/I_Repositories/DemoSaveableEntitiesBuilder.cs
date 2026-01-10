// SPDX-FileCopyrightText: Copyright (c) 2022-2026 Envivo Software
// SPDX-License-Identifier: Apache-2.0
using Envivo.Fresnel.ModelTypes.Interfaces;
using Envivo.Fresnel.Sample.Features.Model.A_Objects.Basics;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Envivo.Fresnel.Sample.Features.Model.I_Repositories
{
    public class DemoSaveableEntitiesBuilder : IDomainDependency
    {
        public IEnumerable<SaveableEntity> Build()
        {
            var startDate = DateTime.Now.AddDays(-25);

            var results =
                Enumerable.Range(1, 50)
                .Select(i => new SaveableEntity
                {
                    Id = Guid.NewGuid(),
                    Name = $"{nameof(SaveableEntity)} {i}",
                    Description = $"This is the description for item {i}",
                    CreatedAt = startDate.AddDays(-i)
                })
                .ToList();

            return results;
        }
    }
}
