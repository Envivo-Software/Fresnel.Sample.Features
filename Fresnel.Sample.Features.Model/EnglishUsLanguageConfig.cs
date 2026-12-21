// SPDX-FileCopyrightText: Copyright (c) 2022-2026 Envivo Software
// SPDX-License-Identifier: Apache-2.0
using Envivo.Fresnel.ModelAttributes.Localisation;
using Envivo.Fresnel.Sample.Features.Model.M_LocaleSupport;

namespace Envivo.Fresnel.Sample.Features.Model
{
    public class EnglishLanguageConfig : LanguageConfigBase
    {
        public override string LanguageCode => "en-US";

        /// <inheritdoc/>
        public override void Initialise()
        {
            ConfigureClass<MultiLanguageObject>()
                .WithEntry(new("Multi Language Object", "This object supports different languages"))
                .Property(o => o.Id, new("Entity ID", "The unique identifier for this entity"))
                .Property(o => o.Utilisation, new("Utilization", "Usage information or detailed description"))

                .Method(o => o.AnAction, new("Execute Action", "Performs a specific action based on two integer inputs"))
                .MethodParameter(o => o.AnAction, "parameterA", new("First Input Value", "The first numeric input value"))
                .MethodParameter(o => o.AnAction, "parameterB", new("Second Input Value", "The second numeric input value"))
                ;
        }
    }

}
