double numero, inteiro, nudecimal;
Console.WriteLine("--- Inteiro e Decimal ---");
Console.Write("Digite um número:");
numero = Convert.ToDouble(Console.ReadLine());
 inteiro = (int)numero;
nudecimal = numero % 1;

Console.WriteLine($"Parte inteira: {inteiro}");
Console.WriteLine($"Parte decimal: {nudecimal:N1}");