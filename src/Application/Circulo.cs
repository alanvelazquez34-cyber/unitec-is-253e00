namespace Application
{
    public static class Circulo
    {
        public static double CalcularPerimetro(double radio)
        {
            return  2 * Math.PI * radio; // Fórmula del perímetro (circunferencia)
        }

        public static double CalcularArea(double radio)
        {
            return  Math.PI * radio * radio; // Fórmula del área
        }
    }
}
