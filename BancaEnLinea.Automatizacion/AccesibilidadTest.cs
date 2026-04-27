using OpenQA.Selenium;

namespace BancaEnLinea.Automatizacion
{
    public class AccesibilidadTest : BaseTest
    {
        [Test]
        public void PruebaAccesibilidadBasic()
        {
            driver.Navigate().GoToUrl("https://localhost:61156/Account/Login");
            Thread.Sleep(2000);
            // Login
            var userField = driver.FindElement(By.Name("username"));
            userField.Clear();
            userField.SendKeys("alumno1");

            var passField = driver.FindElement(By.Name("password"));
            passField.Clear();
            passField.SendKeys("P@ssw0rd!");
            // Iniciamos sesión
            driver.FindElement(By.CssSelector("button.btn.btn-primary.w-100")).Click();
            Thread.Sleep(2000);
            // Ir a Beneficiarios
            driver.FindElement(By.LinkText("Beneficiarios")).Click();
            Thread.Sleep(2000);
            // Agregar un beneficiario nuevo 
            driver.FindElement(By.LinkText("Agregar")).Click();
            Thread.Sleep(2000);

            var aliasInput = driver.FindElement(By.Name("alias"));
            aliasInput.Click();
            // Verificamos el orden de tabulación
            var currentElement = driver.SwitchTo().ActiveElement();
            Assert.AreEqual("alias", currentElement.GetAttribute("name"));
            
            currentElement.SendKeys(Keys.Tab);
            currentElement = driver.SwitchTo().ActiveElement();
            Assert.AreEqual("banco", currentElement.GetAttribute("name"));
            
            currentElement.SendKeys(Keys.Tab);
            currentElement = driver.SwitchTo().ActiveElement();
            Assert.AreEqual("numeroCuenta", currentElement.GetAttribute("name"));
            
            currentElement.SendKeys(Keys.Tab);
            currentElement = driver.SwitchTo().ActiveElement();
            Assert.AreEqual("button", currentElement.TagName.ToLower());
            
            var labels = driver.FindElements(By.TagName("label"));
            Assert.IsTrue(labels.Count > 0);
        }
    }
}