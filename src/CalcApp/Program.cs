using CalcApp;

var calc = new Calculator();

Console.WriteLine("CalcApp v1.0");
Console.WriteLine($"2 + 3 = {calc.Add(2, 3)}");
Console.WriteLine($"10 - 4 = {calc.Subtract(10, 4)}");
Console.WriteLine($"6 * 7 = {calc.Multiply(6, 7)}");
Console.WriteLine($"20 / 5 = {calc.Divide(20, 5)}");
