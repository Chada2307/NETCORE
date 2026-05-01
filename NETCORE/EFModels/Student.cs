using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NETCORE.EFModels
{
    [Table("Student")]
    public class Student
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int StudentId { get; set; }

        [Required(ErrorMessage = "Pole nazwisko jest wymaganae.")]
        [Display(Name = "Nazwisko")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Pole imie jest wymaganae.")]
        [Display(Name = "Imie")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Pole wiek jest wymaganae.")]
        [Display(Name = "Wiek")]
        public int Age { get; set; }

        [ForeignKey("GroupId")]
        [Display(Name = "Grupa")]
        public virtual Group Group { get; set; }
        [Display(Name = "Grupa")]
        public int GroupId { get; set; }
    }
}
