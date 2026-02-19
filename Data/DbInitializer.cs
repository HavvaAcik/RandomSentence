using RandomSentence.Models;
using Action = RandomSentence.Models.Action;

namespace RandomSentence.Data
{
    public static class DbInitializer
    {
        public static void Initialize(ApplicationDbContext context)
        {
            context.Database.EnsureCreated();

            if (!context.Subjects.Any())
            {
                var subjects = new Subject[]
                {
                    new Subject { SubjectName = "Ayşe" },
                    new Subject { SubjectName = "Ördek" },
                    new Subject { SubjectName = "Robot" }
                };
                context.Subjects.AddRange(subjects);
            }

            if (!context.Actions.Any())
            {
                var actions = new Action[]
                {
                    new Action { ActionName = "boş boş bakınıyor" },
                    new Action { ActionName = "dans ediyor" },
                    new Action { ActionName = "uçuyor" }
                };
                context.Actions.AddRange(actions);
            }

            if (context.ObjectItems.Any())
            {
                context.ObjectItems.RemoveRange(context.ObjectItems);
            }

            var objects = new ObjectItem[]
            {
                new ObjectItem { ObjectName = "gülerek" },
                new ObjectItem { ObjectName = "ağlayarak" },
                new ObjectItem { ObjectName = "kahkaha atarak" }
            };
            context.ObjectItems.AddRange(objects);

            if (!context.Places.Any())
            {
                var places = new Place[]
                {
                    new Place { PlaceName = "kütüphanede" },
                    new Place { PlaceName = "okul bahçesinde" },
                    new Place { PlaceName = "sahilde" }
                };
                context.Places.AddRange(places);
            }
            context.SaveChanges();
        }
    }
}
