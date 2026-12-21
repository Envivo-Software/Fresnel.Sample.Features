// SPDX-FileCopyrightText: Copyright (c) 2022-2026 Envivo Software
// SPDX-License-Identifier: Apache-2.0
﻿using Envivo.Fresnel.ModelAttributes;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Envivo.Fresnel.Sample.Features.Model.K_Charts
{
    [Visible(isVisibleInLibrary: false)]
    public class ExpandedCharts
    {
        public Guid Id { get; init; }

        [UI(renderOption: UiRenderOption.InlineExpandedCollectionObjects)]
        [Display(Name = " ")]
        public ICollection<EmbeddedChart> CollectionOfCharts { get; internal set; }
    }
}
