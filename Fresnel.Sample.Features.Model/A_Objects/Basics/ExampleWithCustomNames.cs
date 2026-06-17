// SPDX-FileCopyrightText: Copyright (c) 2022-2026 Envivo Software
// SPDX-License-Identifier: Apache-2.0
using Envivo.Fresnel.ModelTypes.Structural;
using System;

namespace Envivo.Fresnel.Sample.Features.Model.A_Objects.Basics
{
    /// <summary>
    /// This object appears with different names in the UI. The configuration is in the ModelConfig class.
    /// </summary>
    public class ExampleWithCustomNames : IEntity
    {
        /// <inheritdoc/>
        public Guid Id { get; init; }

        public bool A_Boolean { get; set; }

        public string? A_String { get; set; }

        public int An_Int { get; set; }

        public double A_Double { get; set; }

        public DateTime A_DateTime { get; set; }

        public void A_Method(string property1, string property2)
        {
        }
    }
}