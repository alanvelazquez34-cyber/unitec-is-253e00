namespace Application
{
    public static class PrismaCircular
    {
        /// <summary>
        /// Calcula el volumen usando el radio de la base circular y la altura del prisma.
        /// Fórmula: V = π * r^2 * h
        /// </summary>
        public static double CalcularVolumenPorRadio(double radio, double altura)
        {
            double areaBase = Math.PI * radio * radio;
            return areaBase * altura;
        }

        /// <summary>
        /// Calcula el volumen usando el área de la base y la altura del prisma.
        /// Fórmula: V = A_base * h
        /// </summary>
        public static double CalcularVolumenPorArea(double areaBase, double altura)
        {
            return areaBase * altura;
        }

        /// <summary>
        /// (Opcional) Calcula el área de la base circular a partir del radio.
        /// </summary>
        public static double CalcularAreaBase(double radio)
        {
            return Math.PI * radio * radio;
        }

        /// <summary>
        /// (Opcional) Si te dan el diámetro en lugar del radio.
        /// </summary>
        public static double CalcularVolumenPorDiametro(double diametro, double altura)
        {
            double radio = diametro / 2.0;
            return CalcularVolumenPorRadio(radio, altura);
        }
    }
}
