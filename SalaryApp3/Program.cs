using SalaryApp3;

Console.WriteLine("=== Расчёт заработной платы сотрудника ===\n");

var salaryService = new SalaryService();

try
{
    // Пример использования
    Console.WriteLine("Пример 1: Ставка 500 руб/час, 160 часов, премия 10000, налог 13%");
    decimal salary1 = salaryService.CalculateSalary(500, 160, 10000, 13);
    Console.WriteLine($"Результат: {salary1} руб.\n");

    Console.WriteLine("Пример 2: Ставка 500 руб/час, 200 часов, премия 10000, налог 13%");
    decimal salary2 = salaryService.CalculateSalary(500, 200, 10000, 13);
    Console.WriteLine($"Результат: {salary2} руб.\n");

    Console.WriteLine("Пример 3: Ставка 500 руб/час, 220 часов, премия 10000, налог 13%");
    decimal salary3 = salaryService.CalculateSalary(500, 220, 10000, 13);
    Console.WriteLine($"Результат: {salary3} руб.\n");
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Ошибка: {ex.Message}");
}

Console.WriteLine("\nНажмите любую клавишу для выхода...");
Console.ReadKey();