int[] salary = { 45000, 52000, 38000, 61000, 49000, 80000 };
int[] department = { 1, 2, 1, 1, 2, 1 };
int[] years = { 2, 5, 1, 10, 3, 8 };

Console.WriteLine("--- Анализ данных ---");

double maxSalary = 0;
for (int i = 0; i < salary.Length; i++)
{
    if (salary[i] > maxSalary)
    { 
        maxSalary = salary[i]; 
    }
}
Console.WriteLine("Максимальная ЗП среди всех сотрудников: " + maxSalary);

double sumITSalary = 0;
int ITWorkers = 0;
for (int j = 0; j < salary.Length; j++)
{
    if (department[j] == 1) 
    {
        double bonus = salary[j] * 0.15;
        sumITSalary = sumITSalary + salary[j] + bonus;
        ITWorkers++;
    }
}
double avgITSalary = sumITSalary / ITWorkers;
Console.WriteLine("Средний доход IT с премией: " + avgITSalary);

// Поиск минимального стажа
int minYears = int.MaxValue;
for (int k = 0; k < years.Length; k++)
{
    if (years[k] < minYears)
    {
        minYears = years[k];
    }
}
Console.WriteLine("Мин. стаж: " + minYears);

// Поиск сотрудника с ЗП ровно 38000
int neededSalaryIndex = -1;
for (int z = 0; z < salary.Length; z++)
{
    if (salary[z] == 38000) neededSalaryIndex = z;
    break;
}
Console.WriteLine("Индекс сотрудника (38000): " + neededSalaryIndex);
