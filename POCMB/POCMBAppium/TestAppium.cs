using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Android;
using OpenQA.Selenium.Remote;
using OpenQA.Selenium;
using NUnit.Framework;

namespace POCMBAppium
{
    [TestClass]
    public class UnitTest1
    {
        private static AndroidDriver<AppiumWebElement> driver;

        [TestInitialize]
        public void Iniciar()
        {
            DesiredCapabilities capabilities = new DesiredCapabilities();
            capabilities.SetCapability("platformName", "Android");
            capabilities.SetCapability("platformVersion", "9");
            capabilities.SetCapability("deviceName", "TestAppium");
            capabilities.SetCapability("appPackage", "MB.AberturaContas.Mobile");
            capabilities.SetCapability("appActivity", "md572b033684eadc3f36875d99e6a80acd4.MainActivity");
            capabilities.SetCapability("automationName", "UiAutomator2");
            //driver = new AndroidDriver<AndroidElement>(new Uri("http://127.0.0.1:4723/wd/hub"), capabilities);
            driver = new AndroidDriver<AppiumWebElement>(new Uri("http://127.0.0.1:4723/wd/hub"), capabilities);
            driver.Manage().Timeouts();
        }

        [TestMethod]
        public void TestMethod1()
        {
            driver.StartActivity("MB.AberturaContas.Mobile", "md572b033684eadc3f36875d99e6a80acd4.MainActivity");
            Assert.AreEqual(driver.CurrentActivity, "md572b033684eadc3f36875d99e6a80acd4.MainActivity");
        }

        [TestMethod]
        public void AbrirConta()
        {
            var abrirConta = driver.FindElement(By.XPath("//android.widget.Button[@text='Abrir Conta']"));
            //var abrirConta = driver.FindElementByAndroidUIAutomator("text(\"Abrir Conta\")");
            abrirConta.Click();
            Assert.IsTrue(driver.PageSource.Contains("CPF"));

        }

        [TestCleanup]
        public void Encerrar()
        {
            driver?.CloseApp();
            driver.Quit();
        }
    }
}

