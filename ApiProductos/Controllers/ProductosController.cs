using ApiProductos.Models;
using ApiProductos.Services;
using Microsoft.AspNetCore.Mvc;

namespace ApiProductos.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ProductosController : ControllerBase
    {
        private readonly IProductosService _productosService;

        public ProductosController(IProductosService productosService)
        {
            _productosService = productosService;
        }

        // GET /Productos/ObtenerMetales
        [HttpGet("ObtenerMetales")]
        public async Task<IActionResult> ObtenerMetales(CancellationToken cancellationToken = default)
        {
            var productos = await _productosService.GetAllAsync(cancellationToken);
            var metales = productos
                .Where(p => !string.IsNullOrWhiteSpace(p.Material) && p.Material.Equals("metal", StringComparison.OrdinalIgnoreCase))
                .ToList();

            return Ok(metales);
        }

        // GET /Productos/ObtenerMasCaro
        [HttpGet("ObtenerMasCaro")]
        public async Task<IActionResult> ObtenerMasCaro(CancellationToken cancellationToken = default)
        {
            var productos = await _productosService.GetAllAsync(cancellationToken);
            var masCaro = productos.OrderByDescending(p => p.Precio).FirstOrDefault();

            if (masCaro == null)
                return NotFound();

            return Ok(masCaro);
        }

        // GET /Productos/ObtenerEmpresasLLC
        [HttpGet("ObtenerEmpresasLLC")]
        public async Task<IActionResult> ObtenerEmpresasLLC(CancellationToken cancellationToken = default)
        {
            var productos = await _productosService.GetAllAsync(cancellationToken);
            var llc = productos
                .Where(p => p.Empresa != null
                            && !string.IsNullOrWhiteSpace(p.Empresa.Tipo)
                            && p.Empresa.Tipo.Equals("LLC", StringComparison.OrdinalIgnoreCase))
                .ToList();

            return Ok(llc);
        }
    }
}