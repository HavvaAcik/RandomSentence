using Microsoft.AspNetCore.Mvc;
using RandomSentence.Data;
using RandomSentence.Models;
using Action = RandomSentence.Models.Action;

namespace RandomSentence.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly Random _random;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
            _random = new Random();
        }

        // rastgele cümle üretme yeri
        public IActionResult Index()
        {
            var subjects = _context.Subjects.ToList();
            var actions = _context.Actions.ToList();
            var objects = _context.ObjectItems.ToList();
            var places = _context.Places.ToList();

            string sentence = $"{subjects[_random.Next(subjects.Count)].SubjectName} " +
                              $"{places[_random.Next(places.Count)].PlaceName} " +
                              $"{objects[_random.Next(objects.Count)].ObjectName} " +
                              $"{actions[_random.Next(actions.Count)].ActionName}";

            ViewBag.RandomSentence = sentence;

            // Mevcut verileri de göstermek için
            ViewBag.Subjects = subjects;
            ViewBag.Places = places;
            ViewBag.Objects = objects;
            ViewBag.Actions = actions;

            return View();
        }

        // GET: veri ekleme sayfasý (Index içinde form olacak)
        [HttpGet]
        public IActionResult AddSentence()
        {
            return View();
        }

        // POST: veriyi db ye  ekle
        [HttpPost]
        public IActionResult AddSentence(string subjectName, string placeName, string objectName, string actionName)
        {
            if (!string.IsNullOrWhiteSpace(subjectName))
                _context.Subjects.Add(new Subject { SubjectName = subjectName });

            if (!string.IsNullOrWhiteSpace(placeName))
                _context.Places.Add(new Place { PlaceName = placeName });

            if (!string.IsNullOrWhiteSpace(objectName))
                _context.ObjectItems.Add(new ObjectItem { ObjectName = objectName });

            if (!string.IsNullOrWhiteSpace(actionName))
                _context.Actions.Add(new Action { ActionName = actionName });

            _context.SaveChanges();

            return RedirectToAction("Index"); // Eklemeden sonra ana sayfaya dön
        }
    }
}
