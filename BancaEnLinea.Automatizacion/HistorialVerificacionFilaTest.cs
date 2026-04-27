
using OpenQA.Selenium;

namespace BancaEnLinea.Automatizacion
{
    public class HistorialVerificacionFilaTest : BaseTest
    {
        [Test]
        public void PruebaHistorial()
        {
            driver.Navigate().GoToUrl("https://localhost:61156/Account/Login");

            Thread.Sleep(2000);

            // Login
            driver.FindElement(By.Name("username")).Clear();
            driver.FindElement(By.Name("username")).SendKeys("alumno1");

            driver.FindElement(By.Name("password")).Clear();
            driver.FindElement(By.Name("password")).SendKeys("P@ssw0rd!");

            // Iniciamos sesión
            driver.FindElement(By.CssSelector("button.btn.btn-primary.w-100")).Click();

            Thread.Sleep(2000);
            // Vamos al historial
            driver.FindElement(By.LinkText("Historial")).Click();

            Thread.Sleep(2000);

            // Filtramos por tipo Transferencia
            var selectElement = driver.FindElement(By.Name("tipo"));
            var select = new OpenQA.Selenium.Support.UI.SelectElement(selectElement);
            select.SelectByText("Transferencia");
            driver.FindElement(By.CssSelector(".btn.btn-primary")).Click();

            Thread.Sleep(2000);
            // Verificamos que todas las filas contengan Transferencia
            var rows = driver.FindElements(By.CssSelector("table tbody tr"));
            foreach (var row in rows)
            {
                var textoFila = row.Text;
                Assert.IsTrue(textoFila.Contains("Transferencia"));
            }
        }
    }
}
