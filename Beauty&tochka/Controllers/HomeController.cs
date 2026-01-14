using System.Diagnostics;
using Beauty_tochka.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Text.Json;

namespace Beauty_tochka.Controllers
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
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult Services()
        {
            return View();
        }

        public IActionResult Masters()
        {
            return View();
        }

        public IActionResult Record()
        {
            return View();
        }

        public IActionResult Contacts()
        {
            return View();
        }

        public IActionResult Cookies()
        {
            // Получаем список записей из сессии
            var sessionData = HttpContext.Session.GetString("Appointments");
            List<Appointment> appointments = new List<Appointment>();
            if (!string.IsNullOrEmpty(sessionData))
            {
                appointments = JsonSerializer.Deserialize<List<Appointment>>(sessionData) ?? new List<Appointment>();
            }

            // Получаем данные из cookies для демонстрации
            ViewBag.CookieUserName = Request.Cookies["UserName"];
            ViewBag.CookiePhone = Request.Cookies["Phone"];
            ViewBag.CookieService = Request.Cookies["Service"];
            ViewBag.CookieMaster = Request.Cookies["Master"];

            return View(appointments); // список сессий передаем как модель
        }

        public IActionResult ServiceDetails(string service)
        {
            var allOptions = new List<ServiceOption>
            {
                 // Маникюр
    new ServiceOption { Name = "Классический маникюр", Description = "Простой уход за ногтями", Category = "Маникюр", Duration = "1 час", Price = "1000p" },
    new ServiceOption { Name = "Французский маникюр", Description = "Светлые кончики ногтей", Category = "Маникюр", Duration = "1.2 часа", Price = "1200p" },
    new ServiceOption { Name = "Аппаратный маникюр", Description = "Современный аппаратный уход", Category = "Маникюр", Duration = "1.1 часа", Price = "1100p" },
    new ServiceOption { Name = "Маникюр с покрытием гель-лак", Description = "Укрепление и долговечное покрытие", Category = "Маникюр", Duration = "1.5 часа", Price = "1500p" },
    new ServiceOption { Name = "Детский маникюр", Description = "Нежный уход за ногтями детей", Category = "Маникюр", Duration = "0.5 часа", Price = "500p" },

    // Педикюр
    new ServiceOption { Name = "Аппаратный педикюр", Description = "Безопасная обработка стоп", Category = "Педикюр", Duration = "1.5 часа", Price = "1500p" },
    new ServiceOption { Name = "Spa-педикюр", Description = "Расслабляющий уход за ногами", Category = "Педикюр", Duration = "2 часа", Price = "2000p" },
    new ServiceOption { Name = "Классический педикюр", Description = "Базовый уход за ногтями и стопами", Category = "Педикюр", Duration = "1.3 часа", Price = "1300p" },
    new ServiceOption { Name = "Педикюр с покрытием гель-лак", Description = "Красивое и долговечное покрытие", Category = "Педикюр", Duration = "2 часа", Price = "2200p" },
    new ServiceOption { Name = "Детский педикюр", Description = "Уход за детскими ногтями и стопами", Category = "Педикюр", Duration = "0.7 часа", Price = "700p" },

    // Стрижки
    new ServiceOption { Name = "Стрижка женская короткая", Description = "Модная короткая стрижка", Category = "Стрижки", Duration = "1 час", Price = "1200p" },
    new ServiceOption { Name = "Стрижка женская средняя", Description = "Стрижка длины до плеч", Category = "Стрижки", Duration = "1.2 часа", Price = "1400p" },
    new ServiceOption { Name = "Стрижка женская длинная", Description = "Длинные волосы и уход", Category = "Стрижки", Duration = "1.5 часа", Price = "1600p" },
    new ServiceOption { Name = "Стрижка мужская классическая", Description = "Базовая мужская стрижка", Category = "Стрижки", Duration = "0.8 часа", Price = "1000p" },
    new ServiceOption { Name = "Стрижка мужская модельная", Description = "Современные мужские стрижки", Category = "Стрижки", Duration = "1 час", Price = "1200p" },
       // Окрашивание волос
    new ServiceOption { Name = "Окрашивание корней", Description = "Освежение цвета корней", Category = "Окрашивание волос", Duration = "1.5 часа", Price = "2000p" },
    new ServiceOption { Name = "Полное окрашивание", Description = "Смена цвета всей длины волос", Category = "Окрашивание волос", Duration = "2.5 часа", Price = "3500p" },
    new ServiceOption { Name = "Мелирование", Description = "Легкие светлые пряди", Category = "Окрашивание волос", Duration = "2 часа", Price = "3000p" },
    new ServiceOption { Name = "Тонирование", Description = "Нейтрализация нежелательных оттенков", Category = "Окрашивание волос", Duration = "1.2 часа", Price = "1800p" },
    new ServiceOption { Name = "Окрашивание балаяж", Description = "Модная техника окрашивания", Category = "Окрашивание волос", Duration = "3 часа", Price = "4000p" },

    // Ресницы
    new ServiceOption { Name = "Наращивание ресниц классика", Description = "Естественный объем", Category = "Ресницы", Duration = "1.5 часа", Price = "2000p" },
    new ServiceOption { Name = "Наращивание ресниц 2D", Description = "Легкий объем", Category = "Ресницы", Duration = "2 часа", Price = "2500p" },
    new ServiceOption { Name = "Наращивание ресниц 3D", Description = "Объемный эффект", Category = "Ресницы", Duration = "2.5 часа", Price = "3000p" },
    new ServiceOption { Name = "Снятие ресниц", Description = "Снятие старых ресниц", Category = "Ресницы", Duration = "0.5 часа", Price = "500p" },
    new ServiceOption { Name = "Коррекция ресниц", Description = "Коррекция через 2-3 недели", Category = "Ресницы", Duration = "1 час", Price = "1200p" },

    // Брови
    new ServiceOption { Name = "Коррекция бровей", Description = "Форма и чистка", Category = "Брови", Duration = "0.5 часа", Price = "500p" },
    new ServiceOption { Name = "Окрашивание хной", Description = "Долговременный эффект", Category = "Брови", Duration = "1 час", Price = "800p" },
    new ServiceOption { Name = "Моделирование бровей", Description = "Идеальная форма под лицо", Category = "Брови", Duration = "1 час", Price = "900p" },
    new ServiceOption { Name = "Брови + окрашивание", Description = "Комплексная услуга", Category = "Брови", Duration = "1.2 часа", Price = "1200p" },
    new ServiceOption { Name = "Брови + коррекция", Description = "Форма + окрашивание", Category = "Брови", Duration = "1.2 часа", Price = "1300p" },

    // Депиляция
    new ServiceOption { Name = "Депиляция ног", Description = "Полная депиляция ног", Category = "Депиляция", Duration = "1 час", Price = "1200p" },
    new ServiceOption { Name = "Депиляция рук", Description = "Полная депиляция рук", Category = "Депиляция", Duration = "0.5 часа", Price = "700p" },
    new ServiceOption { Name = "Депиляция подмышек", Description = "Быстро и безболезненно", Category = "Депиляция", Duration = "0.3 часа", Price = "500p" },
    new ServiceOption { Name = "Депиляция бикини", Description = "Классическая зона бикини", Category = "Депиляция", Duration = "0.8 часа", Price = "1000p" },
    new ServiceOption { Name = "Депиляция глубокое бикини", Description = "Полная обработка", Category = "Депиляция", Duration = "1 час", Price = "1500p" },
        };

            var filteredOptions = allOptions.Where(o => o.Category == service).ToList();
            ViewData["ServiceName"] = service;
            return View(filteredOptions);

        }

        [HttpPost]
        public IActionResult CreateRecord(string UserName, string Phone, string Service, string Master)
        {
            // --- Сохраняем в сессию ---
            var sessionData = HttpContext.Session.GetString("Appointments");
            List<Appointment> appointments = new List<Appointment>();
            if (!string.IsNullOrEmpty(sessionData))
            {
                appointments = JsonSerializer.Deserialize<List<Appointment>>(sessionData) ?? new List<Appointment>();
            }

            var newAppointment = new Appointment
            {
                Name = UserName,
                Phone = Phone,
                Service = Service,
                Master = Master
            };

            appointments.Add(newAppointment);
            HttpContext.Session.SetString("Appointments", JsonSerializer.Serialize(appointments));

            // --- Сохраняем в cookies для демонстрации ---
            CookieOptions options = new CookieOptions
            {
                Expires = DateTime.Now.AddDays(7)
            };
            Response.Cookies.Append("UserName", UserName, options);
            Response.Cookies.Append("Phone", Phone, options);
            Response.Cookies.Append("Service", Service, options);
            Response.Cookies.Append("Master", Master, options);

            return RedirectToAction("Cookies");
        }



        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
