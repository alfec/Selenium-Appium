using System;
using System.Collections.Generic;
using System.Text;
using OpenQA.Selenium.Appium.Android;

namespace CPSOriginacao.PageObject
{
    class LoginPage
    {
        //TODO
        private AndroidDriver<AndroidElement> driver;

        public LoginPage(AndroidDriver<AndroidElement> driver)
        {
            this.driver = driver;
        }
    }
}
