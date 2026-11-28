using System.ComponentModel.DataAnnotations;

namespace CalculadoraWeb.Models
{
    public class RegistroOperacion
    {
        public string Hora { get; set; } = string.Empty;
        public double Numero1 { get; set; }
        public string Operacion { get; set; } = string.Empty;
        public string Simbolo { get; set; } = string.Empty;
        public double Numero2 { get; set; }
        public double Resultado { get; set; }
        public string FormatoVisual => $"{Hora} -> {Numero1} {Simbolo} {Numero2} = {Resultado}";
    }

    public class CalculadoraViewModel
    {
        [Display(Name = "Número 1")]
        [Required(ErrorMessage = "Por favor, ingrese el Número 1.")]
        public double? Numero1 { get; set; }

        [Display(Name = "Número 2")]
        [Required(ErrorMessage = "Por favor, ingrese el Número 2.")]
        public double? Numero2 { get; set; }

        [Display(Name = "Operación")]
        [Required(ErrorMessage = "Por favor, seleccione una operación.")]
        public string Operacion { get; set; } = "Suma";

        public double? Resultado { get; set; }

        public string? MensajeError { get; set; }

        public List<RegistroOperacion> Historial { get; set; } = new();
    }
}
