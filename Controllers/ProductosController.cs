using Microsoft.AspNetCore.Mvc;
using LicoreriaLaU.Interfaces;
using LicoreriaLaU.Models;

namespace LicoreriaLaU.Controllers;

public class ProductosController : Controller
{
    private readonly IRepository<Producto> _repository;

    public ProductosController(IRepository<Producto> repository)
    {
        _repository = repository;
    }

    public async Task<IActionResult> Index()
    {
        var productos = await _repository.GetAllAsync();
        return View(productos);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Producto producto)
    {
        if (producto.CategoriaId <= 0)
        {
            producto.CategoriaId = 1; // ID existente en la tabla Categorias
        }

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