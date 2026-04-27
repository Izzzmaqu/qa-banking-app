
using OpenQA.Selenium;

namespace BancaEnLinea.Automatizacion
{
    
    public class TransferenciaValidaTest : BaseTest
    {
        [Test]
        public void PruebaTransferencia()
        {
            driver.Navigate().GoToUrl("https://localhost:61156/Account/Login");

            Thread.Sleep(2000);


            driver.FindElement(By.Name("username")).Clear();
            driver.FindElement(By.Name("username")).SendKeys("alumno1");

            driver.FindElement(By.Name("password")).Clear();
            driver.FindElement(By.Name("password")).SendKeys("P@ssw0rd!");


            driver.FindElement(By.CssSelector("button.btn.btn-primary.w-100")).Click();

            Thread.Sleep(2000);

            var saldoAInicioStr = driver.FindElements(By.CssSelector(".card-text.fs-4"))[0].Text;
            var saldoBInicioStr = driver.FindElements(By.CssSelector(".card-text.fs-4"))[1].Text;

            double ParseSaldo(string text)
            {
                // Extraer solo los dígitos ignorando si el sistema usa comas, espacios o puntos
                string soloNumeros = new string(text.Where(char.IsDigit).ToArray());
                // Como BancaEnLinea formatea con ToString("N2"), siempre hay 2 decimales al final.
                // Así que si agarramos 50000000 y lo dividimos entre 100, nos da 500000 exactos.
                return double.Parse(soloNumeros) / 100;
            }
            // Parseamos los saldos iniciales
            double saldoAInicio = ParseSaldo(saldoAInicioStr);
            double saldoBInicio = ParseSaldo(saldoBInicioStr);

            double transferAmount = 20000;

            Thread.Sleep(2000);

            driver.FindElement(By.LinkText("Transferencias")).Click();

            Thread.Sleep(2000);
            // Seleccionamos la cuenta de origen y destino
            var selectOrigen = new OpenQA.Selenium.Support.UI.SelectElement(driver.FindElement(By.Name("cuentaOrigenId")));
            selectOrigen.SelectByIndex(0);
            // Para la cuenta destino, seleccionamos la otra cuenta (índice 1)
            var selectDestino = new OpenQA.Selenium.Support.UI.SelectElement(driver.FindElement(By.Name("cuentaDestinoId")));
            selectDestino.SelectByIndex(1);
            // Ingresamos el monto a transferir
            driver.FindElement(By.Name("monto")).Clear();
            driver.FindElement(By.Name("monto")).SendKeys("20000");

            Thread.Sleep(2000);
            // Realizamos la transferencia
            driver.FindElement(By.CssSelector(".btn.btn-primary")).Click();

            Thread.Sleep(2000);
            // Volvemos a la página principal para verificar los saldos actualizados
            driver.FindElement(By.LinkText("BancaEnLínea")).Click();

            Thread.Sleep(2000);
            // Obtenemos los saldos finales después de la transferencia
            var saldoAFinStr = driver.FindElements(By.CssSelector(".card-text.fs-4"))[0].Text;
            var saldoBFinStr = driver.FindElements(By.CssSelector(".card-text.fs-4"))[1].Text;
            // Parseamos los saldos finales
            double saldoAFin = ParseSaldo(saldoAFinStr);
            double saldoBFin = ParseSaldo(saldoBFinStr);
            
            Assert.AreEqual(saldoAInicio - transferAmount, saldoAFin);
            Assert.AreEqual(saldoBInicio + transferAmount, saldoBFin);
        }
    }
}
