// SPDX-FileCopyrightText: Copyright (c) 2022-2026 Envivo Software
// SPDX-License-Identifier: Apache-2.0
using Envivo.Fresnel.ModelAttributes;
using Envivo.Fresnel.ModelTypes.Persistence;
using System;
using System.ComponentModel.DataAnnotations;

namespace Envivo.Fresnel.Sample.Features.Model.I_Repositories
{
    /// <summary>
    /// This object is auto-saved when its Explorer is closed
    /// </summary>
    [AutoSave(trigger: AutoSaveTrigger.OnExplorerClosed)]
    public class AutoSaveOnExplorerClosed : IPersistable
    {
        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        [Key]
        public Guid Id { get; init; }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        [ConcurrencyCheck]
        public long Version { get; set; }

        /// <summary>
        /// This is a normal Text property
        /// </summary>
        public string? NormalText { get; set; }

        /// <summary>
        /// This is a Text property with a public Getter, but a hidden Setter.
        /// </summary>
        public string? ReadOnlyText
        {
            get { return NormalText; }
            internal set { NormalText = value; }
        }

        /// <summary>
        /// This is a Number with a range of -30 and +30.
        /// </summary>
        [Range(-30, 30, ErrorMessage = "Please provide a value between -30 and +30")]
        [UI(preferredControl: UiControlType.Range)]
        public int NumberValue { get; set; }
    }
}