using System;
using Xunit;
using BancaEnLinea.Models;
using BancaEnLinea.Services;
using System.Linq;

namespace UnitTest.Services
{
    public class TransferenciasServiceTests
    {
        [Fact]
        public void Ejecutar_MontoMayorSaldo_RetornaErrorFondosInsuficientes()
        {
            // Arrange
            var store = new InMemoryStore();
            var accountsService = new AccountsService(store);
            var service = new TransferenciasService(store, accountsService);
            
            var user = "alumno1";
            store.Accounts.Add(new Account { Id = "maria_acct", Name = "Cuenta C", Balance = 100m, OwnerUsername = user }); // Cuenta de origen o destino debe pertenecer al user
            var cuentaOrigen = store.Accounts.First(c => c.OwnerUsername == user);
            var cuentaDestino = store.Accounts.First(c => c.Id == "maria_acct");
            
            var monto = cuentaOrigen.Balance + 1000m;

            // Act
            var result = service.Ejecutar(user, cuentaOrigen.Id, cuentaDestino.Id, monto);

            // Assert
            Assert.False(result.ok);
            Assert.Equal("Fondos insuficientes", result.error);
        }

        [Fact]
        public void Ejecutar_LimiteDiarioExcedido_RetornaError()
        {
            // Arrange
            var store = new InMemoryStore();
            var accountsService = new AccountsService(store);
            var service = new TransferenciasService(store, accountsService);
            
            var user = "alumno1";
            store.Accounts.Add(new Account { Id = "maria_acct", Name = "Cuenta C", Balance = 100m, OwnerUsername = user });
            var cuentaOrigen = store.Accounts.First(c => c.OwnerUsername == user);
            var cuentaDestino = store.Accounts.First(c => c.Id == "maria_acct");

            // No se puede modificar estático LimiteDiario así, lo crearemos directamente superando el valor
            var monto = store.LimiteDiario + 1m;
            cuentaOrigen.Balance = monto + 1000m;

            // Act
            var result = service.Ejecutar(user, cuentaOrigen.Id, cuentaDestino.Id, monto);

            // Assert
            Assert.False(result.ok);
            Assert.Equal("Límite diario excedido", result.error);
        }

        [Fact]
        public void Ejecutar_ActualizaSaldosCorrectamente()
        {
            // Arrange
            var store = new InMemoryStore();
            var accountsService = new AccountsService(store);
            var service = new TransferenciasService(store, accountsService);
            
            var user = "alumno1";
            store.Accounts.Add(new Account { Id = "maria_acct", Name = "Cuenta C", Balance = 100m, OwnerUsername = user });
            var cuentaOrigen = store.Accounts.First(c => c.OwnerUsername == user);
            var cuentaDestino = store.Accounts.First(c => c.Id == "maria_acct");
            
            var monto = 50m;
            cuentaOrigen.Balance = 200m;
            cuentaDestino.Balance = 100m;

            // Act
            var result = service.Ejecutar(user, cuentaOrigen.Id, cuentaDestino.Id, monto);

            // Assert
            Assert.True(result.ok);
            Assert.Equal(150m, cuentaOrigen.Balance);
            Assert.Equal(150m, cuentaDestino.Balance);
        }

        [Fact]
        public void Ejecutar_MontoCero_RetornaRechazo()
        {
            // Arrange
            var store = new InMemoryStore();
            var accountsService = new AccountsService(store);
            var service = new TransferenciasService(store, accountsService);
            
            var user = "alumno1";
            store.Accounts.Add(new Account { Id = "maria_acct", Name = "Cuenta C", Balance = 100m, OwnerUsername = user });
            var cuentaOrigen = store.Accounts.First(c => c.OwnerUsername == user);
            var cuentaDestino = store.Accounts.First(c => c.Id == "maria_acct");

            // Act
            var result = service.Ejecutar(user, cuentaOrigen.Id, cuentaDestino.Id, 0m);

            // Assert
            Assert.False(result.ok);
            Assert.Equal("Monto inválido", result.error);
        }
    }
}