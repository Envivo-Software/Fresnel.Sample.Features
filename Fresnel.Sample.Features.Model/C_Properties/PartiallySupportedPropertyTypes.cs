// SPDX-FileCopyrightText: Copyright (c) 2022-2026 Envivo Software
// SPDX-License-Identifier: Apache-2.0
using System;
using System.Collections.Generic;

namespace Envivo.Fresnel.Sample.Features.Model.C_Properties
{
    /// <summary>
    /// A set of properties that are not supported in the UI
    /// </summary>
    public class PartiallySupportedPropertyTypes
    {
        public Guid Id { get; init; }

        public Guid Guid { get; set; }

        public ICollection<string> StringCollection { get; set; } = new List<string>() { "1", "2", "3"};

        public IEnumerable<string> StringEnumerable { get; set; } = new string[0];

        public string[] StringArray { get; set; } = new string[0];

        public IEnumerable<int> IntEnumerable { get; set; } = new int[0];

        public int[] IntArray { get; set; } = new int[0];

        public Dictionary<int, string> DictionaryOfStrings { get; set; } = new();

    }
}
