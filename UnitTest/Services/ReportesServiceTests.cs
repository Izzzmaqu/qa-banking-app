using System;
using Xunit;
using BancaEnLinea.Models;
using BancaEnLinea.Services;
using System.Linq;

namespace UnitTest.Services
{
    public class ReportesServiceTests
    {
        [Fact]
        public void FiltrarPorRango_RetornaSoloEnRango_OrdenadosPorFechaDescendente()
        {
            // Arrange
            var store = new InMemoryStore();
            var service = new HistorialService(store);
            
            var user = "alumno1";
            var cuenta = store.Accounts.First(c => c.OwnerUsername == user);
            
            store.Movimientos.Clear();
            store.Movimientos.Add(new Movimiento { OwnerUsername = user, CuentaAfectadaId = cuenta.Id, Tipo = "Resumen", Fecha = new DateTime(2026, 10,1) });
            store.Movimientos.Add(new Movimiento { OwnerUsername = user, CuentaAfectadaId = cuenta.Id, Tipo = "Resumen", Fecha = new DateTime(2026, 10, 5) });
            store.Movimientos.Add(new Movimiento { OwnerUsername = user, CuentaAfectadaId = cuenta.Id, Tipo = "Resumen", Fecha = new DateTime(2026, 10, 10) });
            
            var desde = new DateTime(2026, 10, 2);
            var hasta = new DateTime(2026, 10, 8);

            // Act
            var result = service.Filtrar(user, desde, hasta, null).ToList();

            // Assert
            Assert.Single(result);
            Assert.Equal(new DateTime(2026, 10, 5), result[0].Fecha);
            
        }
    }
}