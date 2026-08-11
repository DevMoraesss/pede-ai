int xBurger1 = 1;
int xBurger2 = 2;
int xBurger3 = 3;
int xBurger4 = 4;
int xBurger5 = 5;
int xBurger6 = 6;
int xBurger7 = 7;

decimal precoXBurger = 24.90m;

decimal subTotal1 = xBurger1 * precoXBurger;
decimal subTotal2 = xBurger2 * precoXBurger;
decimal subTotal3 = xBurger3 * precoXBurger;
decimal subTotal4 = xBurger4 * precoXBurger;
decimal subTotal5 = xBurger5 * precoXBurger;
decimal subTotal6 = xBurger6 * precoXBurger;
decimal subTotal7 = xBurger7 * precoXBurger;

Console.WriteLine($"== PEDE AÍ - CUPOM ==");
Console.WriteLine($"== TOTAL: R$ {subTotal7} ==");
Console.WriteLine($"X-Burger 1 de 7 - acumulado: R$ {subTotal1}");
Console.WriteLine($"X-Burger 2 de 7 - acumulado: R$ {subTotal2}");
Console.WriteLine($"X-Burger 3 de 7 - acumulado: R$ {subTotal3}");
Console.WriteLine($"X-Burger 4 de 7 - acumulado: R$ {subTotal4}");
Console.WriteLine($"X-Burger 5 de 7 - acumulado: R$ {subTotal5}");
Console.WriteLine($"X-Burger 6 de 7 - acumulado: R$ {subTotal6}");
Console.WriteLine($"X-Burger 7 de 7 - acumulado: R$ {subTotal7}");

// Console.WriteLine($"Subtotal: R$ {subTotal:F2}");
// Console.WriteLine($"Desconto: R$ {desconto:F2}");
// Console.WriteLine($"Taxa de entrega: R$ {taxaDeEntrega:F2}");
// Console.WriteLine($"Total final: R$ {totalFinal:F2}");