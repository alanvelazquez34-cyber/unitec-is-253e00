using Xunit;

namespace Application.UnitTest
{
    public class UnitTestPrismaCircular
    {
        // Volumen esperado: V = π * r^2 * h
        [Theory]
        [InlineData(1, 10, 31.41592653589793)]   // π * 1^2 * 10
        [InlineData(2, 3, 37.69911184307752)]    // π * 2^2 * 3
        [InlineData(3, 2, 56.548667764616276)]   // π * 3^2 * 2
        [InlineData(4, 1.5, 75.39822368615503)]  // π * 4^2 * 1.5
        [InlineData(5, 0.5, 39.269908169872416)] // π * 5^2 * 0.5
        public void TestVolumenPorArea(double radio, double altura, double volumenEsperado)
        {
            // Arrange
            double areaBase = Application.Circulo.CalcularArea(radio);

            // Act
            double resultado = Application.PrismaCircular.CalcularVolumenPorArea(areaBase, altura);

            // Assert
            Assert.Equal(volumenEsperado, resultado, precision: 12);
        }

        // Si agregaste el método directo por radio:
        [Theory]
        [InlineData(1, 10, 31.41592653589793)]
        [InlineData(2, 3, 37.69911184307752)]
        [InlineData(3, 2, 56.548667764616276)]
        [InlineData(4, 1.5, 75.39822368615503)]
        [InlineData(5, 0.5, 39.269908169872416)]
        public void TestVolumenPorRadio(double radio, double altura, double volumenEsperado)
        {
                       // Act
            double resultado = Application.PrismaCircular.CalcularVolumenPorRadio(radio, altura);

            // Assert
            Assert.Equal(volumenEsperado, resultado, precision: 12);
        }
    }
}
