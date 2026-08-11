int xBurger = 23;
decimal precoXBurger = 24.90m;
Console.WriteLine($"=== PEDE AÍ - CUPOM ===");
for (int i = 1; i <= xBurger; i++)
{
    decimal subTotal = i * precoXBurger;
    Console.WriteLine($"X-Burger {i} de 23 - acumulado: R$ {subTotal}");
}

Console.WriteLine($"=== TOTAL: R$ {xBurger * precoXBurger} ===");