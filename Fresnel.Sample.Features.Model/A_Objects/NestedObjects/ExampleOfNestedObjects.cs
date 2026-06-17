// SPDX-FileCopyrightText: Copyright (c) 2022-2026 Envivo Software
// SPDX-License-Identifier: Apache-2.0
using Envivo.Fresnel.ModelAttributes;
using Envivo.Fresnel.ModelTypes.Structural;
using Envivo.Fresnel.ModelTypes.Persistence;
using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Envivo.Fresnel.Sample.Features.Model.A_Objects.NestedObjects
{
    public class ExampleOfNestedObjects : IAggregateRoot, IPersistable
    {
        public ExampleOfNestedObjects()
        {
            this.Level2 = new NestedLevel2
            {
                Parent = this
            };
        }

        /// <inheritdoc/>
        [Key]
        public Guid Id { get; init; }

        /// <inheritdoc/>
        [ConcurrencyCheck]
        public long Version { get; set; }

        /// <summary>
        /// The name of this object
        /// </summary>
        public string? Name { get; set; }

        /// <summary>
        /// The description for this object
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// This takes you to level 2
        /// </summary>
        [UI(UiRenderOption.InlineExpanded)]
        [Relationship(RelationshipType.Owns)]
        [JsonInclude]
        public NestedLevel2 Level2 { get; internal set; }

        /// <inheritdoc/>
        public override string ToString()
        {
            return $"{Name}";
        }
    }
}
