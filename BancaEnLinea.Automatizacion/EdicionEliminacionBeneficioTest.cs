using OpenQA.Selenium;

namespace BancaEnLinea.Automatizacion
{
    public class EdicionEliminacionBeneficioTest : BaseTest
    {
        [Test]
        public void EditarYEliminarBeneficiario()
        {
            // Login
            driver.Navigate().GoToUrl("https://localhost:61156/Account/Login");
            Thread.Sleep(2000);

            driver.FindElement(By.Name("username")).Clear();
            driver.FindElement(By.Name("username")).SendKeys("alumno1");

            driver.FindElement(By.Name("password")).Clear();
            driver.FindElement(By.Name("password")).SendKeys("P@ssw0rd!");

            driver.FindElement(By.CssSelector("button.btn.btn-primary.w-100")).Click();
            Thread.Sleep(2000);

            // Ir a Beneficiarios
            driver.FindElement(By.LinkText("Beneficiarios")).Click();
            Thread.Sleep(2000);

            // Agregar un beneficiario nuevo para luego editarlo y eliminarlo
            driver.FindElement(By.LinkText("Agregar")).Click();
            Thread.Sleep(1000);
            driver.FindElement(By.Name("alias")).SendKeys("ParaEditar");
            driver.FindElement(By.Name("banco")).SendKeys("Banco de Prueba");
            driver.FindElement(By.Name("numeroCuenta")).SendKeys("1122334455");
            driver.FindElement(By.CssSelector("button.btn.btn-primary")).Click();
            Thread.Sleep(2000);

            // FASE 1: EDITAR
            // Buscamos el botón de editar en la fila que contiene el alias "ParaEditar"
            var btnEditar = driver.FindElement(By.XPath("//tr[td[contains(text(), 'ParaEditar')]]//a[contains(text(), 'Editar')]"));
            btnEditar.Click();
            Thread.Sleep(2000);

            // Editamos el alias
            driver.FindElement(By.Name("alias")).Clear();
            driver.FindElement(By.Name("alias")).SendKeys("EditadoExitoso");
            driver.FindElement(By.CssSelector("button.btn.btn-primary")).Click();
            Thread.Sleep(2000);

            // Validamos que se editó
            var grilla = driver.FindElement(By.CssSelector("table")).Text;
            Assert.IsTrue(grilla.Contains("EditadoExitoso"), "El alias no se actualizó.");


            // FASE 2: ELIMINAR
            var btnEliminar = driver.FindElement(By.XPath("//tr[td[contains(text(), 'EditadoExitoso')]]//button[contains(text(), 'Eliminar')]"));
            btnEliminar.Click();
            Thread.Sleep(1000);

            // Aceptamos la alerta
            driver.SwitchTo().Alert().Accept();
            Thread.Sleep(2000);

            // Validamos que ya no aparece en la grilla
            grilla = driver.FindElement(By.CssSelector("table")).Text;
            Assert.IsFalse(grilla.Contains("EditadoExitoso"), "El beneficiario no se eliminó correctamente de la grilla.");
        }
    }
}