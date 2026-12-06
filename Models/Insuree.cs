using System;
using System.ComponentModel.DataAnnotations;

namespace CarInsurance.Models
{
    public class Insuree
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "First Name")]
        public string FirstName { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "Last Name")]
        public string LastName { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(254)]
        [Display(Name = "Email Address")]
        public string EmailAddress { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Date of Birth")]
        public DateTime? DateOfBirth { get; set; }

        [Required]
        [Range(1886, 2100)]
        [Display(Name = "Car Year")]
        public int CarYear { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "Car Make")]
        public string CarMake { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "Car Model")]
        public string CarModel { get; set; }

        [Display(Name = "DUI")]
        public bool DUI { get; set; }

        [Range(0, 100)]
        [Display(Name = "Speeding Tickets")]
        public int SpeedingTickets { get; set; }

        [Display(Name = "Full Coverage")]
        public bool CoverageType { get; set; }

        [ScaffoldColumn(false)]
        [Display(Name = "Quote")]
        public decimal Quote { get; set; }
    }
}
