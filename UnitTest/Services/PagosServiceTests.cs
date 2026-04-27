using System;
using Xunit;
using BancaEnLinea.Models;
using BancaEnLinea.Services;
using System.Linq;

namespace UnitTest.Services
{
    public class PagosServiceTests
    {
        [Fact]
        public void Pagar_PagoValido_GeneraComprobante()
        {
            // Arrange
            var store = new InMemoryStore();
            var accountsService = new AccountsService(store);
            var service = new PagosService(store, accountsService);
           
            var user = "alumno1";
            var cuenta = store.Accounts.First(c => c.OwnerUsername == user);
            cuenta.Balance = 1000m;
            var monto = 100m;
            var servicio = "Agua";
            var referencia = "12345";

            // Act
            var result = service.Pagar(user, cuenta.Id, servicio, referencia, monto);

            // Assert
            Assert.True(result.ok);
            Assert.NotNull(result.pago);
            Assert.Equal(servicio, result.pago.Servicio);
            Assert.Equal(referencia, result.pago.Referencia);
            Assert.Equal(monto, result.pago.Monto);
            Assert.NotNull(result.pago.Id);
        }
    }
}