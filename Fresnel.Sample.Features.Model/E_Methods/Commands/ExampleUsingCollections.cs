// SPDX-FileCopyrightText: Copyright (c) 2022-2026 Envivo Software
// SPDX-License-Identifier: Apache-2.0
using Envivo.Fresnel.ModelAttributes;
using Envivo.Fresnel.ModelTypes.Commands;
using Envivo.Fresnel.ModelTypes.Structural;
using Envivo.Fresnel.Sample.Features.Model.A_Objects.Basics;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

namespace Envivo.Fresnel.Sample.Features.Model.E_Methods.Commands
{
    /// <summary>
    /// An example of a Command object, that uses Properties to represent 'parameters'.
    /// This also shows how properties are updated if the context changes.
    /// </summary>
    public class ExampleUsingCollections :
        ICommandObject,
        ICommandFunction<ExamplesOfMethods, string>,
        ICommandObjectSetup<ExamplesOfMethods>,
        IValueObject
    {
        public Guid Id { get; init; }

        public ExampleUsingCollections()
        {
            for (var i = 1; i <= 10; i++)
            {
                AllAvailableObjects.Add(new ExampleBasicObject
                {
                    Id = Guid.NewGuid(),
                    Name = $"Item {i:00}"
                });
            }
        }

        /// <summary>
        /// This example shows how the Command can be pre-configured from a related domain object
        /// </summary>
        /// <param name="context"></param>
        /// <returns></returns>
        public Task SetupAsync(ExamplesOfMethods context)
        {
            AllAvailableObjects.Clear();
            for (var i = 1; i <= 10; i++)
            {
                AllAvailableObjects.Add(new ExampleBasicObject
                {
                    Id = Guid.NewGuid(),
                    Name = $"Item {i:00}"
                });
            }

            return Task.CompletedTask;
        }

        [AllowedOperations(canAdd: false, canRemove: false, canClear: false)]
        [Visible(false)]
        public ICollection<ExampleBasicObject> AllAvailableObjects { get; } = new List<ExampleBasicObject>();

        /// <summary>
        /// Items selected from this set are not available in Set B
        /// </summary>
        [UI(UiRenderOption.InlineExpanded)]
        [Relationship(RelationshipType.Has)]
        [FilterQuerySpecification(typeof(SetA_QuerySpecification))]
        public ICollection<ExampleBasicObject> SetA { get; } = new List<ExampleBasicObject>();

        /// <summary>
        /// Items selected from this set are not available in Set A
        /// </summary>
        [UI(UiRenderOption.InlineExpanded)]
        [Relationship(RelationshipType.Has)]
        [FilterQuerySpecification(typeof(SetB_QuerySpecification))]
        public ICollection<ExampleBasicObject> SetB { get; } = new List<ExampleBasicObject>();

        public bool IsReadyToExecute => (SetA.Any() || SetB.Any());

        /// <summary>
        /// Executes the command when items are added to SetA and SetB
        /// </summary>
        /// <returns></returns>
        public void Execute()
        {
            // Do something with the SetA and SetB 'parameters'
            var msg = $"Executed with {SetA.Count} items in SetA, and {SetB.Count} items in SetB";
            Trace.TraceInformation(msg);
        }

        /// <summary>
        /// Executes the command when items are added to SetA and SetB, and within the context of a parent object
        /// </summary>
        /// <returns></returns>
        public string Execute(ExamplesOfMethods context)
        {
            // We can also do something with the object that triggered this method:
            var msg = $"Executed within the context of '{context}', with {SetA.Count} items in SetA, and {SetB.Count} items in SetB";
            Trace.TraceInformation(msg);
            return msg;
        }
    }
}