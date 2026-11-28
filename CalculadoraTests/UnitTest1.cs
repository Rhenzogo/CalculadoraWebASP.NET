using Xunit;
using CalculadoraWeb.Models;

namespace CalculadoraTests
{
    public class CalculadoraUnitTest
    {
        [Fact]
        public void Sumar_DeberiaSumarDosNumerosCorrectamente()
        {
            var calc = new Calculadora(10, 5);
            var resultado = calc.Sumar();
            Assert.Equal(15, resultado);
        }

        [Fact]
        public void Restar_DeberiaRestarDosNumerosCorrectamente()
        {
            var calc = new Calculadora(10, 5);
            var resultado = calc.Restar();
            Assert.Equal(5, resultado);
        }

        [Fact]
        public void Multiplicar_DeberiaMultiplicarDosNumerosCorrectamente()
        {
            var calc = new Calculadora(4, 3);
            var resultado = calc.Multiplicar();
            Assert.Equal(12, resultado);
        }

        [Fact]
        public void Dividir_DeberiaDividirDosNumerosCorrectamente()
        {
            var calc = new Calculadora(20, 4);
            var resultado = calc.Dividir();
            Assert.Equal(5, resultado);
        }

        [Fact]
        public void Dividir_EntreCero_DeberiaLanzarDivideByZeroException()
        {
            var calc = new Calculadora(10, 0);
            var ex = Assert.Throws<DivideByZeroException>(() => calc.Dividir());
            Assert.Equal("No se puede dividir entre cero.", ex.Message);
        }
    }
}
