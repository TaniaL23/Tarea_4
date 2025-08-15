using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Tarea_4.Models;

namespace Tarea_4.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            var razas = new List<(string Raza, decimal Peso, string Tamano, int Edad)>
            {
                ("Labrador Retriever", 30, "Grande", 12),
                ("Pastor Alemán", 35, "Grande", 11),
                ("Bulldog Francés", 12, "Pequeño", 10),
                ("Golden Retriever", 32, "Grande", 12),
                ("Beagle", 10, "Mediano", 14),
                ("Poodle", 8, "Pequeño", 15),
                ("Chihuahua", 3, "Pequeño", 16),
                ("Rottweiler", 50, "Grande", 10),
                ("Bulldog Inglés", 23, "Mediano", 9),
                ("Dálmata", 25, "Mediano", 13),
                ("Husky Siberiano", 27, "Grande", 12),
                ("Shih Tzu", 6, "Pequeño", 15),
                ("Doberman", 40, "Grande", 12),
                ("Border Collie", 20, "Mediano", 14),
                ("Boxer", 30, "Grande", 10),
                ("Pug", 7, "Pequeño", 14),
                ("Bóxer Francés", 8, "Pequeño", 13),
                ("Cocker Spaniel", 12, "Mediano", 14),
                ("Maltés", 4, "Pequeño", 15),
                ("Pastor Australiano", 25, "Mediano", 13)
            };

            var nombres = new[]
            {
                "Max", "Luna", "Rocky", "Bella", "Toby", "Maya", "Simba", "Nala", "Zeus", "Daisy",
                "Coco", "Milo", "Sasha", "Bruno", "Lola", "Chester", "Gala", "Bobby", "Kira", "Leo"
            };

            var rnd = new Random();
            var mascotas = new List<Mascota>();

            // Generar al menos 100 mascotas
            for (int i = 0; i < 100; i++)
            {
                var raza = razas[rnd.Next(razas.Count)];
                var nombre = nombres[rnd.Next(nombres.Length)];

                mascotas.Add(new Mascota
                {
                    Nombre = nombre,
                    Raza = raza.Raza,
                    Peso = raza.Peso,
                    Tamano = raza.Tamano,
                    Edad = raza.Edad
                });
            }

            return View(mascotas);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
