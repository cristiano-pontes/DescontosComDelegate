using System;
using System.Globalization;

namespace DescontosComDelegate
{
    // Delegate recebe um decimal (preço) e devolve um decimal (preço final).
    public delegate decimal CalculateDiscount(decimal originalPrice);

    internal class Program
    {
        static void Main()
        {
            // Garante leitura/escrita com separador decimal .
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

            Console.Write("Informe o preço original do produto: ");
            string? input = Console.ReadLine();

            if (!decimal.TryParse(input, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal originalPrice))
            {
                Console.WriteLine("Valor inválido. Digite um número (ex: 199.90).");
                return;
            }

            if (originalPrice < 0)
            {
                Console.WriteLine("O preço não pode ser negativo.");
                return;
            }

            // Delegate apontando para um método compatível
            CalculateDiscount discountPolicy = ApplyTenPercentDiscount;

            // Uso do delegate no fluxo
            decimal finalPrice = discountPolicy(originalPrice);

            Console.WriteLine($"Preço original: {originalPrice:F2}");
            Console.WriteLine($"Preço com 10% de desconto: {finalPrice:F2}");
        }

        // Método compatível com o delegate CalculateDiscount
        private static decimal ApplyTenPercentDiscount(decimal originalPrice)
        {
            const decimal discountRate = 0.10m; // 10%
            decimal discountValue = originalPrice * discountRate;
            return originalPrice - discountValue;
        }
    }
}
