// Exercício nº 1 — Fechamento de comanda

// Um cliente do Pede Aí fez este pedido: 2x X-Burger a R$ 24,90 cada, 1x batata média a R$ 12,50, e 3x refri lata a R$ 6,00 cada. Ele é do programa fidelidade.

// Regras do restaurante, nesta ordem:

// Subtotal = soma de todos os itens (quantidade × preço).
// Fidelidade: se o cliente é fidelidade e o subtotal é R$ 50,00 ou mais, aplica 10% de desconto sobre o subtotal.
// Entrega: custa R$ 8,00, mas fica grátis se o valor após o desconto for R$ 60,00 ou mais.
// Total final = valor após desconto + taxa de entrega (se houver).


int xBurger = 2;
int batataMedia = 1;
int refriLata = 3;

decimal precoXBurger = 24.90m;          // dinheiro — sempre decimal, com sufixo m
decimal precoBataMedia = 12.50m;
decimal precoRefriLata = 6.0m;

bool fidelidade = true;

decimal subTotal = (xBurger * precoXBurger) + (batataMedia * precoBataMedia) + (refriLata * precoRefriLata);
decimal desconto = 0;
// 
if (fidelidade && subTotal >= 50) {
    desconto = subTotal * 0.10m;
}

decimal valorAposDesconto = subTotal - desconto; 
decimal taxaDeEntrega = 8.00m;

if (valorAposDesconto >= 60)
{
    taxaDeEntrega = 0;
}

decimal totalFinal = valorAposDesconto + taxaDeEntrega;

Console.WriteLine($"Subtotal: R$ {subTotal:F2}");
Console.WriteLine($"Desconto: R$ {desconto:F2}");
Console.WriteLine($"Taxa de entrega: R$ {taxaDeEntrega:F2}");
Console.WriteLine($"Total final: R$ {totalFinal:F2}");