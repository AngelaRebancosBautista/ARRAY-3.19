using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARRAY_19
{
    internal class Program
    {
        static void Main(string[] args)
        {
            const decimal monthlyIncome = 25000m;

            string[] categories = { "Food", "Rent", "Utilities", "Transport", "Others" };
            decimal[] budgets = new decimal[5];

            Console.WriteLine("Enter monthly budget for each category:");

            for (int i = 0; i < 5; i++)
            {
                while (true)
                {
                    Console.Write($"{categories[i]}: ");
                    if (decimal.TryParse(Console.ReadLine(), out decimal amount) && amount >= 0)
                    {
                        budgets[i] = amount;
                        break;
                    }
                    Console.WriteLine("Invalid input.");
                }
            }

            decimal totalBudget = budgets.Sum();
            Console.WriteLine($"\nTotal Monthly Budget: {totalBudget}");

            if (totalBudget > monthlyIncome)
            {
                Console.WriteLine("WARNING: Your budget exceeds your monthly income!");

                decimal maxBudget = budgets.Max();
                int maxIndex = Array.IndexOf(budgets, maxBudget);

                Console.WriteLine($"Suggested Action: Reduce your {categories[maxIndex]} budget (currently {maxBudget:C})");
            }
            
            
        }
    }
}
        
