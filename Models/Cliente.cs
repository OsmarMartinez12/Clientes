using System.ComponentModel.DataAnnotations;

namespace EjemploClientes.Models
{
    public class Cliente
    {
        [Required(ErrorMessage = "El Nit es requerido")]
        [StringLength(13, ErrorMessage = "El nit debe de tener 13 caracteres")]


        public string Nit { get; set; } = string.Empty;
        [Required(ErrorMessage = "El Nombre es requerido")]
        [Display(Name = "Nombre del cliente")]


        public string Nombre { get; set; } = string.Empty;
        [Required(ErrorMessage = "El Apellido es requerido")]
        [Display(Name = "Apellido del cliente")]


        public string Apellido { get; set; } = string.Empty;
        public int Edad {  get; set; }
    }
}
