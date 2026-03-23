using OperacoesComCSV;

//Abre o arquivo "musicas.csv" para leitura usando um FileStream, garantindo que o recurso seja liberado corretamente após o uso
using var arquivo = new FileStream("musicas.csv", FileMode.Open, FileAccess.Read);
using var stream  = new StreamReader(arquivo);//Cria um StreamReader para ler o conteúdo do arquivo, permitindo a leitura linha por linha


//Funções delegate para filtrar músicas com base em diferentes critérios
/*Func<Musica, bool> FiltrarPorArtista = musica => musica.Artista == "Megadeth";
Func<Musica, bool> FiltrarMaisLongas = musica => musica.Duracao >= 200000;
Func<Musica, bool> FiltrarComecamCom = musica => musica.Titulo.StartsWith("P");*/

void ExibirMusicas(IEnumerable<Musica> musicas)
{
    var contador = 1;
    foreach (var musica in musicas) {
        Console.WriteLine($"Título: {musica.Titulo}, Artista: {musica.Artista}, Duração: {musica.Duracao} segundos, Gênero: {musica.Genero}");
        contador++;
        if (contador == 200) break;//mostra apenas as primeiras 150 músicas para evitar sobrecarregar a saída do console
    }
}

IEnumerable<Musica> ObterMusicas(StreamReader stream)
{
    var linha = stream.ReadLine(); //Lê linha a linha do arquivo, a primeira linha é o cabeçalho, então é ignorada
    while (linha is not null) {
        
        var partes = linha.Split(';'); //Separa os dados usando o ponto e vírgula como delimitador
        var musica = new Musica
        {
            Titulo = partes[0],
            Artista = partes[1],
            Duracao = int.Parse(partes[2]),
            Genero = partes[3]
        };
        yield return musica;//Retorna a música atual e continua a execução na próxima chamada, permitindo a leitura eficiente de grandes arquivos sem carregar tudo na memória
        linha = stream.ReadLine();//Lê a próxima linha do arquivo
    }
    
}

//Aplica os filtros definidos usando os métodos de extensão para obter as músicas que atendem a todas as condições
var musicas = ObterMusicas(stream)
    .Where(musica => musica.Genero == "Heavy Metal")//Expressão lambda (arrow function em JS) para filtrar músicas do gênero "Heavy Metal, e utilizando o LINQ"
    .Where(musica => musica.Titulo.StartsWith('M'));//Expressão lambda (arrow function em JS) para filtrar músicas que começam com a letra M, e utilizando o LINQ"
ExibirMusicas(musicas);