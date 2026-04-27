using System;
using Xunit;
using BancaEnLinea.Models;
using BancaEnLinea.Services;

namespace UnitTest.Services
{
    public class AuthServiceTests
    {
        [Fact]
        public void Login_Valido_RedireccionaDashboard()
        {
            
            var store = new InMemoryStore();
            var service = new AuthService(store);

            
            var result = service.Login("alumno1", "P@ssw0rd!");

            
            Assert.NotNull(result);
            Assert.Equal("alumno1", result.Username);
        }
    }
}