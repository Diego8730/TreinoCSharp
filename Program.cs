
// using = "vou usar ferramentas prontas destas caixas".
// System.Collections.Generic traz a List (lista).
// System.Linq traz Where, OrderBy e Sum (os primos do WHERE, ORDER BY e SUM do SQL).
using System;
using System.Collections.Generic;
using System.Linq;

// Criamos uma lista de clientes, igual à tabela CLIENTES do banco.
// Cada "new Cliente" é como uma linha da tabela (um INSERT).
var clientes = new List<Cliente>
{
    new Cliente { Id = 1, Nome = "Maria Silva", Email = "maria.silva@email.com", TotalPedidos = 249.80m },
    new Cliente { Id = 2, Nome = "João Santos", Email = "joao@email.com",       TotalPedidos = 199.90m },
    new Cliente { Id = 3, Nome = "Ana Costa",   Email = "ana@email.com",        TotalPedidos = 299.00m },
    new Cliente { Id = 4, Nome = "Carlos Lima", Email = "carlos@email.com",     TotalPedidos = 0m },
};

// SELECT nome, email FROM CLIENTES  ->  percorrer a lista com foreach
Console.WriteLine("== Todos os clientes ==");
foreach (var cliente in clientes)
{
    Console.WriteLine($"{cliente.Id} - {cliente.Nome} ({cliente.Email})");
}

// WHERE total > 250  ->  Where filtra a lista, igual ao seu desafio do JOIN
Console.WriteLine();
Console.WriteLine("== Clientes com pedidos acima de R$ 250 ==");
var acimaDe250 = clientes.Where(c => c.TotalPedidos > 250);
foreach (var cliente in acimaDe250)
{
    Console.WriteLine($"{cliente.Nome}: R$ {cliente.TotalPedidos:F2}");
}

// ORDER BY total DESC  ->  OrderByDescending ordena do maior para o menor
Console.WriteLine();
Console.WriteLine("== Ranking de quem mais gastou ==");
var ranking = clientes.OrderByDescending(c => c.TotalPedidos);
foreach (var cliente in ranking)
{
    Console.WriteLine($"{cliente.Nome}: R$ {cliente.TotalPedidos:F2}");
}

// SUM(total)  ->  Sum soma os valores da lista
var totalGeral = clientes.Sum(c => c.TotalPedidos);
Console.WriteLine();
Console.WriteLine($"Total geral de pedidos: R$ {totalGeral:F2}");

// A classe Cliente é o "molde" de cada cliente, igual às colunas da tabela:
// Id, Nome, Email e TotalPedidos são as propriedades (as colunas).
// Em C# com comandos soltos no topo, a classe fica no final do arquivo.
class Cliente
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public string Email { get; set; } = "";
    public decimal TotalPedidos { get; set; }
}