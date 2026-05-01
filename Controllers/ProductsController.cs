using Microsoft.AspNetCore.Mvc;
using ProductMvcApp.Data;
using ProductMvcApp.Models;

public class ProductsController : Controller
{
    private readonly ProductRepository _repo;

    public ProductsController(ProductRepository repo)
    {
        _repo = repo;
    }

    
    public async Task<IActionResult> Index(int page = 1)
    {
        int pageSize = 2;

        var totalCount = await _repo.GetCountAsync(); // you need this method
        int totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

        // Clamp page between 1 and totalPages
        page = Math.Max(1, page);
        page = Math.Min(page, totalPages == 0 ? 1 : totalPages);

        var data = await _repo.GetPaged(page, pageSize);

        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = totalPages;

        return View(data);
    }
    //public async Task<IActionResult> Index()
    //{
    //    return View(await _repo.GetAll());
    //}

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(Product p)
    {
        if (!ModelState.IsValid) return View(p);

        await _repo.Add(p);
        return RedirectToAction("Index");
    }

    public async Task<IActionResult> Edit(int id)
    {
        var data = await _repo.GetById(id);
        return View(data);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(Product p)
    {
        await _repo.Update(p);
        return RedirectToAction("Index");
    }

    public async Task<IActionResult> Delete(int id)
    {
        await _repo.Delete(id);
        return RedirectToAction("Index");
    }
}