using System;

namespace ExamenRegistroVentasMen.consola
{
    internal class Program
    {
       
        const double USD = 1364.0;
        const double EUR = 1598.2;
        const double CNY = 191.22;

        static void Main(string[] args)
        {
            int totalVentasSemestre = 0;
            double totalARSsemestre = 0.0;
            double totalUSDsemestre = 0.0;
            double totalEURsemestre = 0.0;

            for (int mes = 1; mes <= 6; mes++)
            {
                Console.WriteLine($"\nMes {mes}");

                int ventasDelMes = 0;
                double sumaARSMes = 0.0;

                while (true)
                {
                    Console.Write($"Ingrese monto de venta #{ventasDelMes + 1} en ARS (0 para terminar): ");
                    string entrada = Console.ReadLine();
                    if (!double.TryParse(entrada, out double monto) || monto < 0)
                    {
                        Console.WriteLine("Monto inválido. Intente nuevamente.");
                        continue;
                    }
                    if (monto == 0) break;

                    ventasDelMes++;
                    sumaARSMes += monto;

                    
                    double usd = monto / USD;
                    double eur = monto / EUR;
                    double cny = monto / CNY;
                    Console.WriteLine($"Venta #{ventasDelMes}: ARS {monto} | USD {usd} | EUR {eur} | CNY {cny}");
                }

                if (ventasDelMes > 0)
                {
                    double promedio = sumaARSMes / ventasDelMes;
                    double totalUSDmes = sumaARSMes / USD;
                    double totalEURmes = sumaARSMes / EUR;

                    Console.WriteLine("\nResumen mensual:");
                    Console.WriteLine($"Cantidad de ventas: {ventasDelMes}");
                    Console.WriteLine($"Monto total (ARS): {sumaARSMes}");
                    Console.WriteLine($"Monto total (USD): {totalUSDmes}");
                    Console.WriteLine($"Monto total (EUR): {totalEURmes}");
                    Console.WriteLine($"Promedio por venta (ARS): {promedio}");
                }
                else
                {
                    Console.WriteLine("No se registraron ventas este mes.");
                }

                totalVentasSemestre += ventasDelMes;
                totalARSsemestre += sumaARSMes;
                totalUSDsemestre += sumaARSMes / USD;
                totalEURsemestre += sumaARSMes / EUR;
            }

            Console.WriteLine($"Total de ventas del semestre: {totalVentasSemestre}");
            Console.WriteLine($"Suma total en ARS: {totalARSsemestre}");
            Console.WriteLine($"Total acumulado en USD: {totalUSDsemestre}");
            Console.WriteLine($"Total acumulado en EUR: {totalEURsemestre}");

            if (totalVentasSemestre > 0)
            {
                Console.WriteLine($"Promedio general por venta (ARS): {totalARSsemestre / totalVentasSemestre}");
            }

            Console.WriteLine("\nFin del programa. Presione Enter para salir.");
            Console.ReadLine();
        }
    }
}
