using LicoreriaLaU.Interfaces;
using LicoreriaLaU.Models;
using LicoreriaLaU.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LicoreriaLaU.Controllers;

[Authorize] // Solo usuarios autenticados pueden entrar a este controlador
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
        return View(new ProductoCreateViewModel());
    }

    // POST: /Productos/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductoCreateViewModel vm)
    {
        vm.Nombre = vm.Nombre?.Trim() ?? string.Empty;

        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        var nuevoProducto = new Producto
        {
            Nombre = vm.Nombre,
            Precio = vm.Precio,
            Stock = vm.Stock,
            CategoriaId = vm.CategoriaId
        };

        await _repository.AddAsync(nuevoProducto);
        await _repository.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // POST: /Productos/Delete/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")] // SOLO el Admin puede borrar
    public async Task<IActionResult> Delete(int id)
    {
        var producto = await _repository.GetByIdAsync(id);
        if (producto != null)
        {
            _repository.Remove(producto);
            await _repository.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}
