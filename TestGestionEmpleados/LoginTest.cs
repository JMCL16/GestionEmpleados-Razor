using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using NUnit.Framework.Legacy;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using Xunit;

namespace TestGestionEmpleados
{
    public class LoginTest : BaseTest
    {
        private readonly string baseUrl = "https://localhost:7039";
        
        [Test]
        public void LoginCorrecto()
        {
            test = extent.CreateTest("LoginCorrecto").Info("Test Started");

            driver.Navigate().GoToUrl($"{baseUrl}/Account/Login");
            driver.FindElement(By.Name("Username")).SendKeys("admin");
            driver.FindElement(By.Name("Password")).SendKeys("12345678");
            driver.FindElement(By.CssSelector("button[type='submit']")).Click();

            test.Info("Ingresando credenciales correctas");

            Assert.That(driver.Url, Does.Contain("/Employees"));
            test.Pass("Login exitoso, redirigido a la página de inicio");

        }

        [Test]
        public void LoginIncorrecto()
        {
            test = extent.CreateTest("LoginIncorrecto").Info("Test Started");
            driver.Navigate().GoToUrl($"{baseUrl}/Account/Login");
            driver.FindElement(By.Name("Username")).SendKeys("usuario_incorrecto");
            driver.FindElement(By.Name("Password")).SendKeys("incorrecto");
            driver.FindElement(By.CssSelector("button[type='submit']")).Click();

            test.Info("Ingresando credenciales incorrectas");
            Assert.That(driver.Url, Does.Contain("/Login"));
            test.Pass("Login fallido, permaneciendo en la página de login");
        }

        public void LoginCamposVacios()
        {
            test = extent.CreateTest("LoginCamposVacios").Info("Test Started");
            driver.Navigate().GoToUrl($"{baseUrl}/Account/Login");
            driver.FindElement(By.CssSelector("button[type='submit']")).Click();
            test.Info("Intentando login con campos vacíos");
            Assert.That(driver.Url, Does.Contain("/Login"));
            test.Pass("Necesita completar los campos para iniciar sesión");
        }

    }
}
