// SPDX-FileCopyrightText: Copyright (c) 2022-2026 Envivo Software
// SPDX-License-Identifier: Apache-2.0
using Envivo.Fresnel.ModelTypes.Structural;
using Envivo.Fresnel.ModelTypes.Persistence;
using System;
using System.ComponentModel.DataAnnotations;

namespace Envivo.Fresnel.Sample.Features.Model.A_Objects.Aggregates
{
    /// <summary>
    /// This is a saveable Aggregate Root, and will appear in the UI.
    /// </summary>
    public class ExampleAggregateRoot : IAggregateRoot, IPersistable
    {
        /// <inheritdoc/>
        [Key]
        public Guid Id { get; init; }

        /// <inheritdoc/>
        [ConcurrencyCheck]
        public long Version { get; set; }

        /// <summary>
        /// The name of this aggregate root
        /// </summary>
        public string? Name { get; set; }

        /// <summary>
        /// The description for this aggregate root
        /// </summary>
        public string? Description { get; set; }

        /// <inheritdoc/>
        public override string ToString()
        {
            return Name ?? base.ToString();
        }
    }
}