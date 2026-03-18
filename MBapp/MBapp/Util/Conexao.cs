using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Android;
using OpenQA.Selenium.Appium.Service;
using System;

namespace MBapp.Util
{
    public class Configuracao
    {
        private AndroidDriver<AndroidElement> driver;

        private AppiumLocalService server = null;

        public Configuracao(AndroidDriver<AndroidElement> driver)
        {
            this.driver = driver;
        }

        public AndroidDriver<AndroidElement> IniciarApp(AndroidDriver<AndroidElement> driver)
        {
            server = new AppiumServiceBuilder().UsingAnyFreePort().Build();
            server.Start();
            AppiumOptions InformacaoDispositivo = new AppiumOptions();
            InformacaoDispositivo.AddAdditionalCapability("platformName", "Android");
            InformacaoDispositivo.AddAdditionalCapability("platformVersion", "9");
            InformacaoDispositivo.AddAdditionalCapability("deviceName", "TestAppium");
            InformacaoDispositivo.AddAdditionalCapability("appPackage", "com.mercantil");
            InformacaoDispositivo.AddAdditionalCapability("appActivity", "md5a4dd7148c9af1f4df1c1c43e5a471487.SplashScreen");
            InformacaoDispositivo.AddAdditionalCapability("automationName", "UiAutomator2");
            InformacaoDispositivo.AddAdditionalCapability("autoGrantPermissions", "true");
            driver = new AndroidDriver<AndroidElement>(server, InformacaoDispositivo, TimeSpan.FromSeconds(120));
            return driver;
        }

        public void EncerraAppiumServer()
        {
            try
            {
                if (server.IsRunning)
                {
                    server.Dispose();
                }
            }
            catch { }
        }

    }
}
