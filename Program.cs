using System;

/* HEURÍSTICAS APLICADAS:
   1. Visibilidade do Status: Uso de [Passo X de 3][cite: 29].
   2. Controle e Liberdade: Comandos 'voltar' e 'cancelar'[cite: 30].
   3. Ajuda e Erros: Mensagem específica para códigos 1-10[cite: 31, 33].
*/

int etapa = 1;
string produto = "";
int quantidade = 0;

Console.WriteLine("=== SISTEMA CANTINA UNA ===");

while (etapa <= 3)
{
    if (etapa == 1) 
    {
        Console.WriteLine("\n[Passo 1 de 3] Seleção de Item");
        Console.Write("Digite o código do produto (1 a 10) ou 'cancelar': ");
        string entrada = Console.ReadLine().ToLower();

        if (entrada == "cancelar") break;

        if (int.TryParse(entrada, out int codigo) && codigo >= 1 && codigo <= 10)
        {
            produto = "Produto " + codigo;
            etapa = 2;
        }
        else
        {
            Console.WriteLine($"Código {entrada} não encontrado. Nossos códigos vão de 1 a 10. Tente novamente.");
        }
    }
    else if (etapa == 2)
    {
        Console.WriteLine("\n[Passo 2 de 3] Quantidade");
        Console.Write($"Item: {produto}. Digite a quantidade ou 'voltar': ");
        string entrada = Console.ReadLine().ToLower();

        if (entrada == "voltar") { etapa = 1; continue; }
        
        if (int.TryParse(entrada, out quantidade) && quantidade > 0)
        {
            etapa = 3;
        }
        else
        {
            Console.WriteLine("Erro: Digite um número válido.");
        }
    }
    else if (etapa == 3)
    {
        Console.WriteLine("\n[Passo 3 de 3] Confirmação Final");
        Console.WriteLine($"RESUMO: {quantidade}x {produto}");
        Console.Write("Confirmar? (s/n) ou 'voltar': ");
        string confirma = Console.ReadLine().ToLower();

        if (confirma == "voltar") { etapa = 2; continue; }
        
        if (confirma == "s")
        {
            Console.WriteLine("\nPedido realizado com sucesso!");
            etapa = 4;
        }
        else
        {
            Console.WriteLine("\nPedido cancelado.");
            break;
        }
    }
}