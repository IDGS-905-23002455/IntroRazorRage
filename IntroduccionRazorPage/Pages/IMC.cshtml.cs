using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace IntroduccionRazorPage.Pages
{
    public class IMCModel : PageModel
    {
        [BindProperty]
        public string peso { get; set; } = "";

        [BindProperty]
        public string altura { get; set; } = "";

        public double imc = 0;
        public string clasificacion = "";
        public string imagen = "";

        public void OnGet()
        {

        }

        public void OnPost()
        {
            double pesoPersona = Convert.ToDouble(peso);
            double alturaPersona = Convert.ToDouble(altura);

            imc = pesoPersona / (alturaPersona * alturaPersona);

            if (imc < 18)
            {
                clasificacion = "Peso Bajo";
                imagen = "/imagenes/peso_bajo.jpg";
            }
            else if (imc >= 18 && imc < 25)
            {
                clasificacion = "Peso Normal";
                imagen = "/imagenes/peso_normal.jpg";
            }
            else if (imc >= 25 && imc < 27)
            {
                clasificacion = "Sobrepeso";
                imagen = "/imagenes/sobrepeso.jpg";
            }
            else if (imc >= 27 && imc < 30)
            {
                clasificacion = "Obesidad grado I";
                imagen = "/imagenes/obesidad1.jpg";
            }
            else if (imc >= 30 && imc < 40)
            {
                clasificacion = "Obesidad grado II";
                imagen = "/imagenes/obesidad2.jpg";
            }
            else
            {
                clasificacion = "Obesidad grado III";
                imagen = "/imagenes/obesidad3.jpg";
            }

            ModelState.Clear();
        }
    }
}