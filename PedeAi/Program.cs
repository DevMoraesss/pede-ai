int quantidade = 23;
decimal precoXBurger = 24.90m;
Console.WriteLine($"=== PEDE AÍ - CUPOM ===");
for (int i = 1; i <= quantidade; i++)
{
    decimal subTotal = i * precoXBurger;
    Console.WriteLine($"X-Burger {i} de {quantidade} - acumulado: R$ {subTotal}");
}

Console.WriteLine($"=== TOTAL: R$ {quantidade * precoXBurger} ===");