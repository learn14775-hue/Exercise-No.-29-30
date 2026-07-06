using Microsoft.AspNetCore.Mvc;
using mini_store.Models;
using mini_store.Data;

namespace mini_store.Controllers
{
    public class ProductsController:Controller
    {
        private readonly AppDbContext _context ; 
        public readonly IWebHostEnvironment _webhostingEnvorment;
        public ProductsController(AppDbContext cn, IWebHostEnvironment wse)
        {
            _context=cn;
            _webhostingEnvorment=wse;

        }
         
         


        //داله القراءه
           [Route("dashboard")]

        public IActionResult Index(string searchTerm, int? categoryId)
{
    var categories = _context.Categories.ToList();
    ViewBag.categories = categories;

    var Productquery = _context.Product.AsQueryable();

    // 🔍 بحث باسم المنتج
    if (!string.IsNullOrEmpty(searchTerm))
    {
        Productquery = Productquery
            .Where(p => p.Name.Contains(searchTerm));
    }

    // 🔍 فلترة حسب الفئة
    if (categoryId != null && categoryId != 0)
    {
        Productquery = Productquery
            .Where(p => p.CategoryId == categoryId);
    }

    var products = Productquery.ToList();

    ViewBag.CurrentSearch = searchTerm;
    ViewBag.SelectedCategory = categoryId;

    return View(products);
}
        public IActionResult Create()
        {
            return View();
        }

          
          //داله الإضافة
         [HttpPost]

         public IActionResult Create(Product product)
        {
            
            

if(ModelState.IsValid)
{
    _context.Product.Add(product);
    _context.SaveChanges();

    return RedirectToAction("Index");
}




      
            if(product.ImageFile !=null)
            {
                string UploadFloder=Path.Combine(_webhostingEnvorment.WebRootPath,"Images");

                if(!Directory.Exists(UploadFloder))
                {
                    Directory.CreateDirectory(UploadFloder);
                }
               
                string extention=Path.GetExtension(product.ImageFile.FileName);
                
                string UniqueFileName=Guid.NewGuid().ToString() + extention;    

                string Filepath=Path.Combine(UploadFloder,UniqueFileName)   ; 

                product.Images= UniqueFileName ;
                
              ModelState.Remove(nameof(Product.Images));

                
                using(var filestrame=new FileStream(Filepath,FileMode.Create))
                {
                    product.ImageFile.CopyTo(filestrame);
                }


            }

           
            if(ModelState.IsValid)
            {

                  _context.Product.Add(product);  // insert into Products Table 
                  _context.SaveChanges();

                  return RedirectToAction("Index");
            
            }
           ViewBag.categories=_context.Categories.ToList();
        
           return View("Index",_context.Product.ToList());
        }

            public IActionResult Delete(int id)
        {
            var products=_context.Product.Find(id);

            if(products !=null)
            {
                _context.Product.Remove(products);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
              var products=_context.Product.Find(id);
               var categories=_context.Categories.ToList();
            ViewBag.categories=categories;
               if(products == null)
            {
                return NotFound();
            }

            return View(products);
        }

        [HttpPost]
        public IActionResult Edit(Product product)
        {
            _context.Product.Update(product);
            _context.SaveChanges();

            return RedirectToAction("index");


        }

    }
}