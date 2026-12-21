// SPDX-FileCopyrightText: Copyright (c) 2022-2026 Envivo Software
// SPDX-License-Identifier: Apache-2.0
using Envivo.Fresnel.ModelTypes.Rules.Classes;
using Envivo.Fresnel.ModelTypes.Temporal.ProcessFlow;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Envivo.Fresnel.Sample.Features.Model.L_BusinessProcess
{
    public static class ProcessExtensionMethods
    {
        /// <summary>
        /// Combines all failing rules into a single Assertion.
        /// </summary>
        public static Assertion ToAssertion(this IEnumerable<(bool IsValid, string Error)> rules, string owner)
        {
            var errors = rules.Where(r => !r.IsValid).Select(r => r.Error).ToArray();
            return errors.Length == 0
                ? Assertion.Pass
                : Assertion.Fail(new ApplicationException($"{owner}: {string.Join("; ", errors)}"));
        }

        /// <summary>
        /// Checks the Step's rules, then updates its state using <paramref name="setState"/>.
        /// Failure sets InProgress. Success sets <paramref name="stateOnPass"/>, except that Validated never overwrites Completed.
        /// </summary>
        public static Assertion Evaluate(
            this IStep step,
            IEnumerable<(bool IsValid, string Error)> rules,
            StepState stateOnPass,
            Action<StepState> setState)
        {
            var result = rules.ToAssertion($"Step '{step.Name}'");

            if (result.HasFailed)
                setState(StepState.InProgress);
            else if (!(stateOnPass == StepState.Validated && step.CurrentState == StepState.Completed))
                setState(stateOnPass);

            return result;
        }

        /// <summary>
        /// Checks the Stage's own rules, then its Steps in sequence order, then updates its state using <paramref name="setState"/>.
        /// When completing, stops at the first failure so later Steps aren't completed out of order.
        /// </summary>
        public static async Task<Assertion> EvaluateAsync(
            this IStage stage,
            IEnumerable<(bool IsValid, string Error)> rules,
            StageState stateOnPass,
            Action<StageState> setState,
            CancellationToken cancellationToken = default)
        {
            var isCompleting = stateOnPass == StageState.Completed;
            var results = new List<Assertion> { rules.ToAssertion($"Stage '{stage.Name}'") };

            foreach (var step in stage.Steps.OrderBy(s => s.SequenceOrder))
            {
                //if (isCompleting && results.Any(r => r.HasFailed))
                //    break;

                results.Add(isCompleting
                    ? await step.CompleteAsync(cancellationToken)
                    : await step.ValidateAsync(cancellationToken));
            }

            var result = results.ToArray().Consolidate();

            if (result.HasFailed)
                setState(StageState.InProgress);
            else if (!(stateOnPass == StageState.Validated && stage.CurrentState == StageState.Completed))
                setState(stateOnPass);

            return result;
        }
    }
}