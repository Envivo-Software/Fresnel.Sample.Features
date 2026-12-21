// SPDX-FileCopyrightText: Copyright (c) 2022-2026 Envivo Software
// SPDX-License-Identifier: Apache-2.0
using Envivo.Fresnel.ModelAttributes;
using Envivo.Fresnel.ModelTypes.Infrastructure;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Envivo.Fresnel.Sample.Features.Model.C_Properties
{
    /// <summary>
    /// A set of values for URLs and images
    /// </summary>
    public class UrlAndImageValues
    {
        /// <summary>
        /// The unique Id for this entity
        /// </summary>
        public Guid Id { get; init; }

        /// <summary>
        /// Allows a URL to be provided, and allows viewing in a separate window
        /// </summary>
        [UI(preferredControl: UiControlType.Url)]
        public string? Custom_URL { get; set; }

        /// <summary>
        /// Allows a File to be provided, and allows viewing in a separate window
        /// </summary>
        [UI(preferredControl: UiControlType.File)]
        public string? CustomFilePath { get; set; }

        /// <summary>
        /// Allows a File to be provided using an Upload control
        /// </summary>
        [UI(renderOption: UiRenderOption.InlineSimple, preferredControl: UiControlType.Upload)]
        public IFileReference UploadFile { get; private set; }

        /// <summary>
        /// Allows multiple files to be provided using an Upload control
        /// </summary>
        [UI(renderOption: UiRenderOption.InlineSimple, preferredControl: UiControlType.Upload)]
        public ICollection<IFileReference> UploadFiles { get; set; } = [];

        [UI(preferredControl: UiControlType.Progress)]
        [Range(0, 100)]
        public int Progress { get; private set; }

        [Method(relatedPropertyName: nameof(Progress))]
        public async Task ProcessUploadFiles(
            [Visible(false)]
            IProgress<int> progress,
            CancellationToken cancellationToken)
        {
            Progress = 0;
            progress.Report(Progress);

            if (UploadFiles.Count == 0)
                return;

            var increment = 100 / UploadFiles.Count;
            foreach (var file in UploadFiles)
            {
                using var stream = file.OpenReadStream(file.Size, cancellationToken);
                using var st = new StreamReader(stream);
                var content = await st.ReadToEndAsync(cancellationToken);
                Console.WriteLine($"{file.Name} is {content.Length} bytes");

                Progress += increment;
                progress.Report(Progress);
            }

            Progress = 100;
            progress.Report(Progress);
        }

        /// <summary>
        /// Displays the given image file
        /// </summary>
        [UI(preferredControl: UiControlType.Image)]
        public string? ImagePath { get; set; }

        /// <summary>
        /// Displays the given Base64 image
        /// </summary>
        [UI(preferredControl: UiControlType.Image)]
        public string? ImageAsBase64 { get; set; }
    }
}