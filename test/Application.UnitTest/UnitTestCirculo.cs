
using Xunit;

namespace Application.UnitTest
{
    public class UnitTestCirculo
    {
        [Theory]
        [InlineData(1, 6.283185307179586)]   // 2π * 1
        [InlineData(2, 12.566370614359172)]  // 2π * 2
        [InlineData(3, 18.84955592153876)]   // 2π * 3
        [InlineData(4, 25.132741228718345)]  // 2π * 4
        [InlineData(5, 31.41592653589793)]   // 2π * 5
        public void TestPerimetro(double radio, double perimetroEsperado)
        {
            // Act
            double resultado = Application.Circulo.CalcularPerimetro(radio);

            // Assert (tolerancia por punto flotante)
            Assert.Equal(perimetroEsperado, resultado, precision: 12);
        }

        [Theory]
        [InlineData(1, 3.141592653589793)]    // π * 1^2
        [InlineData(2, 12.566370614359172)]   // π * 2^2
        [InlineData(3, 28.274333882308138)]   // π * 3^2
        [InlineData(4, 50.26548245743669)]    // π * 4^2
        [InlineData(5, 78.53981633974483)]    // π * 5^2
        public void TestArea(double radio, double areaEsperada)
        {
            // Act
            double resultado = Application.Circulo.CalcularArea(radio);

            // Assert (tolerancia por punto flotante)
            Assert.Equal(areaEsperada, resultado, precision: 12);
               }
    }
}
