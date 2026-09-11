// SPDX-FileCopyrightText: Copyright (c) 2022-2026 Envivo Software
// SPDX-License-Identifier: Apache-2.0
using Envivo.Fresnel.ModelTypes.Rules.Classes;
using Envivo.Fresnel.ModelTypes.Temporal.ProcessFlow;
using System;
using System.Linq;

namespace Envivo.Fresnel.Sample.Features.Model.L_BusinessProcess
{
    public static class ProcessExtensionMethods
    {
        public static Assertion CreateDefaultAssertion(this IStage stage)
        {
            return
                stage.CurrentState == StageState.Completed ?
                Assertion.Pass :
                Assertion.Fail(new ApplicationException($"Stage '{stage.Name}' is still in the {stage.CurrentState} state"));
        }

        public static Assertion CreateDefaultAssertion(this IStep step)
        {
            return
                step.CurrentState == StepState.Completed ?
                Assertion.Pass :
                Assertion.Fail(new ApplicationException($"Step '{step.Name}' is still in the {step.CurrentState} state"));
        }

        /// <summary>
        /// Evaluates the rules. If all pass, invokes <paramref name="onPass"/> (e.g. to mark the step Completed).
        /// </summary>
        public static Assertion Validate(this IStep step, (bool IsValid, string Error)[] rules, Action? onPass = null)
        {
            var errors = rules.Where(r => !r.IsValid).Select(r => r.Error).ToArray();
            if (errors.Length > 0)
                return Assertion.Fail(new ApplicationException($"Step '{step.Name}': {string.Join("; ", errors)}"));

            onPass?.Invoke();
            return Assertion.Pass;
        }
    }
}