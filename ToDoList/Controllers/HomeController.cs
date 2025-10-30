using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ToDoList.Models;

namespace ToDoList.Controllers
{
    public class HomeController : Controller
    {
        private readonly ToDoContext context;
        public HomeController(ToDoContext ctx) => context = ctx;

        // ===================== INDEX (uses ToDoViewModel) =====================
        public ViewResult Index(string id)
        {
            var filters = new Filters(id);

            var model = new ToDoViewModel
            {
                Filters = filters,
                Categories = context.Categories.ToList(),
                Statuses = context.Statuses.ToList(),
                DueFilters = Filters.DueFilterValues
            };

            IQueryable<ToDo> query = context.ToDos
                .Include(t => t.Category)
                .Include(t => t.Status);

            if (filters.HasCategory)
                query = query.Where(t => t.CategoryId == filters.CategoryId);

            if (filters.HasStatus)
                query = query.Where(t => t.StatusId == filters.StatusId);

            if (filters.HasDue)
            {
                var today = DateTime.Today;
                if (filters.IsPast) query = query.Where(t => t.DueDate < today);
                if (filters.IsFuture) query = query.Where(t => t.DueDate > today);
                if (filters.IsToday) query = query.Where(t => t.DueDate == today);
            }

            model.Tasks = query.OrderBy(t => t.DueDate).ToList();
            return View(model);
        }

        // ===================== ADD (GET) — returns ViewModel =====================
        [HttpGet]
        public ViewResult Add()
        {
            var model = new ToDoViewModel
            {
                CurrentTask = new ToDo { StatusId = "open" }, // default for dropdown
                Categories = context.Categories.ToList(),
                Statuses = context.Statuses.ToList()
            };
            return View(model);
        }

        // ===================== ADD (POST) — binds ViewModel =====================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add([Bind("CurrentTask")] ToDoViewModel model)
        {
            if (ModelState.IsValid)
            {
                context.ToDos.Add(model.CurrentTask);
                context.SaveChanges();
                return RedirectToAction("Index");
            }

            // reload dropdowns when validation fails
            model.Categories = context.Categories.ToList();
            model.Statuses = context.Statuses.ToList();
            return View(model);
        }

        // ===================== FILTER =====================
        [HttpPost]
        public IActionResult Filter(string[] filter)
        {
            string nextId = string.Join('-', filter);
            return RedirectToAction("Index", new { ID = nextId });
        }

        // ===================== MARK COMPLETE =====================
        [HttpPost]
        public IActionResult MarkComplete([FromRoute] string id, ToDo selected)
        {
            var entity = context.ToDos.Find(selected.Id);
            if (entity != null)
            {
                entity.StatusId = "closed";
                context.SaveChanges();
            }
            return RedirectToAction("Index", new { ID = id });
        }

        // ===================== DELETE COMPLETE =====================
        [HttpPost]
        public IActionResult DeleteComplete(string id)
        {
            var toDelete = context.ToDos.Where(t => t.StatusId == "closed").ToList();
            if (toDelete.Count > 0)
            {
                context.ToDos.RemoveRange(toDelete);
                context.SaveChanges();
            }
            return RedirectToAction("Index", new { ID = id });
        }
    }
}
