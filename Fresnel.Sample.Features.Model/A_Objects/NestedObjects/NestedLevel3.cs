// SPDX-FileCopyrightText: Copyright (c) 2022-2026 Envivo Software
// SPDX-License-Identifier: Apache-2.0
using Envivo.Fresnel.ModelAttributes;
using Envivo.Fresnel.ModelTypes.Structural;
using System;
using System.Text.Json.Serialization;

namespace Envivo.Fresnel.Sample.Features.Model.A_Objects.NestedObjects
{
    public class NestedLevel3 : IEntity
    {
        /// <inheritdoc/>
        public Guid Id { get; init; }


        /// <summary>
        /// The name of this object
        /// </summary>
        public string? Name { get; set; }

        /// <summary>
        /// The description for this object
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// This takes you to level 4
        /// </summary>
        [UI(UiRenderOption.InlineExpanded)]
        [Relationship(RelationshipType.Owns)]
        [JsonInclude]
        public NestedLevel4 Level4 { get; internal set; } = new NestedLevel4();

        [Relationship(RelationshipType.OwnedBy)]
        [JsonInclude]
        public NestedLevel2 Parent { get; internal set; }

        /// <inheritdoc/>
        public override string ToString()
        {
            return $"{Name}";
        }
    }
}
