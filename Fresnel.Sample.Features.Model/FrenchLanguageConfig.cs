// SPDX-FileCopyrightText: Copyright (c) 2022-2026 Envivo Software
// SPDX-License-Identifier: Apache-2.0
using Envivo.Fresnel.ModelAttributes.Localisation;
using Envivo.Fresnel.Sample.Features.Model.M_LocaleSupport;

namespace Envivo.Fresnel.Sample.Features.Model
{
    public class FrenchLanguageConfig : LanguageConfigBase
    {
        public override string LanguageCode => "fr-FR";

        /// <inheritdoc/>
        public override void Initialise()
        {
            ConfigureClass<MultiLanguageObject>()
                .WithEntry(new("Objet MultiLangue", "Cet objet prend en charge plusieurs langues"))
                .Property(o => o.Id, new("Identifiant de l'entité", "L'identifiant unique de cette entité"))
                .Property(o => o.Utilisation, new("Détails d'utilisation", "Informations d'utilisation ou description détaillée"))

                .Method(o => o.AnAction, new("Exécuter l'action", "Réalise une action spécifique basée sur deux entrées numériques"))
                .MethodParameter(o => o.AnAction, "parameterA", new("Premier paramètre", "La première valeur numérique d'entrée"))
                .MethodParameter(o => o.AnAction, "parameterB", new("Deuxième paramètre", "La deuxième valeur numérique d'entrée"))
                ;
        }
    }
}
