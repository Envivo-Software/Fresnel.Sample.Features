// SPDX-FileCopyrightText: Copyright (c) 2022-2026 Envivo Software
// SPDX-License-Identifier: Apache-2.0
using Envivo.Fresnel.ModelAttributes.Localisation;
using Envivo.Fresnel.Sample.Features.Model.M_LocaleSupport;

namespace Envivo.Fresnel.Sample.Features.Model
{
    public class JapaneseLanguageConfig : LanguageConfigBase
    {
        public override string LanguageCode => "ja-JP";

        /// <inheritdoc/>
        public override void Initialise()
        {
            ConfigureClass<MultiLanguageObject>()
                .WithEntry(new("マルチ言語オブジェクト", "このオブジェクトは複数の言語をサポートします"))
                .Property(o => o.Id, new("エンティティID", "このエンティティの固有ID"))
                .Property(o => o.Utilisation, new("使用詳細", "使用情報または詳細な説明"))

                .Method(o => o.AnAction, new("アクションを実行", "2つの数値入力に基づいて特定のアクションを実行します"))
                .MethodParameter(o => o.AnAction, "parameterA", new("第1パラメータ", "最初の数値入力値"))
                .MethodParameter(o => o.AnAction, "parameterB", new("第2パラメータ", "2番目の数値入力値"))
                ;
        }
    }
}
