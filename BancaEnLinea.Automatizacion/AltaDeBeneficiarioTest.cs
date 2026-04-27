using NUnit.Framework;
using OpenQA.Selenium;
using System.Threading;

namespace BancaEnLinea.Automatizacion
{
    public class BeneficiariosTest : BaseTest
    {
        [Test]
        public void AltaBeneficiario_FlujoFeliz()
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

            // Paso 3: Completar formulario
            driver.FindElement(By.Name("alias")).SendKeys("Santiago");
            driver.FindElement(By.Name("banco")).SendKeys("Banco Nacional");
            driver.FindElement(By.Name("numeroCuenta")).SendKeys("1425689256");
            driver.FindElement(By.CssSelector("button.btn.btn-primary")).Click();

            Thread.Sleep(2000);

            // Paso 4: Validar en la grilla
            var primeraFila = driver.FindElement(By.CssSelector("table")).Text;
            Assert.IsTrue(primeraFila.Contains("Santiago"));
        }

    }
}
