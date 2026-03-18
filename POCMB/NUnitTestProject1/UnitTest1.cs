using NUnit.Framework;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Android;
using OpenQA.Selenium;
using System;
using OpenQA.Selenium.Remote;

namespace Tests
{

    [TestFixture]
    public class Tests
    {
        private static AndroidDriver<AndroidElement> driver;


        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            
        }

        [SetUp]
        public void Setup()
        {
            var test = new Uri("http://127.0.0.1:4723/wd/hub");
            DesiredCapabilities capabilities = new DesiredCapabilities();
            capabilities.SetCapability("platformName", "Android");
            capabilities.SetCapability("platformVersion", "9");
            capabilities.SetCapability("deviceName", "TestAppium");
            capabilities.SetCapability("appPackage", "MB.AberturaContas.Mobile");
            capabilities.SetCapability("appActivity", "md572b033684eadc3f36875d99e6a80acd4.MainActivity");
            capabilities.SetCapability("automationName", "UiAutomator2");
            //driver = new AndroidDriver<AndroidElement>(new Uri("http://127.0.0.1:4723/wd/hub"), capabilities);
            driver = new AndroidDriver<AndroidElement>(test, capabilities);
            driver.Manage().Timeouts();

        }

        [Test]
        public void Test1()
        {
            Assert.Pass();
        }

        [OneTimeTearDown]
        public void OnetimeTearDown()
        {

        }

        [TearDown]
        public void TearDown()
        {

        }
    }

}