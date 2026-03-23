using System;
using System.Collections.Generic;
using System.Text;

namespace OperacoesComCSV
{
    static class MusicasExtensions
    {
        // Método de extensão para filtrar músicas com base em uma condição fornecida como um delegate de tipo Func<T, bool>, de maneira genérica,
        // permitindo que seja aplicado a qualquer tipo de coleção
        public static IEnumerable<T> FiltrarPor<T>(this IEnumerable<T> colecao, Func<T, bool> condicao)
        {
            foreach (var elemento in colecao)
            {
                if (condicao(elemento))
                {
                    yield return elemento;
                }
            }
        }
    }
}
