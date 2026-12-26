

class Program
{
    static void Main()
    {
        Random random = new Random();
        int games = 0;        // oynanılan oyun sayı
        int wins = 0;         // qələbə sayı
        int best = 0;         // ən az cəhdlə qələbə (0 = hələ yoxdur)
        string again = "h";

        Console.WriteLine("=== Ədəd Tapma Oyunu ===");

        do
        {
            int secret = random.Next(1, 101);   // 1-dən 100-ə qədər
            int maxAttempts = 7;
            bool won = false;

            Console.WriteLine("\n1-100 arası ədəd tutdum. 7 cəhdin var.");

            for (int attempt = 1; attempt <= maxAttempts; attempt++)
            {
                Console.Write($"Cəhd {attempt}/{maxAttempts}. Təxminin: ");
                int guess;

                // Ədəd olmayan və ya aralıqdan kənar cavabı qəbul etmirik
                while (!int.TryParse(Console.ReadLine(), out guess) || guess < 1 || guess > 100)
                {
                    Console.Write("1-100 arası tam ədəd yaz: ");
                }

                if (guess == secret)
                {
                    Console.WriteLine($"Təbriklər! {attempt} cəhddə tapdın.");
                    won = true;
                    wins++;
                    if (best == 0 || attempt < best)
                    {
                        best = attempt;
                    }
                    break;
                }
                else if (guess < secret)
                {
                    Console.WriteLine("Daha böyük ədəd yoxla.");
                }
                else
                {
                    Console.WriteLine("Daha kiçik ədəd yoxla.");
                }
            }

            if (!won)
            {
                Console.WriteLine($"Cəhdlər bitdi. Ədəd {secret} idi.");
            }

            games++;

            Console.WriteLine("\n--- Statistika ---");
            Console.WriteLine($"Oyun: {games}, Qələbə: {wins}, Məğlubiyyət: {games - wins}");
            if (best > 0)
            {
                Console.WriteLine($"Ən yaxşı nəticə: {best} cəhd");
            }

            Console.Write("\nYenə oynayaq? (h/y): ");
            again = (Console.ReadLine() ?? "").Trim().ToLower();
        }
        while (again == "h");
    }
}
