using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NETCORE.EFModels
{
    [Table("Group")]
    public class Group
    {
        public Group()
        {
            Students = new HashSet<Student>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int GroupId { get; set; }
        [Display(Name="GRPName")]
        [Required]
        public String Name { get; set; }
        public virtual ICollection<Student>Students{ get; set; }
    }
    
    
}
