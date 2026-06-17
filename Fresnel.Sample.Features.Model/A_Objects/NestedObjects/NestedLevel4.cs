// SPDX-FileCopyrightText: Copyright (c) 2022-2026 Envivo Software
// SPDX-License-Identifier: Apache-2.0
using Envivo.Fresnel.ModelAttributes;
using Envivo.Fresnel.ModelTypes.Structural;
using System;
using System.Text.Json.Serialization;

namespace Envivo.Fresnel.Sample.Features.Model.A_Objects.NestedObjects
{
    public class NestedLevel4 : IEntity
    {
        /// <inheritdoc/>
        public Guid Id { get; init; }


        /// <summary>
        /// The name of this object
        /// </summary>
        public string? Name { get; set; } = "Level 4";

        /// <summary>
        /// The description for this object
        /// </summary>
        public string? Description { get; set; }

        [Relationship(RelationshipType.OwnedBy)]
        [JsonInclude]
        public NestedLevel3 Parent { get; set; }

        /// <inheritdoc/>
        public override string ToString()
        {
            return $"{Name}";
        }
    }
}