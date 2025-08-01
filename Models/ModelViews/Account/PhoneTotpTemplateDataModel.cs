
namespace Code.Clean.net.RazorPages.Models.ModelViews.Account
{
    public class PhoneTotpTemplateDataModel
    {
        public string TotpCode { get; set; }
        public string PhoneNumber { get; set; }
        public DateTime ExpirationTime { get; set; }
    }
}
