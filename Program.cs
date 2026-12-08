// `ChangeName` изменяет объект, видимый снаружи, а `ReplaceHero` не заменяет исходную переменную потому что ChangeName меняет поле обьекта а ReplaceHero только локальную ссылку

// **Вопрос:** почему следующий код не компилируется?

// ```csharp
// void Print(in int value) {
//     value = 10;
// } потому что модификатор in  делает параметр доступным только для чтения


// void DoubleValue(ref int number) {
//     number = number * 2;
// }

// int x = 5;
// DoubleValue(ref x);
// Console.WriteLine(x); 

// void Swap(ref int a, ref int b)
// {
//    int temp = a;
//    a = b;
//    b = temp;
// }
// int x1 = 10;
// int x2 = 20;

// Console.WriteLine($"До обмена: x1 = {x1}, x2 = {x2}");
// Swap(ref x1, ref x2);
// Console.WriteLine($"После обмена: x1 = {x1}, x2 = {x2}");
// // аргументы по умолчанию передаются по значению при вызове Swap(x, y) в метод попадают копии значений переменных



// bool TryDivide(int a, int b, out int result)
// {
//     if (b == 0)
//     {
//         result = 0;
//         return false;
//     }

//     result = a / b;
//     return true;
// }
// int result = 0;
// int a = 5;
// int b = 4;
// Console.WriteLine(TryDivide(a, b, out result));

// bool TryDivide(int dividend, int divisor, out int quotient, out int remainder)
// {
//     if (divisor == 0)
//     {
//         quotient = 0;
//         remainder = 0;
//         return false;
//     }

//     quotient = dividend / divisor;
//     remainder = dividend % divisor;
//     return true;
// }

// void Print(ref int value)
// {
//     value = 10;
// }
// int x = 5;
// Print(ref x);
// Console.WriteLine(x);
// // код не работал потому что параметр с in нельзя изменять



// struct CharacterStats
// {
//     public string Name;
//     public int Health;
//     public int Damage;
//     public int Armor;
// }


// class Program
// {
//     static void PrintStats(in CharacterStats stats)
//     {
//         Console.WriteLine($"Имя: {stats.Name}");
//         Console.WriteLine($"HP: {stats.Health}");
//         Console.WriteLine($"Урон: {stats.Damage}");
//         Console.WriteLine($"Броня: {stats.Armor}");
//     }
//     CharacterStats stats = new CharacterStats
//     {

//     };


//     static void Main()
//     {
//         var hero = new CharacterStats
//         {
//             Health = 100,
//             Damage = 25,
//             Armor = 15
//         };

//         PrintStats(hero);
//     }
// }



// string heroName = "Артур";
// int heroHealth = 80;
// int heroMana = 30;
// CharacterStats heroStats = new CharacterStats
// {
//     Health = heroHealth,
//     Damage = 15,
//     Armor = 10
// };

// PrintCharacterInfo(heroName, 5);
// PrintCharacterInfo(heroName, 5, detailed: true); // вызов с именованным аргументом
// PrintStats(in heroStats);

// Heal(ref heroHealth, 20);
// Console.WriteLine($"Здоровье после лечения: {heroHealth}");

// int totalDamage = CalculateDamage(heroStats.Damage, 5);
// Console.WriteLine($"Итоговый урон с бонусом: {totalDamage}");

// if (TryUseSkill(heroMana, heroStats.Damage, out int skillDamage))
// {
//     Console.WriteLine($"Умение применено! Урон умения: {skillDamage}");
// }
// else
// {
//     Console.WriteLine("Недостаточно маны для умения.");
// }

// Console.WriteLine();

// // 1. Используем ref, так как переменная здоровья уже инициализирована до вызова,
// // и метод должен изменить её исходное значение у вызывающего кода.
// void Heal(ref int health, int amount)
// {
//     health = health + amount;
// }

// // 2. Используем обычную передачу по значению, так как метод не меняет исходные данные,
// // а только вычисляет итоговый урон и возвращает его через return.
// int CalculateDamage(int baseDamage, int bonusDamage)
// {
//     return baseDamage + bonusDamage;
// }

// // 3. Используем out для урона умения, так как метод обязан записать туда результат
// // на каждом пути выполнения, а переменная до вызова может быть не инициализирована.
// bool TryUseSkill(int mana, int baseDamage, out int skillDamage)
// {
//     if (mana >= 20)
//     {
//         skillDamage = baseDamage * 2;
//         return true;
//     }
//     else
//     {
//         skillDamage = 0;
//         return false;
//     }
// }

// // 4. Используем in, чтобы передать структуру по ссылке без копирования её полей
// // и запретить изменение характеристик персонажа внутри метода.
// void PrintStats(in CharacterStats stats)
// {
//     Console.WriteLine($"HP: {stats.Health} | Урон: {stats.Damage} | Броня: {stats.Armor}");
// }

// // 5. Используем необязательный параметр detailed со значением по умолчанию false,
// // чтобы при обычном вызове выводилась краткая строка, а при необходимости — подробная.
// void PrintCharacterInfo(string name, int level, bool detailed = false)
// {
//     if (detailed)
//     {
//         Console.WriteLine($"Персонаж: {name}, Уровень: {level} (подробный режим)");
//     }
//     else
//     {
//         Console.WriteLine($"{name} (ур. {level})");
//     }
// }

// struct CharacterStats
// {
//     public int Health;
//     public int Damage;
//     public int Armor;
// }

int balance = 20000;

if (Withdraw(1200, out balance))
    Console.WriteLine($"Списание прошло. Остаток: {balance}р.");
else
    Console.WriteLine($"Отказ в списании. Остаток без изменений: {balance}р.");


bool Withdraw(int amount, out int balanceAfter)
{
    if (balance > amount)
    {
        balance -= amount;
        balanceAfter = balance;
        return true;
    }
    else
    {
        balanceAfter = balance;
        return false;
    }
} 