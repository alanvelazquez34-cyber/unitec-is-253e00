double perimetro;
double area;
double volumen;

Console.WriteLine("Calculadora de Perímetro y Área del Círculo; y Volumen de un Prisma Circular");

Console.Write("Dame el radio (cm): ");
double radio = Convert.ToDouble(Console.ReadLine());

Console.Write("Dame la altura (cm): ");
double altura = Convert.ToDouble(Console.ReadLine());

// Cálculos usando tus clases de la namespace Application
perimetro = Application.Circulo.CalcularPerimetro(radio);
area = Application.Circulo.CalcularArea(radio);

volumen = Application.PrismaCircular.CalcularVolumenPorArea(area, altura);

Console.WriteLine();
Console.WriteLine($"Perímetro: {perimetro} cm");
Console.WriteLine($"Área: {area} cm²");
Console.WriteLine($"Volumen: {volumen} cm³");
