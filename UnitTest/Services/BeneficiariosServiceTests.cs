using System;
using Xunit;
using BancaEnLinea.Models;
using BancaEnLinea.Services;
using System.Linq;

namespace UnitTest.Services
{
    public class BeneficiariosServiceTests
    {
        [Fact]
        public void Crear_FormatoCuentaInvalido_RetornaError()
        {
            // Arrange
            var store = new InMemoryStore();
            var service = new BeneficiariosService(store);

            // Act
            var result = service.Create("juan", "Alias", "Banco", "123"); 

            // Assert
            Assert.False(result.ok);
            Assert.Equal("Cuenta inválida", result.error);
        }

        [Fact]
        public void Eliminar_BeneficiarioNoExiste_NoAfectaLista()
        {
            // Arrange
            var store = new InMemoryStore();
            var service = new BeneficiariosService(store);
            var initialCount = store.Beneficiarios.Count;

            // Act
            var result = service.Delete("no-existe", "juan");

            // Assert
            Assert.False(result.ok);
            Assert.Equal("No encontrado", result.error);
            Assert.Equal(initialCount, store.Beneficiarios.Count);
        }
    }
}