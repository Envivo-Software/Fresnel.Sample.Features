// SPDX-FileCopyrightText: Copyright (c) 2022-2026 Envivo Software
// SPDX-License-Identifier: Apache-2.0
using Envivo.Fresnel.ModelAttributes;
using Envivo.Fresnel.ModelTypes.Rules.Classes;
using Envivo.Fresnel.ModelTypes.Temporal;
using Envivo.Fresnel.ModelTypes.Temporal.Classes;
using Envivo.Fresnel.ModelTypes.Temporal.ProcessFlow;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Envivo.Fresnel.Sample.Features.Model.L_BusinessProcess
{
    /// <summary>
    /// A guided Sales Order Process from start to finish.
    /// </summary>
    [UiExplorer(preferredSize: UiExplorerSize.FullScreen)]
    public class SalesOrderProcess : IProcess
    {
        private IStage? _CurrentStage;

        public Guid Id { get; init; }

        public IAudit Audit { get; set; } = new Audit();

        public string Name => "New sales order";

        public string Description => "Process a new sales order from receipt to delivery";

        public IReadOnlyCollection<IStage> Stages { get; init; } = [];

        public IStage CurrentStage
        {
            get => _CurrentStage!; set => _CurrentStage = value;
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public Task<Assertion> AdvanceToNextStageAsync(CancellationToken cancellationToken = default)
        {
            var ordered = Stages.OrderBy(s => s.SequenceOrder).ToList();
            _CurrentStage ??= ordered.FirstOrDefault();

            if (_CurrentStage?.CurrentState != StageState.Completed)
                return Task.FromResult(Assertion.Fail(new InvalidOperationException("Current stage is not complete.")));

            var next = ordered.FirstOrDefault(s => s.CurrentState != StageState.Completed);
            if (next == null)
                return Task.FromResult(Assertion.Fail(new InvalidOperationException("All stages are complete.")));

            _CurrentStage = next;
            return Task.FromResult(Assertion.Pass);
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public Task<Assertion> MoveToStageAsync(IStage stage, CancellationToken cancellationToken = default)
        {
            if (!Stages.Contains(stage))
                return Task.FromResult(Assertion.Fail(new ArgumentException("Stage does not belong to this process.", nameof(stage))));

            var precedingIncomplete =
                Stages
                .OrderBy(s => s.SequenceOrder)
                .TakeWhile(s => s != stage)
                .Any(s => s.CurrentState != StageState.Completed);

            if (precedingIncomplete)
                return Task.FromResult(Assertion.Fail(new InvalidOperationException("One or more preceding stages are not complete.")));

            _CurrentStage = stage;
            return Task.FromResult(Assertion.Pass);
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public Task<Assertion> FinishProcessAsync(CancellationToken cancellationToken = default)
        {
            if (Stages.Any(s => s.CurrentState != StageState.Completed))
                return Task.FromResult(Assertion.Fail(new InvalidOperationException("Not all stages are complete.")));

            // Consumer logic: create real Aggregates and DomainEvents here
            return Task.FromResult(Assertion.Pass);
        }
    }

    public enum PaymentMethod
    {
        Card,
        BankTransfer,
        OnAccount
    }

    // -- Base classes --

    public abstract class ProcessStage : IStage
    {
        public IAudit Audit { get; init; } = new Audit();
        public Guid Id { get; init; }
        public int SequenceOrder { get; init; }
        public string Name { get; init; } = string.Empty;
        public string Description { get; init; } = string.Empty;
        public IReadOnlyCollection<IStep> Steps { get; init; } = [];

        [UI(preferredControl: UiControlType.Button)]
        public StageState CurrentState { get; set; }

        /// <summary>Rules for stage-level fields. Steps are validated separately.</summary>
        protected virtual IEnumerable<(bool IsValid, string Error)> Rules() => [];

        private string[] Errors() => Rules().Where(r => !r.IsValid).Select(r => r.Error).ToArray();

        private Assertion OwnAssertion(string[] errors) =>
            errors.Length == 0
                ? Assertion.Pass
                : Assertion.Fail(new ApplicationException($"Stage '{Name}': {string.Join("; ", errors)}"));

        public async Task<Assertion> ValidateAsync(CancellationToken cancellationToken = default)
        {
            var errors = Errors();
            var results = new List<Assertion> { OwnAssertion(errors) };

            foreach (var step in Steps.OrderBy(s => s.SequenceOrder))
                results.Add(await step.ValidateAsync(cancellationToken));

            var ready = errors.Length == 0 && Steps.All(s => s.CurrentState is StepState.Validated or StepState.Completed);
            if (CurrentState != StageState.Completed)
                CurrentState = ready ? StageState.Validated : StageState.InProgress;

            return results.ToArray().Consolidate();
        }

        public async Task<Assertion> CompleteAsync(CancellationToken cancellationToken = default)
        {
            var errors = Errors();
            if (errors.Length > 0)
                return OwnAssertion(errors);

            var results = new List<Assertion>();
            foreach (var step in Steps.OrderBy(s => s.SequenceOrder))
            {
                results.Add(await step.CompleteAsync(cancellationToken));
                if (step.CurrentState != StepState.Completed)
                    break; // Honour sequence order: don't complete later steps past a failure
            }

            if (Steps.All(s => s.CurrentState == StepState.Completed))
                CurrentState = StageState.Completed;

            return results.Count == 0 ? Assertion.Pass : results.ToArray().Consolidate();
        }
    }

    public abstract class ProcessStep : IStep
    {
        public IAudit Audit { get; set; } = new Audit();
        public Guid Id { get; init; }
        public int SequenceOrder { get; init; }
        public string Name { get; init; } = string.Empty;
        public string Description { get; init; } = string.Empty;

        [UI(preferredControl: UiControlType.Button)]
        public StepState CurrentState { get; set; }

        protected abstract IEnumerable<(bool IsValid, string Error)> Rules();

        public Task<Assertion> ValidateAsync(CancellationToken cancellationToken = default)
            => Task.FromResult(Evaluate(StepState.Validated));

        public Task<Assertion> CompleteAsync(CancellationToken cancellationToken = default)
            => Task.FromResult(Evaluate(StepState.Completed));

        private Assertion Evaluate(StepState stateOnPass)
        {
            var errors = Rules().Where(r => !r.IsValid).Select(r => r.Error).ToArray();
            if (errors.Length > 0)
            {
                if (CurrentState != StepState.Completed)
                    CurrentState = StepState.InProgress;
                return Assertion.Fail(new ApplicationException($"Step '{Name}': {string.Join("; ", errors)}"));
            }

            if (CurrentState != StepState.Completed)
                CurrentState = stateOnPass;
            return Assertion.Pass;
        }
    }

    // -- Stages --

    public class OrderReceivedStage : ProcessStage
    {
        /// <summary>
        /// The main contact details for the client at this stage.
        /// </summary>
        public string ContactDetails { get; set; } = string.Empty;

        /// <summary>
        /// The type of business the client operates in.
        /// </summary>
        public string BusinessType { get; set; } = string.Empty;

        /// <summary>
        /// Notes and context gathered during initial client discussions.
        /// </summary>
        public string DiscoveryNotes { get; set; } = string.Empty;

        protected override IEnumerable<(bool IsValid, string Error)> Rules() =>
        [
            (!string.IsNullOrWhiteSpace(ContactDetails), "Contact details are required"),
            (!string.IsNullOrWhiteSpace(BusinessType), "Business type is required"),
        ];
    }

    public class PaymentProcessingStage : ProcessStage
    {
    }

    // -- Steps --

    public class RecordOrderStep : ProcessStep
    {
        /// <summary>The client's purchase order reference.</summary>
        [Display(GroupName = "Order")]
        public string PurchaseOrderNumber { get; set; } = string.Empty;

        [Display(GroupName = "Order")]
        public DateTime OrderDate { get; set; } = DateTime.Today;

        [Display(GroupName = "Order")]
        public DateTime? RequestedDeliveryDate { get; set; }

        /// <summary>The device model being ordered (e.g. "MFP-4500").</summary>
        [Display(GroupName = "Order details")]
        public string DeviceModel { get; set; } = string.Empty;

        [Display(GroupName = "Order details")]
        public int Quantity { get; set; } = 1;

        [Display(GroupName = "Order details")]
        public decimal UnitPrice { get; set; }

        [Display(GroupName = "Order details")]
        public decimal Subtotal => Quantity * UnitPrice;

        [UI(preferredControl: UiControlType.TextArea)]
        [Display(GroupName = "Delivery")]
        public string DeliveryAddress { get; set; } = string.Empty;

        /// <summary>
        /// Details of how the devices will be configured for the client.
        /// </summary>
        [UI(preferredControl: UiControlType.TextArea)]
        [Display(GroupName = "Device details")]
        public string ConfigurationDetails { get; set; } = string.Empty;

        /// <summary>
        /// Any additional hardware or software attachments required.
        /// </summary>
        [UI(preferredControl: UiControlType.TextArea)]
        [Display(GroupName = "Device details")]
        public string Attachments { get; set; } = string.Empty;

        /// <summary>
        /// Consumable items (e.g., toner, paper) included in the solution.
        /// </summary>
        [UI(preferredControl: UiControlType.TextArea)]
        [Display(GroupName = "Device details")]
        public string Consumables { get; set; } = string.Empty;

        protected override IEnumerable<(bool IsValid, string Error)> Rules() =>
        [
            (!string.IsNullOrWhiteSpace(PurchaseOrderNumber), "PO number is required"),
            (!string.IsNullOrWhiteSpace(DeviceModel), "Device model is required"),
            (Quantity > 0, "Quantity must be greater than zero"),
            (UnitPrice > 0, "Unit price must be greater than zero"),
            (RequestedDeliveryDate == null || RequestedDeliveryDate >= OrderDate, "Delivery date cannot precede order date"),
            (!string.IsNullOrWhiteSpace(DeliveryAddress), "Delivery address is required"),
        ];
    }

    public class ApplyDiscountsStep : ProcessStep
    {
        public string DiscountCode { get; set; } = string.Empty;

        public decimal DiscountAmount { get; set; }

        /// <summary>Why the discount was given (required if no code is used).</summary>
        [UI(preferredControl: UiControlType.TextArea)]
        public string Reason { get; set; } = string.Empty;

        /// <summary>Manager who approved the discount.</summary>
        public string ApprovedBy { get; set; } = string.Empty;

        protected override IEnumerable<(bool IsValid, string Error)> Rules() =>
        [
            (DiscountAmount >= 0, "Discount cannot be negative"),
            (DiscountAmount == 0 || !string.IsNullOrWhiteSpace(DiscountCode) || !string.IsNullOrWhiteSpace(Reason), "A discount code or reason is required"),
            (DiscountAmount == 0 || !string.IsNullOrWhiteSpace(ApprovedBy), "Discounts require approval"),
        ];
    }

    public class ConfirmAmountStep : ProcessStep
    {
        /// <summary>Order subtotal less discounts.</summary>
        public decimal ExpectedAmount { get; set; }

        /// <summary>The amount the client has agreed to pay.</summary>
        public decimal ActualAmount { get; set; }

        public decimal Variance => ActualAmount - ExpectedAmount;

        [UI(preferredControl: UiControlType.TextArea)]
        public string VarianceReason { get; set; } = string.Empty;

        protected override IEnumerable<(bool IsValid, string Error)> Rules() =>
        [
            (ExpectedAmount > 0, "Expected amount must be greater than zero"),
            (Variance == 0 || !string.IsNullOrWhiteSpace(VarianceReason), "Explain any variance between expected and actual amounts"),
        ];
    }

    public class CapturePaymentStep : ProcessStep
    {
        public PaymentMethod Method { get; set; }

        /// <summary>ISO 4217 code, e.g. GBP.</summary>
        public string Currency { get; set; } = "GBP";

        [Display(GroupName = "Card")]
        public string CardholderName { get; set; } = string.Empty;

        /// <summary>Last 4 digits only. Never store the full card number.</summary>
        [Display(GroupName = "Card")]
        public string CardLast4 { get; set; } = string.Empty;

        /// <summary>Bank transfer or account reference.</summary>
        [Display(GroupName = "Transfer / Account")]
        public string PaymentReference { get; set; } = string.Empty;

        [UI(preferredControl: UiControlType.TextArea)]
        public string BillingAddress { get; set; } = string.Empty;

        protected override IEnumerable<(bool IsValid, string Error)> Rules() =>
        [
            (Currency.Length == 3 && Currency.All(char.IsLetter), "Currency must be a 3-letter ISO code"),
            (Method != PaymentMethod.Card || !string.IsNullOrWhiteSpace(CardholderName), "Cardholder name is required"),
            (Method != PaymentMethod.Card || (CardLast4.Length == 4 && CardLast4.All(char.IsDigit)), "Card last 4 must be 4 digits"),
            (Method == PaymentMethod.Card || !string.IsNullOrWhiteSpace(PaymentReference), "Payment reference is required"),
            (!string.IsNullOrWhiteSpace(BillingAddress), "Billing address is required"),
        ];
    }

    public class AuthorisePaymentStep : ProcessStep
    {
        /// <summary>Which gateway was used (e.g. "Stripe", "Adyen").</summary>
        public string PaymentGatewayId { get; set; } = string.Empty;

        public decimal Amount { get; set; }

        public string GatewayTransactionId { get; set; } = string.Empty;

        public string AuthorisationCode { get; set; } = string.Empty;

        public DateTimeOffset? AuthorisedAt { get; set; }

        protected override IEnumerable<(bool IsValid, string Error)> Rules() =>
        [
            (!string.IsNullOrWhiteSpace(PaymentGatewayId), "Payment gateway is required"),
            (Amount > 0, "Amount must be greater than zero"),
            (!string.IsNullOrWhiteSpace(GatewayTransactionId), "Gateway transaction ID is required"),
            (!string.IsNullOrWhiteSpace(AuthorisationCode), "Authorisation code is required"),
            (AuthorisedAt != null, "Authorisation time is required"),
        ];
    }
}