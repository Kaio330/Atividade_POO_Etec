List<Podcast> ListaPodcast = new List<Podcast>();
Logo();
Menu();
void Logo()
{
    Console.ForegroundColor = ConsoleColor.Blue;
    Console.Write(@"                                                                                                                                                                                                     
                                             YUQNLJJJLLOSW                                          
                                         WLDBAAAAAAAAAAAAAABFS                                      
                                      UHAAAAABDJOSUUUSQLFBAAAAABQY                                  
                                    ODAAADLS               WOFAAABJW                                
                                  QDAAAJU                     WOBAAAJY                              
                                YJAAAHY                          QBAADS                             
                               YDAABS                             YFAAAS                            
                              YDAAFW              WOQY              NAAAS                           
                              YDBNY              WFAAL               SFAS                           
                              NAQ                WFAAL                WDDY                          
                             WFD                 WFAAL  QFLY           NBO                          
                           YOFABLY     Y         UFAAL  AAAO          QDADLW                        
                          OBAAAABQ   WHABO  JBFW UFAAL  AAAO YJBDS   WFAAAAAFY                      
                         SBAAAAABQ   UDAAN YAABQ WFAAL  AAAO UDAAN   WFAAAAAAJ                      
                         OAAAAAABQ   UDAAN YAAAQ WFAAL  AAAO UFAAN   WFAAAAAAFW                     
                         UDAAAAABQ   UDAAN YAAAQ WFAAL  AAAO UDAAN   WFAAAAABL                      
                          UBAAAABQ   YJABU YAAAQ WFAAL  AAAO  OBJY   WFAAAAAN                       
                            WLHFQ          YAAAQ WFAAL  BAAO          WJFJS                         
                                           YAAAQ WFAAL  DAAS                                        
                                           YAAAQ WFABL   YY                                         
                                            FABU WFAAL                                              
                                                 WFAAL                                              
                                                 WFAAN                                              
                                                  YWY                                               
                                                                                                    
      "); 
    Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine(@"                                                                                              
                   SDDDFO    OFDDHQ   WHDDDHU    SHDDDS    LDHU    UHDDFY  JDDDDN                   
                   QAJ FBQ  DBO YLAH  WDBWWDAO  NAFU WW   SBAAN   YDBO      YBFY                    
                   QAABBJY UAHY  WFAY WBBW OAJY FBQ      YJAQHBW   WJFBBU   YBFY                    
                   QAJ      JAHOOFAN  WBBONBBS  SBBLONU  SBAAAAJ  YLOSHAN   YBHY                    
                   UJO       WNHHOW   YLJJLSY    YQJFJU YOJW YOJW YSLJLU    YLNY                    
                                                                                                 
                           YSWW WWWUYWYUYWW WWWY   UUWY SWW UYYWWWYUYWYW                            
                            Y Y  Y   Y        Y    Y    Y Y   Y        Y                                                                                                                                                                                                                               
");
    Thread.Sleep(1500);
}



void Menu() 
{
    Logo();
    Console.Clear();
    int op;
    Console.ForegroundColor = ConsoleColor.White;
    Console.WriteLine("Bem vindo!");
    Console.WriteLine("Escolha uma opção: ");
    Console.WriteLine("1 - Criar Podcast");
    Console.WriteLine("2 - Adicionar Episodio");
    Console.WriteLine("3 - Listar Podcast's");
    Console.WriteLine("4 - Sair");
    

    op = Convert.ToInt32(Console.ReadLine());

    switch (op)
    {
        case 1: 
            criarPodcast();
            break;
        case 2:
            adicionarEpisodio();
            break;
        case 3:
            listarPodcast();
            break;
        case 4:
            Console.WriteLine("Saindo da aplicação....");
            Thread.Sleep(2000);
            break;
            
    }
}

void criarPodcast()
{
    Console.Clear();

    string host;
    string nome;

    Console.WriteLine("Digite o nome do Podcast: ");
    nome = Convert.ToString(Console.ReadLine());

    Console.WriteLine("Digite o nome do Host do Podcast: ");
    host = Convert.ToString(Console.ReadLine());

    Podcast podcast1 = new Podcast(nome, host);

   ListaPodcast.Add(podcast1);

    Menu();
}

void adicionarEpisodio()
{
    string podcastdigitado;

    Console.Clear();


    Console.WriteLine("Digite o nome do Podcast: ");
    podcastdigitado = Console.ReadLine();

    string opcao = null;
    string convidado = null;

    do
    {
        foreach (Podcast podcatsSelecinado in ListaPodcast)
        {
            if (podcatsSelecinado.Nome == podcastdigitado)
            {
                int ordem, duracao;
                string titulo;

                Console.WriteLine("Digite o Titulo do seu Episodio:");
                titulo = Console.ReadLine();

                Console.WriteLine("Digite a Duração do Episodio:");
                duracao = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine("Digite a Ordem do Episodio:");
                ordem = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine("Deseja adicionar algum convidado?");
                string opcaoConvidado = Console.ReadLine();

                if(opcaoConvidado == "S" || opcaoConvidado == "s")
                {
                    Console.WriteLine("Digite o Nome do convidado: ");
                    convidado = Console.ReadLine();
                }
                

                Episodio episodio = new Episodio(ordem, titulo, duracao);
                episodio.AdiconarConvidados(convidado);

                podcatsSelecinado.AdicionarEpisodios(episodio);

                Console.WriteLine("Deseja adicionar mais um episodio? ");
                opcao = Console.ReadLine();
            }

        }
    }
    while (opcao == "S" || opcao ==  "s");

    Menu();
   
}

void listarPodcast()
{
    Console.Clear();

    foreach (Podcast podcast in ListaPodcast)
    {
        podcast.ExibirDetalhes();
    }

    Console.Write("Digite qualquer tecla para retornar ao menu...");
    Console.ReadKey();
    Menu();
}