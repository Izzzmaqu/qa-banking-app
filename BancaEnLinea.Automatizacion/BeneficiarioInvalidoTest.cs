using OpenQA.Selenium;
using NUnit.Framework;
using System.Threading;

namespace BancaEnLinea.Automatizacion
{
    public class BeneficiarioInvalidoTest : BaseTest
    {
        [Test]
        public void BeneficiarioInvalidoPrueba()
        {
            // Paso 1: Login
            driver.Navigate().GoToUrl("https://localhost:61156/Account/Login");
            Thread.Sleep(2000);

            driver.FindElement(By.Name("username")).Clear();
            driver.FindElement(By.Name("username")).SendKeys("alumno1");

            driver.FindElement(By.Name("password")).Clear();
            driver.FindElement(By.Name("password")).SendKeys("P@ssw0rd!");

            driver.FindElement(By.CssSelector("button.btn.btn-primary.w-100")).Click();
            Thread.Sleep(2000);

            // Paso 2: Ir a Beneficiarios
            driver.FindElement(By.LinkText("Beneficiarios")).Click();
            Thread.Sleep(1000);

            driver.FindElement(By.LinkText("Agregar")).Click();
            Thread.Sleep(1000);

            // Paso 3: Completar formulario con cuenta inválida
            driver.FindElement(By.Name("alias")).SendKeys("Invalida");
            driver.FindElement(By.Name("banco")).SendKeys("Banco Nacional");
            driver.FindElement(By.Name("numeroCuenta")).SendKeys("A12"); // formato incorrecto
            driver.FindElement(By.CssSelector("button.btn.btn-primary")).Click();
            Thread.Sleep(2000);

            // Paso 4: Validar mensaje de error
            var validacion = driver.FindElement(By.CssSelector(".alert.alert-danger")).Text;
            Assert.IsTrue(validacion.Contains("Cuenta inválida"));
        }
    }
}
