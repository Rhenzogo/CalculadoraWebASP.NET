namespace CalculadoraWeb.Models
{
    /// <summary>
    /// Modelo Calculadora según el diagrama de clases UML:
    /// +double Numero1
    /// +double Numero2
    /// +double Sumar()
    /// +double Restar()
    /// +double Multiplicar()
    /// +double Dividir()
    /// </summary>
    public class Calculadora
    {
        public double Numero1 { get; set; }
        public double Numero2 { get; set; }

        public Calculadora()
        {
        }

        public Calculadora(double numero1, double numero2)
        {
            Numero1 = numero1;
            Numero2 = numero2;
        }

        public double Sumar()
        {
            return Numero1 + Numero2;
        }

        public double Restar()
        {
            return Numero1 - Numero2;
        }

        public double Multiplicar()
        {
            return Numero1 * Numero2;
        }

        public double Dividir()
        {
            if (Numero2 == 0)
            {
                throw new DivideByZeroException("No se puede dividir entre cero.");
            }
            return Numero1 / Numero2;
        }
    }
}
