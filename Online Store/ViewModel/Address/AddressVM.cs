using System.ComponentModel.DataAnnotations;

namespace Online_Store.ViewModel.Address
{
    public class AddressVM
    {

        public int Id { get; set; }

        [Required(ErrorMessage = "لطفا استان را انتخاب کنید")]
        public string Province { get; set; } = string.Empty;

        public string? City { get; set; }

        [Required(ErrorMessage = "لطفا آدرس را وارد کنید")]
        public string FullAddress { get; set; } = string.Empty;

        [Required(ErrorMessage = "لطفا شماره تلفن خود را وارد کنید")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "لطفا پلاک خود را وارد کنید")]
        public string LicensePlate { get; set; } = string.Empty;

        [Required(ErrorMessage = "لطفا واحد خود را وارد کنید")]
        public string Unit { get; set; } = string.Empty;

        [Required(ErrorMessage = "لطفا کد پستی خود را وارد کنید")]
        public string PostalCode { get; set; } = string.Empty;

        public List<string> Provinces { get; set; } = new();

    }
}
