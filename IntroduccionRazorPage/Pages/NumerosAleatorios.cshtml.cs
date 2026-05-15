using Microsoft.AspNetCore.Mvc.RazorPages;

namespace IntroduccionRazorPage.Pages
{
    public class NumerosAleatoriosModel : PageModel
    {
        public int[] arreglo = new int[20];
        public int[] arregloOrdenado = new int[20];

        public int suma = 0;
        public double promedio = 0;
        public string moda = "";
        public double mediana = 0;

        public void OnGet()
        {
            Random random = new Random();

            for (int i = 0; i < arreglo.Length; i++)
            {
                arreglo[i] = random.Next(0, 101);
            }

            suma = arreglo.Sum();

            promedio = arreglo.Average();

            arregloOrdenado = arreglo.OrderBy(x => x).ToArray();

            var frecuencias = arreglo
                .GroupBy(x => x)
                .Select(g => new
                {
                    Numero = g.Key,
                    Cantidad = g.Count()
                });

            int maxFrecuencia =
                frecuencias.Max(x => x.Cantidad);

            var modas = frecuencias
                .Where(x => x.Cantidad == maxFrecuencia
                         && maxFrecuencia > 1)
                .Select(x => x.Numero)
                .OrderBy(x => x)
                .ToList();

            if (modas.Count > 0)
            {
                moda = string.Join(" y ", modas);
            }
            else
            {
                moda = "No hay moda";
            }

            int mitad = arregloOrdenado.Length / 2;

            mediana =
                (arregloOrdenado[mitad - 1]
                + arregloOrdenado[mitad]) / 2.0;
        }
    }
}