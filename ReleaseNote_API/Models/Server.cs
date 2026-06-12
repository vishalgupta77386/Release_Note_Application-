using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace ReleaseNote_API.Models
{
    public class Server
    {
        public int Id { get; set; }
        public string ServerName { get; set; } = null!;

        public string ApplicationIP { get; set; } = null!;

        public string DatabaseIP { get; set; } = null!;

        public string DeploymentBasePath { get; set; } = null!;

        public int ClientID { get; set; }

        public DateTime CreatedDate { get; set; }

        //[ForeignKey("ClientID")]
        //[JsonIgnore]
        //public virtual ClientDetail? Client { get; set; }
    }
}
