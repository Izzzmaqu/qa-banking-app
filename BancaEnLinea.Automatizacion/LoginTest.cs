using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace BancaEnLinea.Automatizacion
{
    public class LoginTest : BaseTest
    {
        [Test]
        public void Login_Valido_MuestraUsuarioEnDashboard()
        {
            driver.Navigate().GoToUrl("https://localhost:61156/Account/Login");

            Thread.Sleep(2000);


            driver.FindElement(By.Name("username")).Clear();
            driver.FindElement(By.Name("username")).SendKeys("alumno1");

            driver.FindElement(By.Name("password")).Clear();
            driver.FindElement(By.Name("password")).SendKeys("P@ssw0rd!");


            driver.FindElement(By.CssSelector("button.btn.btn-primary.w-100")).Click();

            Thread.Sleep(2000);

            

            var mensaje = driver.FindElement(By.CssSelector("div.text-muted")).Text;

            Assert.IsTrue(mensaje.Contains ("Alumno Demo"));

        }
    }
}