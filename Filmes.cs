using System;

class Filme
{
    public string Titulo { get; private set; }
    public int Duracao { get; private set; }
    public Categoria Genero { get; private set; }

    public Filme(string titulo, int duracao, Categoria genero)
    {
        Titulo = titulo;
        Duracao = duracao;
        Genero = genero;
    }

    public void Exibir()
    {
        Console.WriteLine($"Filme: {Titulo} | Duracao: {Duracao} min | Genero: {Genero.Nome}");
    }
}