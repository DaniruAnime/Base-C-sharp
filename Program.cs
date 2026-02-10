class Program {
    static void Main() {
        Console.Write("Введите номер задания (1 или 2): ");
        int task = int.Parse(Console.ReadLine());

        switch (task) {
            case 1: 
            {
                TaskOne();
                break;
            }
            case 2: 
            {
                TaskTwo();
                break;
            }
            default: 
            {
                Console.WriteLine("Нет такого задания");
                break;
            }
        }

        Console.WriteLine("Нажмите любую клавишу для продолжения...");
        Console.ReadKey();

    }

    // Task 1
    static void TaskOne() {
        Console.Write("Введите a (число возводимое в степень): ");
        int a = int.Parse(Console.ReadLine());

        Console.Write("Введите n (степень): ");
        int n = int.Parse(Console.ReadLine());

        // Result = 1 to avoid getting 0 in the response
        long resultTaskOne = 1;

        // n - fold multiplication of the number a
        for (int countIterations = 0; countIterations < n; ++countIterations) {
            resultTaskOne *= a;
        }

        Console.WriteLine($"Результат первого задания: {a}^{n} = {resultTaskOne}");
    }

    // Task 2
    static void TaskTwo() {
        Console.Write("Введите число x (x >= 100): ");
        int x = int.Parse(Console.ReadLine());

        if (x < 100) {
            Console.WriteLine("Введённое число имеет менее трёх цифр и меньше 100!");
        } else {
            // The last digits of the number (without the first two)
            int lastDigits = x % (int)Math.Pow(10, CountDigits(x) - 2);

            // Get the first and second digits of a number
            int firstDigit = x / (int)Math.Pow(10, CountDigits(x) - 1);
            int secondDigit = x / (int)Math.Pow(10, CountDigits(x) - 2) % 10;

            // A number without a second digit
            int withoutSecond = firstDigit * (int)Math.Pow(10, CountDigits(x) - 2) + lastDigits;

            // Assign the second digit to the right
            int resultTaskTwo = withoutSecond * 10 + secondDigit;

            Console.WriteLine($"Результат второго задания: n = {resultTaskTwo}");
        }
    }

    //Method for Task 2 (Counting the number of digits in a number)
    static int CountDigits(int number) {
        int count = 0;

        while (number > 0) {
            number /= 10;
            ++count;
        }
        return count;
    }

}
