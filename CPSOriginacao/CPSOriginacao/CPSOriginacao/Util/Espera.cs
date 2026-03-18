using OpenQA.Selenium;
using OpenQA.Selenium.Appium.Android;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Text;

namespace CPSOriginacao.Util
{
    public class Espera
    {
        public void Aguarda(AndroidDriver<AndroidElement> driver, int tempo)
        {
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(tempo);
        }

    }
}
