using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace IntroduccionRazorPage.Pages
{
    public class CifradoCesarModel : PageModel
    {
        [BindProperty]
        public string mensaje { get; set; } = "";

        [BindProperty]
        public int n { get; set; }

        public string resultado = "";

        public void OnGet()
        {

        }

        public void OnPost()
        {
            string alfabeto = "ABCDEFGHIKLMNOPQRSTUVXYZ";

            mensaje = mensaje.ToUpper();

            foreach (char letra in mensaje)
            {
                if (letra == ' ')
                {
                    resultado += " ";
                }
                else
                {
                    int posicion = alfabeto.IndexOf(letra);

                    if (posicion != -1)
                    {
                        int nuevaPosicion =
                            (posicion + n) % alfabeto.Length;

                        resultado +=
                            alfabeto[nuevaPosicion];
                    }
                    else
                    {
                        resultado += letra;
                    }
                }
            }

            ModelState.Clear();
        }
    }
}