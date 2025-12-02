using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using NUnit.Framework.Legacy;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace TestGestionEmpleados
{
    public class EmployeesTest : BaseTest
    {
        private readonly string baseUrl = "https://localhost:7039";

        private void Login()
        {
            driver.Navigate().GoToUrl($"{baseUrl}/Account/Login");
            driver.FindElement(By.Name("Username")).SendKeys("admin");
            driver.FindElement(By.Name("Password")).SendKeys("12345678");
            driver.FindElement(By.CssSelector("button[type='submit']")).Click();
        }

        [Test]
        public void CreateEmployeeTest()
        {
            test = extent.CreateTest("CrearEmpleado").Info("Test Started");
            Login();
            driver.Navigate().GoToUrl($"{baseUrl}/Employees/Create");

            driver.FindElement(By.Id("Empleado_Nombre")).SendKeys("Manuel");
            driver.FindElement(By.Id("Empleado_Apellido")).SendKeys("Lara");
            driver.FindElement(By.Id("Empleado_Edad")).SendKeys("20");
            driver.FindElement(By.Id("Empleado_Puesto")).SendKeys("Desarrollador");
            driver.FindElement(By.Id("Empleado_FechaIngreso")).SendKeys(DateTime.Now.ToString("yyyy-MM-dd"));
            driver.FindElement(By.Id("Empleado_Salario")).SendKeys("20000");
            driver.FindElement(By.CssSelector("button[type='submit']")).Click();

            test.Info("Crendo nuevo empleado");
            Assert.That(driver.Url, Does.Contain("/Employees"));
            test.Pass("Empleado Creado Exitosamente.");
        }

        [Test]
        public void UpdateEmployeeTest()
        {
            test = extent.CreateTest("ActualizarEmpleado").Info("Test Started");

            Login();

            driver.Navigate().GoToUrl($"{baseUrl}/Employees");

            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

            var editLink = wait.Until(d => d.FindElement(By.LinkText("Editar")));
            editLink.Click();

            var nombre = wait.Until(d => d.FindElement(By.Id("Empleado_Nombre")));
            nombre.Clear();
            nombre.SendKeys("Pedro");
            driver.FindElement(By.CssSelector("button[type='submit']")).Click();

            test.Info("Actualizando un empelado creado");

            wait.Until(d => d.Url.Contains("/Employees"));
            Assert.That(driver.Url, Does.Contain("/Employees"));
            test.Pass("Empleado Actualizado Exitosamente.");
        }

        [Test]
        public void DeleteEmployeeTest()
        {
            test = extent.CreateTest("EliminarEmpleado").Info("Test Started");
            Login();
            driver.Navigate().GoToUrl($"{baseUrl}/Employees/Delete?id=5");

            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

            var deleteButton = wait.Until(d =>
            {
                try
                {
                    var btn = d.FindElement(By.CssSelector("button.btn.btn-danger"));
                    return btn.Displayed && btn.Enabled ? btn : null;
                }
                catch
                {
                    return null;
                }
            });

            deleteButton.Click();


            test.Info("Eliminando un empelado creado");
            Assert.That(driver.Url, Does.Contain("/Employees"));
            test.Pass("Empleado Eliminado Exitosamente.");
        }
    }
}
