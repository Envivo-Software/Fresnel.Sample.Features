// SPDX-FileCopyrightText: Copyright (c) 2022-2026 Envivo Software
// SPDX-License-Identifier: Apache-2.0
using Envivo.Fresnel.ModelTypes.Services;
using Envivo.Fresnel.ModelTypes.Temporal.Classes;
using Envivo.Fresnel.ModelTypes.Temporal.ProcessFlow;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Envivo.Fresnel.Sample.Features.Model.L_BusinessProcess
{

    /// <summary>
    /// Creates sample SalesOrderProcess instances for demonstration and testing.
    /// </summary>
    public class SalesOrderProcessFactory : IFactory<SalesOrderProcess>
    {
        /// <summary>
        /// Creates a SalesOrderProcess with sample stages, steps, and tasks
        /// representing a typical sales order workflow.
        /// </summary>
        public SalesOrderProcess Create()
        {
            var stages = new List<IStage>
            {
                CreateOrderReceivedStage(),
                CreatePaymentProcessingStage(),
            };

            var process = new SalesOrderProcess
            {
                Id = Guid.NewGuid(),
                Audit = new Audit
                {
                    CreatedBy = "System",
                    CreatedAt = DateTimeOffset.UtcNow
                },
                Stages = stages,
                CurrentStage = stages.First()
            };

            return process;
        }

        private static IStage CreateOrderReceivedStage()
        {
            return new OrderReceivedStage
            {
                Id = Guid.NewGuid(),
                SequenceOrder = 1,
                Name = "Order Received",
                Description = "Captures information about Order Received",
                CurrentState = StageState.Pending,
                Steps =
                [
                    new RecordOrderStep
                    {
                        Id = Guid.NewGuid(),
                        SequenceOrder = 1,
                        Name = "Record Order",
                        Description = "Use this section to capture details about the Order",
                    }
                ]
            };
        }

        private static IStage CreatePaymentProcessingStage()
        {
            return new PaymentProcessingStage
            {
                Id = Guid.NewGuid(),
                SequenceOrder = 2,
                Name = "Payment Processing",
                Description = "Captures information about Payment Processing",
                CurrentState = StageState.Pending,
                Steps =
                [
                    new ApplyDiscountsStep
                    {
                        Id = Guid.NewGuid(),
                        SequenceOrder = 1,
                        Name = "Apply Discounts",
                        Description = "Record any approved discounts",
                    },
                    new ConfirmAmountStep
                    {
                        Id = Guid.NewGuid(),
                        SequenceOrder = 2,
                        Name = "Verify total matches",
                        Description = "Use this section to verify the amounts",
                    },
                    new CapturePaymentStep
                    {
                        Id = Guid.NewGuid(),
                        SequenceOrder = 3,
                        Name = "Capture Payment",
                        Description = "Use this section to capture details about the Payment",
                    },
                    new AuthorisePaymentStep
                    {
                        Id = Guid.NewGuid(),
                        SequenceOrder = 4,
                        Name = "Authorise Payment",
                        Description = "Use this section to contact the Payment Gateway",
                    },
                ]
            };
        }
    }
}