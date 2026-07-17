using AppointmentPlatform.API.Enum;
namespace AppointmentPlatform.API.Entities
{
    public class Payment : BaseEntity
    {
        public long AppointmentId { get; set; }

        public decimal Amount { get; set; }

        public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.Cash;

        public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Pending;

        public string? TransactionId { get; set; }

        public DateTime? PaidOn { get; set; }

        // Navigation
        public virtual Appointment Appointment { get; set; } = null!;
    }
}