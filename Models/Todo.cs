using System.ComponentModel.DataAnnotations;
using TodoWithSRPAndDIP.Enums;

namespace TodoWithSRPAndDIP.Models
{
    public class Todo
    {
        public string Libelle { get; set; }
        public string Description { get; set; }
        public DateTime DateLimite { get; set; }
        public State Status { get; set; }
    }
}
