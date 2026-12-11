using System.ComponentModel.DataAnnotations;

namespace Gym_Project.ViewModel.Member
{
    public class UpdateMemberViewModel
    {

        [Required(ErrorMessage = "Name is required")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Name Must be between 2 and 50 charchters")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Name can only contain letters and spaces")]
        public string Name { get; set; } = default!;


        [Required(ErrorMessage = "Email is required")]
        [StringLength(100, ErrorMessage = "Email can't be longer than 100 charchters")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; } = default!;


        [Required(ErrorMessage = "Phone Number is required")]
        [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Phone number must be a valid Egyptoion number")]
        public string Phone { get; set; } = default!;


        [Required(ErrorMessage = "Building number is required")]
        [Range(1, 9000, ErrorMessage = " Building number must be between 1 and 9000")]
        [Display(Name = "Building No.")]
        public int BuildingNumber { get; set; }


        [Required(ErrorMessage = "City is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "City must be between 2 and 100 charachters")]
        public string City { get; set; } = default!;



        [Required(ErrorMessage = "Street is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Street must be between 2 and 100 charachters")]
        public string Street { get; set; } = default!;

    }
}
