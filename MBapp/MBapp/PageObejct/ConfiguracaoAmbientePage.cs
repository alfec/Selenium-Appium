using OpenQA.Selenium.Appium.Android;
using System;
using System.Collections.Generic;
using System.Text;

namespace MBapp.PageObejct
{
    class ConfiguracaoAmbientePage
    {
        static AndroidDriver<AndroidElement> driver;

        public ConfiguracaoAmbientePage(AndroidDriver<AndroidElement> _driver)
        {
            driver = _driver;
        }

        public AndroidElement CampoUrl      => driver.FindElementByXPath("//*[@class='android.widget.EditText' and @content-desc = 'ServiceUrl_txt']");
        public AndroidElement BtnContinuar  => driver.FindElementByXPath("//*[@class='android.widget.Button' and @text = 'Continuar']");

        public DashBoardPage NavegarParaDashBoard(AndroidDriver<AndroidElement> driver)
        {
            BtnContinuar.Click();
            return new DashBoardPage(driver);
        }

        public void MudarAmbiente(string Url)
        {
            if (Url == "Dev")
            {
                CampoUrl.SendKeys("https://cdev.mercantil.com.br/mb.webapi.services.ibk/api/");
            }
            else if (Url == "Homolog")
            {
                CampoUrl.SendKeys("https://chomolog.mercantil.com.br/mb.webapi.services.ibk/api/");
            }
        }


    }
}
