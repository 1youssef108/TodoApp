using System.ComponentModel.DataAnnotations;
using TodoWithSRPAndDIP.Enums;

namespace TodoWithSRPAndDIP.ViewModels
{
    public class TodoAddVM   
    {
        [Required(ErrorMessage = "Le Libelle est obligatoire")] 
        public string Libelle { get; set; }
        [Required]
        public string Description { get; set; }
        [DataType(DataType.Date)]
        public DateTime DateLimite { get; set; }
        [Required]
        public State Status { get; set; }
    }
}
