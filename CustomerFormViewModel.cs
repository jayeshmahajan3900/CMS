using System.ComponentModel.DataAnnotations;

namespace MDIndiaTask.ViewModels
{
    public class CustomerFormViewModel
    {
        public int? CustomerId { get; set; }

        [Required]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        public string LastName { get; set; } = string.Empty;

        public DateOnly? DateOfBirth { get; set; }

        public string? Gender { get; set; }

        public List<CustomerAddressFormViewModel> Addresses { get; set; }
            = new List<CustomerAddressFormViewModel>();
    }

    public class CustomerAddressFormViewModel
    {
        public int? AddressId { get; set; }

        [Required]
        public string Address { get; set; } = string.Empty;

        [Required]
        public string Pincode { get; set; } = string.Empty;

        public string? City { get; set; }

        public string? State { get; set; }

        public string? Country { get; set; }
    }
}