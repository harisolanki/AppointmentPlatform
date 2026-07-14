namespace AppointmentPlatform.API.Entities
{
    public class RefreshToken : BaseEntity
    {
        public string Token { get; set; } = string.Empty;

        public DateTime ExpiryDate { get; set; }

        public bool IsRevoked { get; set; } = false;

        public DateTime? RevokedOn { get; set; }

        public string? ReplacedByToken { get; set; }

        public long UserId { get; set; }

        public virtual ApplicationUser User { get; set; } = null!;
    }
}