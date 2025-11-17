namespace Campus_System.ViewModels.AccountUser
{
    public class AccountUserViewModel
    {
        public int? UserId { get; set; }
        public string? StudentCode { get; set; }
        public string? TecherCode { get; set; }
        public string? Email { get; set; }
        public bool? IsConfirmmed { get; set; }
        public bool? IsActive { get; set; }
    }
}
