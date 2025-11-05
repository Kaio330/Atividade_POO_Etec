class Podcast {
    private List<Episodio> episodios = new();
    public Podcast(string nome, string host) 
    {
        Nome = nome;
        Host = host;
    }

    public string Host { get; set; }
    public string Nome { get; set; }
    public int TotalEpisodios => episodios.Count; 

    public void AdicionarEpisodios(Episodio episodio)
    {
        episodios.Add(episodio);
    }

    public void ExibirDetalhes()
    {
        Console.WriteLine($"Podcast | {Nome} |\nApresentado por: {Host}\n"); 
        foreach (Episodio ep in episodios)
        {
            Console.WriteLine (ep.Resumo);
        }

        Console.WriteLine($"\n\n Total de Episodios: {TotalEpisodios}.\n\n");
    }


}