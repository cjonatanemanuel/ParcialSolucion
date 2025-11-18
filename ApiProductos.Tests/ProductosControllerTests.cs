using ApiProductos.Controllers;
using ApiProductos.Models;
using ApiProductos.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace ApiProductos.Tests
{
    public class ProductosControllerTests
    {
        private List<Producto> GetSampleProductos()
        {
            return new List<Producto>
            {
                new Producto
                {
                    Id = "1",
                    Nombre = "Anillo",
                    Precio = 10m,
                    Material = "Metal",
                    Empresa = new Empresa { Id = "e1", Nombre = "Acme", Tipo = "LLC" }
                },
                new Producto
                {
                    Id = "2",
                    Nombre = "Vaso",
                    Precio = 25m,
                    Material = "Vidrio",
                    Empresa = new Empresa { Id = "e2", Nombre = "Beta", Tipo = "SA" }
                },
                new Producto
                {
                    Id = "3",
                    Nombre = "Cadena",
                    Precio = 100m,
                    Material = "metal",
                    Empresa = new Empresa { Id = "e3", Nombre = "Gamma", Tipo = "Llc" } // prueba de case-insensitive
                }
            };
        }

        [Fact]
        public async Task ObtenerMetales_ReturnsOkWithMetalProducts()
        {
            var mockSvc = new Mock<IProductosService>();
            mockSvc.Setup(s => s.GetAllAsync(It.IsAny<CancellationToken>()))
                   .ReturnsAsync(GetSampleProductos());

            var controller = new ProductosController(mockSvc.Object);

            var result = await controller.ObtenerMetales();
            var ok = Assert.IsType<OkObjectResult>(result);
            var lista = Assert.IsType<List<Producto>>(ok.Value!);

            Assert.Equal(2, lista.Count);
            Assert.Contains(lista, p => p.Id == "1");
            Assert.Contains(lista, p => p.Id == "3");
        }

        [Fact]
        public async Task ObtenerMasCaro_ReturnsOkWithMostExpensiveProduct()
        {
            var mockSvc = new Mock<IProductosService>();
            mockSvc.Setup(s => s.GetAllAsync(It.IsAny<CancellationToken>()))
                   .ReturnsAsync(GetSampleProductos());

            var controller = new ProductosController(mockSvc.Object);

            var result = await controller.ObtenerMasCaro();
            var ok = Assert.IsType<OkObjectResult>(result);
            var producto = Assert.IsType<Producto>(ok.Value!);

            Assert.Equal("3", producto.Id);
            Assert.Equal(100m, producto.Precio);
        }

        [Fact]
        public async Task ObtenerEmpresasLLC_ReturnsOkWithLLCProducts()
        {
            var mockSvc = new Mock<IProductosService>();
            mockSvc.Setup(s => s.GetAllAsync(It.IsAny<CancellationToken>()))
                   .ReturnsAsync(GetSampleProductos());

            var controller = new ProductosController(mockSvc.Object);

            var result = await controller.ObtenerEmpresasLLC();
            var ok = Assert.IsType<OkObjectResult>(result);
            var lista = Assert.IsType<List<Producto>>(ok.Value!);

            // Dos empresas con tipo LLC (case-insensitive)
            Assert.Equal(2, lista.Count);
            Assert.Contains(lista, p => p.Empresa != null && p.Empresa.Id == "e1");
            Assert.Contains(lista, p => p.Empresa != null && p.Empresa.Id == "e3");
        }

        [Fact]
        public async Task WhenServiceReturnsEmptyList_MetalesAndLLCReturnEmpty_MasCaroNotFound()
        {
            var mockSvc = new Mock<IProductosService>();
            mockSvc.Setup(s => s.GetAllAsync(It.IsAny<CancellationToken>()))
                   .ReturnsAsync(new List<Producto>());

            var controller = new ProductosController(mockSvc.Object);

            // ObtenerMetales -> Ok + empty list
            var metalesResult = await controller.ObtenerMetales();
            var metalesOk = Assert.IsType<OkObjectResult>(metalesResult);
            var metalesList = Assert.IsType<List<Producto>>(metalesOk.Value!);
            Assert.Empty(metalesList);

            // ObtenerEmpresasLLC -> Ok + empty list
            var llcResult = await controller.ObtenerEmpresasLLC();
            var llcOk = Assert.IsType<OkObjectResult>(llcResult);
            var llcList = Assert.IsType<List<Producto>>(llcOk.Value!);
            Assert.Empty(llcList);

            // ObtenerMasCaro -> NotFound
            var masCaroResult = await controller.ObtenerMasCaro();
            Assert.IsType<NotFoundResult>(masCaroResult);
        }
    }
}