using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ReleaseNote_API.Models
{
    public class ApplicationDetails
    {


        [Key]
        public int Id { get; set; }

        public string ApplicationName { get; set; } = null!;

        public string ApplicationType { get; set; } = null!;

        public string Technology { get; set; } = null!;

        public string CurrentVersion { get; set; } = null!;

        public string? Description { get; set; }



        [Column(TypeName = "datetime")]
        public DateTime CreatedDate { get; set; }
    }
}
