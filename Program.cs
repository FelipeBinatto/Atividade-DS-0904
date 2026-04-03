using System;

class Program
{
    static void Main(string[] args)
    {
        // Criar categorias
        Categoria catAcao = new Categoria("Acao");
        Categoria catDrama = new Categoria("Drama");

        // Criar filmes
        Filme f1 = new Filme("Vingadores", 140, catAcao);
        Filme f2 = new Filme("Homem Aranha", 130, catAcao);
        Filme f3 = new Filme("A Procura da Felicidade", 115, catDrama);

        // Exibir
        f1.Exibir();
        f2.Exibir();
        f3.Exibir();
    }
}