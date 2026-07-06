using Microsoft.AspNetCore.Mvc;
using mini_store.Models;
using mini_store.Data;

namespace mini_store.Controllers
{
    public class CategoriesController : Controller
    {
        private readonly AppDbContext _context;

        public CategoriesController(AppDbContext cn )
        {
            _context=cn;
        }

        public IActionResult Index()
        {

            var categories=_context.Categories.ToList();
            return View(categories);
        }
        

        [HttpPost]
        public IActionResult Create(Categories categories)
        {
            _context.Categories.Add(categories);

            _context.SaveChanges();

            return RedirectToAction("Index");

        }
        // DELETE
        public IActionResult Delete(int id)
        {
            var category = _context.Categories.Find(id);

            if (category != null)
            {
                _context.Categories.Remove(category);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
        // EDIT (GET)
        public IActionResult Edit(int id)
        {
            var category = _context.Categories.Find(id);

            if (category == null)
                return NotFound();

            return View(category);
        }

        // EDIT (POST)
        [HttpPost]
        public IActionResult Edit(Categories category)
        {
            _context.Categories.Update(category);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}