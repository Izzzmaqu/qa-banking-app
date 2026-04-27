
using OpenQA.Selenium;

namespace BancaEnLinea.Automatizacion
{
    public class PagoServicioComprobanteTest : BaseTest
    {
        [Test]
        public void PagoComprobante()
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
            // Vamos a pagos
            driver.FindElement(By.LinkText("Pagos")).Click();

            Thread.Sleep(2000);
            // Llenamos el formulario de pago
            driver.FindElement(By.Name("cuentaOrigenId")).SendKeys("Cuenta A");
            
            driver.FindElement(By.Name("servicio")).SendKeys("Agua");

            driver.FindElement(By.Name("referencia")).SendKeys("Casa San Jose");

            driver.FindElement(By.Name("monto")).SendKeys("10 000");

            driver.FindElement(By.CssSelector(".btn.btn-primary")).Click();

            Thread.Sleep(2000);

            var comprobante = driver.FindElement(By.CssSelector("div.card-body")).Text;

            Assert.IsTrue(comprobante.Contains("ID de operación:"));
            Assert.IsTrue(comprobante.Contains("Fecha:"));
            Assert.IsTrue(comprobante.Contains("Detalle:"));
        }
    }
}
