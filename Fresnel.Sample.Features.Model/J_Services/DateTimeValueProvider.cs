// SPDX-FileCopyrightText: Copyright (c) 2022-2026 Envivo Software
// SPDX-License-Identifier: Apache-2.0
using Envivo.Fresnel.ModelTypes.Infrastructure;
using System;

namespace Envivo.Fresnel.Sample.Features.Model.J_Services
{
    /// <summary>
    /// Provides a DateTime value using DateTime.Now
    /// </summary>
    public class DateTimeValueProvider : IValueProvider<object, DateTime>
    {
        /// <inheritdoc/>
        /// <param name="context"></param>
        /// <returns></returns>
        public DateTime GetValue(object context)
        {
            return DateTime.Now;
        }
    }
}