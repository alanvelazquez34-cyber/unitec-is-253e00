using Xunit;

namespace Application.IntegrationTest
{
    public class IntegrationTestApplication
    {
        // Datos: radio, altura, volumen esperado (π * r^2 * h)
        [Theory]
        [InlineData(4, 4, 201.06192982974676)]   // π * 16 * 4
        [InlineData(5, 6, 471.23889803846896)]   // π * 25 * 6
        [InlineData(3, 10, 282.7433388230814)]   // π * 9  * 10
        public void TestVolumen(double radio, double altura, double volumenEsperado)
        {
            // Arrange – Set up
            double area = Application.Circulo.CalcularArea(radio);

            // Act – Perform
            double resultado = Application.PrismaCircular.CalcularVolumenPorArea(area, altura);

            // Assert – Verify
            // Para evitar problemas de punto flotante, usamos precisión (            // Para evitar problemas de punto flotante, usamos precisión (12 decimales)
            Assert.Equal(volumenEsperado, resultado, precision: 12);
        }
    }
}
