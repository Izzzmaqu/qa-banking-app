using OpenQA.Selenium;

namespace BancaEnLinea.Automatizacion
{
    public class ExportacionSimuladaTest : BaseTest
    {
        [Test]
        public void ExportarHistorialCSV()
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

            // Vamos al historial
            driver.FindElement(By.LinkText("Historial")).Click();
            Thread.Sleep(2000);

            // Encontramos el botón de exportación
            var linkExportar = driver.FindElement(By.LinkText("Exportar CSV"));
            var href = linkExportar.GetAttribute("href");

            Assert.IsNotNull(href, "El enlace de exportación no fue encontrado.");
            Assert.IsTrue(href.EndsWith("/Historial/Export"), "La ruta de exportación es incorrecta.");

            //le dara un click al link para iniciar descarga
            linkExportar.Click();
            Thread.Sleep(2000); 
            
            var handler = new HttpClientHandler { UseCookies = true };
            handler.CookieContainer = new System.Net.CookieContainer();
            foreach (var cookie in driver.Manage().Cookies.AllCookies)
            {
                handler.CookieContainer.Add(new Uri("https://localhost:61156"), new System.Net.Cookie(cookie.Name, cookie.Value));
            }
            // Realizamos la solicitud HTTP para descargar el archivo CSV
            using (var client = new HttpClient(handler))
            {
                // Verificamos que la respuesta sea exitosa y que el archivo tenga el nombre esperado
                var response = client.GetAsync(href).Result;
                Assert.IsTrue(response.IsSuccessStatusCode, "El archivo CSV no se pudo descargar (Error 500 o 404).");
                var headerName = response.Content.Headers.ContentDisposition?.FileNameStar ?? 
                                 response.Content.Headers.ContentDisposition?.FileName ?? "";

                // En el servidor el nombre se genera como "historial_YYYYMMDDHHmmss.csv"
                Assert.IsTrue(headerName.Contains("historial_") || response.Content.Headers.ContentType?.MediaType == "text/csv",
                    $"El archivo generado no tiene el nombre o el tipo CSV correcto. Recibido: {headerName} - {response.Content.Headers.ContentType?.MediaType}");
            }
        }
    }
}