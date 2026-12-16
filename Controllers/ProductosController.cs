using LicoreriaLaU.Interfaces;
using LicoreriaLaU.Models;
using Microsoft.AspNetCore.Mvc;

namespace LicoreriaLaU.Controllers;

public class ProductosController : Controller
{
    private readonly IRepository<Producto> _repository;

    public ProductosController(IRepository<Producto> repository)
    {
        _repository = repository;
    }

    // GET: /Productos
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var productos = await _repository.GetAllAsync();
        return View(productos);
    }

    // GET: /Productos/Create
    [HttpGet]
    public IActionResult Create()
    {
        return View(new Producto { CategoriaId = 2 });
    }

    // POST: /Productos/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Producto producto)
    {
        producto.Nombre = producto.Nombre?.Trim() ?? string.Empty;
        ModelState.Remove(nameof(Producto.Categoria));

        if (!ModelState.IsValid)
        {
            return View(producto);
        }

        await _repository.AddAsync(producto);
        await _repository.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}