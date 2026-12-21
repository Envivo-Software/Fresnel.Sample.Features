// SPDX-FileCopyrightText: Copyright (c) 2022-2026 Envivo Software
// SPDX-License-Identifier: Apache-2.0
using System;

namespace Envivo.Fresnel.Sample.Features.Model.M_LocaleSupport
{
    /// <summary>
    /// This object supports different languages
    /// </summary>
    public class MultiLanguageObject
    {
        /// <summary>
        /// The unique Id for this entity
        /// </summary>
        public Guid Id { get; init; }

        /// <summary>
        /// This property will have different language descriptions depending on the selected locale
        /// </summary>
        public string? Utilisation { get; set; }

        /// <summary>
        /// This method will have different language descriptions depending on the selected locale
        /// </summary>
        public void AnAction(int parameterA, int parameterB)
        {

        }
    }
}
