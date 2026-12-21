// SPDX-FileCopyrightText: Copyright (c) 2022-2026 Envivo Software
// SPDX-License-Identifier: Apache-2.0
using Envivo.Fresnel.ModelAttributes;
using Envivo.Fresnel.ModelTypes.Persistence;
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

        public IAudit Audit { get; init; } = new Audit();

        public string Name => "New sales order";

        public string Description => "Process a new sales order from receipt to delivery";

        public IReadOnlyCollection<IStage> Stages { get; init; }

        /// <summary>
        /// Falls back to the first stage if none has been set.
        /// Only null when there are no stages (IProcess requires a non-nullable type).
        /// </summary>
        public IStage CurrentStage
        {
            get => _CurrentStage ?? Stages.OrderBy(s => s.SequenceOrder).FirstOrDefault()!;
            set => _CurrentStage = value;
        }

        /// <summary>
        /// Completes the current stage (and its steps, in order), then moves to the next incomplete stage.
        /// </summary>
        [VisualIdentifier(htmlColour: "YellowGreen")]
        public async Task<Assertion> AdvanceToNextStageAsync(CancellationToken cancellationToken = default)
        {
            if (Stages.Count == 0)
                return Assertion.Fail(new InvalidOperationException("There are no stages in this process."));

            var completionCheck = await _CurrentStage.CompleteAsync(cancellationToken);
            if (completionCheck.HasFailed)
            {
                return completionCheck;
            }

            var next = Stages
                .OrderBy(s => s.SequenceOrder)
                .SkipWhile(s => s != _CurrentStage)
                .Skip(1)
                .FirstOrDefault();

            var result = await MoveToStageAsync(next, cancellationToken);
            return result;
        }

        /// <summary>
        /// Tries to complete any incomplete preceding stages, then moves to the given stage.
        /// If a preceding stage can't be completed, moves there instead so its errors can be fixed.
        /// </summary>
        public async Task<Assertion> MoveToStageAsync(IStage stage, CancellationToken cancellationToken = default)
        {
            if (stage == null)
                return Assertion.Fail(new ArgumentException("Stage was not found."));

            if (!Stages.Contains(stage))
                return Assertion.Fail(new ArgumentException("Stage does not belong to this process.", nameof(stage)));

            var preceding = Stages
                .OrderBy(s => s.SequenceOrder)
                .TakeWhile(s => s != stage);

            var completion = await CompleteInOrderAsync(preceding, cancellationToken);
            if (completion.HasFailed)
                return completion;

            _CurrentStage = stage;
            return Assertion.Pass;
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public async Task<Assertion> FinishProcessAsync(CancellationToken cancellationToken = default)
        {
            var completion = await CompleteInOrderAsync(Stages.OrderBy(s => s.SequenceOrder), cancellationToken);
            if (completion.HasFailed)
                return completion;

            // Re-check everything: data may have been edited since each stage was completed
            var result = new[]
            {
                await ((IProcess)this).ValidateAllAsync(cancellationToken),
                Rules().ToAssertion($"Process '{Name}'"),
            }
            .Consolidate();

            if (result.HasFailed)
                return result;

            // Consumer logic: create real Aggregates and DomainEvents here
            return Assertion.Pass;
        }

        /// <summary>
        /// Completes any incomplete stages in the given order, stopping at the first failure.
        /// On failure, the failing stage becomes the current stage.
        /// </summary>
        private async Task<Assertion> CompleteInOrderAsync(IEnumerable<IStage> stages, CancellationToken cancellationToken)
        {
            foreach (var stage in stages.Where(s => s.CurrentState != StageState.Completed).ToList())
            {
                var completion = await stage.CompleteAsync(cancellationToken);
                if (completion.HasFailed)
                {
                    _CurrentStage = stage;
                    return completion;
                }
            }

            return Assertion.Pass;
        }

        /// <summary>
        /// Rules that span several Stages.
        /// </summary>
        private IEnumerable<(bool IsValid, string Error)> Rules()
        {
            var steps = Stages.SelectMany(s => s.Steps).ToList();
            var order = steps.OfType<RecordOrderStep>().Single();
            var discounts = steps.OfType<ApplyDiscountsStep>().Single();
            var confirm = steps.OfType<ConfirmAmountStep>().Single();

            yield return (confirm.ExpectedAmount == order.Subtotal - discounts.DiscountAmount, "Expected amount must equal the order subtotal less discounts");
        }
    }

    public enum PaymentMethod
    {
        Card,
        BankTransfer,
        OnAccount
    }

    // -- Stages --

    public class OrderReceivedStage : IStage
    {
        public Guid Id { get; init; }
        public IAudit Audit { get; init; } = new Audit();
        public int SequenceOrder { get; init; }
        public string Name { get; init; } = string.Empty;
        public string Description { get; init; } = string.Empty;
        public IReadOnlyCollection<IStep> Steps { get; init; } //= [];

        /// <summary>
        /// The main contact details for the client at this stage.
        /// </summary>
        [Required]
        public string ContactDetails { get; set; } = string.Empty;

        /// <summary>
        /// The type of business the client operates in.
        /// </summary>
        [Required]
        public string BusinessType { get; set; } = string.Empty;

        /// <summary>
        /// Notes and context gathered during initial client discussions.
        /// </summary>
        [VisualIdentifier(htmlColour: "pink")]
        public string DiscoveryNotes { get; set; } = string.Empty;

        [UI(preferredControl: UiControlType.Button)]
        public StageState CurrentState { get; set; }

        private IEnumerable<(bool IsValid, string Error)> Rules() =>
        [
            (!string.IsNullOrWhiteSpace(ContactDetails), "Contact details are required"),
            (!string.IsNullOrWhiteSpace(BusinessType), "Business type is required"),
        ];

        public Task<Assertion> ValidateAsync(CancellationToken cancellationToken = default)
            => this.EvaluateAsync(Rules(), StageState.Validated, s => CurrentState = s, cancellationToken);

        public Task<Assertion> CompleteAsync(CancellationToken cancellationToken = default)
            => this.EvaluateAsync(Rules(), StageState.Completed, s => CurrentState = s, cancellationToken);
    }

    public class PaymentProcessingStage : IStage
    {
        public Guid Id { get; init; }
        public IAudit Audit { get; init; } = new Audit();
        public int SequenceOrder { get; init; }
        public string Name { get; init; } = string.Empty;
        public string Description { get; init; } = string.Empty;
        public IReadOnlyCollection<IStep> Steps { get; init; } //= [];

        [UI(preferredControl: UiControlType.Button)]
        public StageState CurrentState { get; protected set; }

        /// <summary>
        /// Rules that span several Steps in this Stage.
        /// </summary>
        private IEnumerable<(bool IsValid, string Error)> Rules()
        {
            var confirm = Steps.OfType<ConfirmAmountStep>().Single();
            var authorise = Steps.OfType<AuthorisePaymentStep>().Single();

            yield return (authorise.Amount == confirm.ActualAmount, "Authorised amount must match the confirmed amount");
        }

        public Task<Assertion> ValidateAsync(CancellationToken cancellationToken = default)
            => this.EvaluateAsync(Rules(), StageState.Validated, s => CurrentState = s, cancellationToken);

        public Task<Assertion> CompleteAsync(CancellationToken cancellationToken = default)
            => this.EvaluateAsync(Rules(), StageState.Completed, s => CurrentState = s, cancellationToken);
    }

    // -- Steps --

    public class RecordOrderStep : IStep
    {
        public Guid Id { get; init; }
        public IAudit Audit { get; init; } = new Audit();
        public int SequenceOrder { get; init; }
        public string Name { get; init; } = string.Empty;
        public string Description { get; init; } = string.Empty;

        /// <summary>The client's purchase order reference.</summary>
        [Display(GroupName = "Order")]
        [Required]
        public string PurchaseOrderNumber { get; set; } = string.Empty;

        [Display(GroupName = "Order")]
        public DateTime OrderDate { get; set; } = DateTime.Today;

        [Display(GroupName = "Order")]
        public DateTime? RequestedDeliveryDate { get; set; }

        /// <summary>The device model being ordered (e.g. "MFP-4500").</summary>
        [Display(GroupName = "Order details")]
        [Required]
        public string DeviceModel { get; set; } = string.Empty;

        [Display(GroupName = "Order details")]
        [Range(1, 10000)]
        public int Quantity { get; set; } = 1;

        [Display(GroupName = "Order details")]
        public decimal UnitPrice { get; set; }

        [Display(GroupName = "Order details")]
        public decimal Subtotal => Quantity * UnitPrice;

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

        [Display(GroupName = "Delivery")]
        [UI(preferredControl: UiControlType.TextArea)]
        [Required]
        public string DeliveryAddress { get; set; } = string.Empty;

        [UI(preferredControl: UiControlType.Button)]
        public StepState CurrentState { get; private set; }

        private IEnumerable<(bool IsValid, string Error)> Rules() =>
        [
            (!string.IsNullOrWhiteSpace(PurchaseOrderNumber), "PO number is required"),
            (!string.IsNullOrWhiteSpace(DeviceModel), "Device model is required"),
            (Quantity > 0, "Quantity must be greater than zero"),
            (UnitPrice > 0, "Unit price must be greater than zero"),
            (RequestedDeliveryDate == null || RequestedDeliveryDate >= OrderDate, "Delivery date cannot precede order date"),
            (!string.IsNullOrWhiteSpace(DeliveryAddress), "Delivery address is required"),
        ];

        public Task<Assertion> ValidateAsync(CancellationToken cancellationToken = default)
            => Task.FromResult(this.Evaluate(Rules(), StepState.Validated, s => CurrentState = s));

        public Task<Assertion> CompleteAsync(CancellationToken cancellationToken = default)
            => Task.FromResult(this.Evaluate(Rules(), StepState.Completed, s => CurrentState = s));
    }

    public class ApplyDiscountsStep : IStep
    {
        public Guid Id { get; init; }
        public IAudit Audit { get; init; } = new Audit();
        public int SequenceOrder { get; init; }
        public string Name { get; init; } = string.Empty;
        public string Description { get; init; } = string.Empty;

        public string DiscountCode { get; set; } = string.Empty;

        public decimal DiscountAmount { get; set; }

        /// <summary>Why the discount was given (required if no code is used).</summary>
        [UI(preferredControl: UiControlType.TextArea)]
        public string Reason { get; set; } = string.Empty;

        /// <summary>Manager who approved the discount.</summary>
        public string ApprovedBy { get; set; } = string.Empty;

        [UI(preferredControl: UiControlType.Button)]
        public StepState CurrentState { get; private set; }

        private IEnumerable<(bool IsValid, string Error)> Rules() =>
        [
            (DiscountAmount >= 0, "Discount cannot be negative"),
            (DiscountAmount == 0 || !string.IsNullOrWhiteSpace(DiscountCode) || !string.IsNullOrWhiteSpace(Reason), "A discount code or reason is required"),
            (DiscountAmount == 0 || !string.IsNullOrWhiteSpace(ApprovedBy), "Discounts require approval"),
        ];

        public Task<Assertion> ValidateAsync(CancellationToken cancellationToken = default)
            => Task.FromResult(this.Evaluate(Rules(), StepState.Validated, s => CurrentState = s));

        public Task<Assertion> CompleteAsync(CancellationToken cancellationToken = default)
            => Task.FromResult(this.Evaluate(Rules(), StepState.Completed, s => CurrentState = s));
    }

    public class ConfirmAmountStep : IStep
    {
        public Guid Id { get; init; }
        public IAudit Audit { get; init; } = new Audit();
        public int SequenceOrder { get; init; }
        public string Name { get; init; } = string.Empty;
        public string Description { get; init; } = string.Empty;

        /// <summary>Order subtotal less discounts. Checked against the order when the process finishes.</summary>
        public decimal ExpectedAmount { get; set; }

        /// <summary>The amount the client has agreed to pay.</summary>
        public decimal ActualAmount { get; set; }

        public decimal Variance => ActualAmount - ExpectedAmount;

        [UI(preferredControl: UiControlType.TextArea)]
        public string VarianceReason { get; set; } = string.Empty;

        [UI(preferredControl: UiControlType.Button)]
        public StepState CurrentState { get; private set; }

        private IEnumerable<(bool IsValid, string Error)> Rules() =>
        [
            (ExpectedAmount > 0, "Expected amount must be greater than zero"),
            (Variance == 0 || !string.IsNullOrWhiteSpace(VarianceReason), "Explain any variance between expected and actual amounts"),
        ];

        public Task<Assertion> ValidateAsync(CancellationToken cancellationToken = default)
            => Task.FromResult(this.Evaluate(Rules(), StepState.Validated, s => CurrentState = s));

        public Task<Assertion> CompleteAsync(CancellationToken cancellationToken = default)
            => Task.FromResult(this.Evaluate(Rules(), StepState.Completed, s => CurrentState = s));
    }

    public class RecordPaymentDetailsStep : IStep
    {
        public Guid Id { get; init; }
        public IAudit Audit { get; init; } = new Audit();
        public int SequenceOrder { get; init; }
        public string Name { get; init; } = string.Empty;
        public string Description { get; init; } = string.Empty;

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

        [UI(preferredControl: UiControlType.Button)]
        public StepState CurrentState { get; private set; }

        private IEnumerable<(bool IsValid, string Error)> Rules() =>
        [
            (Currency.Length == 3 && Currency.All(char.IsLetter), "Currency must be a 3-letter ISO code"),
            (Method != PaymentMethod.Card || !string.IsNullOrWhiteSpace(CardholderName), "Cardholder name is required"),
            (Method != PaymentMethod.Card || (CardLast4.Length == 4 && CardLast4.All(char.IsDigit)), "Card last 4 must be 4 digits"),
            (Method == PaymentMethod.Card || !string.IsNullOrWhiteSpace(PaymentReference), "Payment reference is required"),
            (!string.IsNullOrWhiteSpace(BillingAddress), "Billing address is required"),
        ];

        public Task<Assertion> ValidateAsync(CancellationToken cancellationToken = default)
            => Task.FromResult(this.Evaluate(Rules(), StepState.Validated, s => CurrentState = s));

        public Task<Assertion> CompleteAsync(CancellationToken cancellationToken = default)
            => Task.FromResult(this.Evaluate(Rules(), StepState.Completed, s => CurrentState = s));
    }

    public class AuthorisePaymentStep : IStep
    {
        public Guid Id { get; init; }
        public IAudit Audit { get; init; } = new Audit();
        public int SequenceOrder { get; init; }
        public string Name { get; init; } = string.Empty;
        public string Description { get; init; } = string.Empty;

        /// <summary>Which gateway was used (e.g. "Stripe", "Adyen").</summary>
        public string PaymentGatewayId { get; set; } = string.Empty;

        public decimal Amount { get; set; }

        public string GatewayTransactionId { get; set; } = string.Empty;

        public string AuthorisationCode { get; set; } = string.Empty;

        public DateTimeOffset? AuthorisedAt { get; set; }

        [UI(preferredControl: UiControlType.Button)]
        public StepState CurrentState { get; private set; }

        private IEnumerable<(bool IsValid, string Error)> Rules() =>
        [
            (!string.IsNullOrWhiteSpace(PaymentGatewayId), "Payment gateway is required"),
            (Amount > 0, "Amount must be greater than zero"),
            (!string.IsNullOrWhiteSpace(GatewayTransactionId), "Gateway transaction ID is required"),
            (!string.IsNullOrWhiteSpace(AuthorisationCode), "Authorisation code is required"),
            (AuthorisedAt != null, "Authorisation time is required"),
        ];

        public Task<Assertion> ValidateAsync(CancellationToken cancellationToken = default)
            => Task.FromResult(this.Evaluate(Rules(), StepState.Validated, s => CurrentState = s));

        public Task<Assertion> CompleteAsync(CancellationToken cancellationToken = default)
            => Task.FromResult(this.Evaluate(Rules(), StepState.Completed, s => CurrentState = s));
    }
}