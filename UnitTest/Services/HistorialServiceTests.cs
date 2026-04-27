using System;
using Xunit;
using BancaEnLinea.Models;
using BancaEnLinea.Services;
using System.Linq;

namespace UnitTest.Services
{
    public class HistorialServiceTests
    {
        [Fact]
        public void ExportarCsv_GeneraArchivoNoVacio()
        {
            // Arrange
            var store = new InMemoryStore();
            var service = new HistorialService(store);
            var user = "alumno1";
            var cuenta = store.Accounts.First(c => c.OwnerUsername == user);

            var movimientos = new []
            {
                new Movimiento { Fecha = DateTime.UtcNow, Tipo = "Tipo 1", Descripcion = "Desc 1", Monto = 100 },
                new Movimiento { Fecha = DateTime.UtcNow, Tipo = "Tipo 2", Descripcion = "Desc 2", Monto = 200 }
            };

            // Act
            var result = service.ExportarCsv(movimientos);

            // Assert
            Assert.True(result.data.Length > 0);
            Assert.EndsWith(".csv", result.fileName);
        }
    }
}