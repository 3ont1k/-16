using System;

namespace работа_16
{
    internal class Shareholding
    {
        private string[] names = new string[100];
        private double[] sums = new double[100];
        private int count = 0;
        private Random rnd = new Random();

        public Shareholding(string firstName, double firstSum)
        {
            AddStock(firstName, firstSum);
        }

        private void AddStock(string name, double sum)
        {
            if (count >= names.Length)
                throw new Exception("Портфель заполнен (максимум 100 акций).");
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Название акции не может быть пустым.");
            if (sum <= 0)
                throw new ArgumentOutOfRangeException(nameof(sum), "Сумма должна быть больше 0.");

            names[count] = name.Trim();
            sums[count] = sum;
            count = count + 1;
        }

        public void InputInfo()
        {
            while (count < names.Length)
            {
                Console.Write("Будете инвестировать еще в какие-либо акции? [да/нет]: ");
                string answer = (Console.ReadLine() ?? "").Trim().ToLower();

                if (answer != "да")
                    break;

                Console.Write("Куда будете инвестировать? ");
                string name = Console.ReadLine() ?? "";

                Console.Write($"Введите сумму инвестиций в «{name.Trim()}» (руб): ");
                double sum = Convert.ToDouble(Console.ReadLine());

                AddStock(name, sum);
            }
        }

        public double SimulateMonth()
        {
            Console.WriteLine();
            for (int i = 0; i < count; i = i + 1)
            {
                int eventNumber = rnd.Next(1, 5);

                if (eventNumber == 1)
                {
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.WriteLine($"Ваши акции «{names[i]}» упали в цене на 15%");
                    sums[i] = sums[i] * 0.5;
                }
                else if (eventNumber == 2)
                {
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.WriteLine($"Ваши акции «{names[i]}» обвавились до нуля(");
                    sums[i] = sums[i] * 0;
                }
                else if (eventNumber == 3)
                {
                    Console.ForegroundColor = ConsoleColor.DarkGreen;
                    Console.WriteLine($"Ваши акции «{names[i]}» поднялись в цене на 50%");
                    sums[i] = sums[i] * 1.5;
                }
                else
                {
                    Console.WriteLine($"Спустя месяц ваши акции «{names[i]}» не изменились в цене");
                }

                Console.ForegroundColor = ConsoleColor.Black;
            }

            return GetTotalSum();
        }

        public double GetTotalSum()
        {
            double total = 0;
            for (int i = 0; i < count; i = i + 1)
                total = total + sums[i];
            return total;
        }

        public void PrintInfo(string title)
        {
            Console.WriteLine($"\n--- {title} ---");
            for (int i = 0; i < count; i = i + 1)
                Console.WriteLine($"«{names[i]}»: {sums[i]:F2} руб");

            Console.WriteLine($"Итого: {GetTotalSum():F2} руб");
        }
    }

    internal class Program
    {
        public static void Main(string[] args)
        {
            Console.ForegroundColor = ConsoleColor.Black;
            Console.BackgroundColor = ConsoleColor.DarkGray;
            Console.Title = "пр/р 16";
            Console.Clear();

            string answer = "да";
            while (answer == "да")
            {
                try
                {
                    Console.WriteLine("Куда будете инвестировать в первую очередь? ");
                    string firstName = Console.ReadLine() ?? "";

                    Console.WriteLine($"Введите сумму инвестиций в «{firstName.Trim()}» (руб): ");
                    double firstSum = Convert.ToDouble(Console.ReadLine());

                    Shareholding shareholding = new Shareholding(firstName, firstSum);
                    shareholding.InputInfo();
                    shareholding.PrintInfo("Начальный портфель");

                    shareholding.SimulateMonth();
                    shareholding.PrintInfo("Портфель спустя месяц");
                }
                catch (FormatException ex)
                {
                    HandleError(ex);
                }
                catch (ArgumentException ex)
                {
                    HandleError(ex);
                }
                catch (Exception ex)
                {
                    HandleError(ex);
                }

                Console.Write("\nХотите еще раз запустить программу? [да/нет]: ");
                answer = (Console.ReadLine() ?? "").Trim().ToLower();
                Console.Clear();
            }
        }

        private static void HandleError(Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine($"\nОшибка: {ex.Message}");
            Console.ForegroundColor = ConsoleColor.Black;
        }
    }
}
