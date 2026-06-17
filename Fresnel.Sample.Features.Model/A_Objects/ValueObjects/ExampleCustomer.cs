using Envivo.Fresnel.ModelAttributes;
using Envivo.Fresnel.ModelTypes.Structural;
using Envivo.Fresnel.ModelTypes.Persistence;
using Envivo.Fresnel.ModelTypes.Structural.Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Envivo.Fresnel.Sample.Features.Model.A_Objects.ValueObjects
{
    /// <summary>
    /// This object has a collection of Value Objects.
    /// The Value Objects are only editable until this object is saved.
    /// </summary>
    public class ExampleCustomer : IAggregateRoot, IPersistable
    {
        [Key]
        public Guid Id { get; init; }

        [ConcurrencyCheck]
        public long Version { get; set; }

        public string? Name { get; set; }

        [Relationship(RelationshipType.Owns)]
        [UI(renderOption: UiRenderOption.InlineExpanded)]
        [Collection(addMethodName: nameof(AddPayment))]
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();

        public void AddPayment(Payment payment)
        {
            payment.Customer = AggregateReference<ExampleCustomer>.From(this);
            Payments.Add(payment);
        }

        public override string ToString()
        {
            return Name ?? base.ToString();
        }
    }
}
