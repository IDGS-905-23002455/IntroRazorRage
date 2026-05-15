using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace IntroduccionRazorPage.Pages
{
    public class BinomioNewtonModel : PageModel
    {
        [BindProperty]
        public int a { get; set; }

        [BindProperty]
        public int b { get; set; }

        [BindProperty]
        public int x { get; set; }

        [BindProperty]
        public int y { get; set; }

        [BindProperty]
        public int n { get; set; }

        public double resultado = 0;

        public List<string> pasos = new List<string>();

        public void OnGet()
        {

        }

        public void OnPost()
        {
            resultado = 0;
            pasos.Clear();

            for (int k = 0; k <= n; k++)
            {
                double combinacion =
                    Factorial(n) /
                    (Factorial(k) * Factorial(n - k));

                double parte1 =
                    Math.Pow(a * x, n - k);

                double parte2 =
                    Math.Pow(b * y, k);

                double termino =
                    combinacion * parte1 * parte2;

                resultado += termino;

                pasos.Add(
                    "k = " + k +
                    "  (" + combinacion + ")" +
                    "(" + (a * x) + "^" + (n - k) + ")" +
                    "(" + (b * y) + "^" + k + ")" +
                    " = " + termino
                );
            }

            ModelState.Clear();
        }

        public double Factorial(int numero)
        {
            double fact = 1;

            for (int i = 1; i <= numero; i++)
            {
                fact *= i;
            }

            return fact;
        }
    }
}