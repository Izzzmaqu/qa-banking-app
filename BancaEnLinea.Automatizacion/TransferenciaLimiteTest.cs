using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace BancaEnLinea.Automatizacion
{
    
    public class TransferenciaLimiteTest : BaseTest
    {
        [Test]
        public void LimiteTransferencia()
        {
            driver.Navigate().GoToUrl("https://localhost:61156/Account/Login");
            Thread.Sleep(2000);

            driver.FindElement(By.Name("username")).Clear();
            driver.FindElement(By.Name("username")).SendKeys("alumno1");

            driver.FindElement(By.Name("password")).Clear();
            driver.FindElement(By.Name("password")).SendKeys("P@ssw0rd!");

            driver.FindElement(By.CssSelector("button.btn.btn-primary.w-100")).Click();
            Thread.Sleep(2000);


            bool limiteExcedido = false;

            for (int i = 0; i < 4; i++) // Intentamos hasta 4 veces de 80,000
            {
                driver.FindElement(By.LinkText("Transferencias")).Click();
                Thread.Sleep(2000);

                var selectOrigen = new SelectElement(driver.FindElement(By.Name("cuentaOrigenId")));
                selectOrigen.SelectByIndex(0); // Cuenta A
                var selectDestino = new SelectElement(driver.FindElement(By.Name("cuentaDestinoId")));
                selectDestino.SelectByIndex(1); // Cuenta B
                // Intentamos transferir 80,000 cada vez
                driver.FindElement(By.Name("monto")).Clear();
                driver.FindElement(By.Name("monto")).SendKeys("80000");
                // Esperamos un momento antes de hacer clic para asegurarnos de que el sistema procese cada transferencia
                Thread.Sleep(1000);
                driver.FindElement(By.CssSelector(".btn.btn-primary")).Click();
                Thread.Sleep(2000);

                // Verificamos si en la pantalla existe la alerta de error
                var alertas = driver.FindElements(By.CssSelector(".alert-danger"));
                if (alertas.Count > 0 && alertas[0].Text.Contains("Límite diario excedido"))
                {
                    limiteExcedido = true;
                    break; 
                }
            }

            Assert.IsTrue(limiteExcedido, "Nunca se mostró el mensaje de 'Límite diario excedido' después de varias transacciones.");
        }
    }
}
