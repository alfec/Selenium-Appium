using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Android;
using OpenQA.Selenium.Appium.Service;
using OpenQA.Selenium.Remote;
using System;

namespace CPSOriginacao.Util
{
    public class Configuracao
    {
        private AndroidDriver<AndroidElement> driver;

        //variavel criada para startar o appium server sem precisar abrir o appiumDesktop ou via linha de comando
        private AppiumLocalService server = null;

        public Configuracao(AndroidDriver<AndroidElement> driver)
        {
            this.driver = driver;
        }

        public AppiumOptions ConfigurarDispositivo()
        {
            ///<summary>
            ///Na versão mais atual do Appium, o DesiredCapabilities está "depreciado"
            ///e a novo funcionalidade que faz isso agora é o AppiumOptions
            /// </summary>
            AppiumOptions InformacaoDispositivo = new AppiumOptions();
            InformacaoDispositivo.AddAdditionalCapability("platformName", "Android");
            InformacaoDispositivo.AddAdditionalCapability("platformVersion", "9");
            InformacaoDispositivo.AddAdditionalCapability("deviceName", "TestAppium");
            InformacaoDispositivo.AddAdditionalCapability("appPackage", "com.cps.originacao.dev");
            InformacaoDispositivo.AddAdditionalCapability("appActivity", "md53a9fc6a18592882b9299cd29a7eddc60.SplashActivity");
            InformacaoDispositivo.AddAdditionalCapability("automationName", "UiAutomator2");
            return InformacaoDispositivo;

            ///<summary>
            ///Versão antiga do Metodo ConfigurarDipositivo DesiredCapabilities 
            /// </summary>
            /**
             * DesiredCapabilities capabilities = new DesiredCapabilities();
            capabilities.SetCapability("platformName", "Android");
            capabilities.SetCapability("platformVersion", "8");
            capabilities.SetCapability("deviceName", "TestAppium");
            capabilities.SetCapability("appPackage", "com.cps.originacao.dev");
            capabilities.SetCapability("appActivity", "md53a9fc6a18592882b9299cd29a7eddc60.SplashActivity");
            capabilities.SetCapability("automationName", "UiAutomator2");
            return capabilities;
            */
        }

        public AndroidDriver<AndroidElement> IniciarApp(AndroidDriver<AndroidElement> driver)
        {
            ///<summary>
            ///Primeiro: Cria uma instancia do servidor usando qualquer porta disponivel no momento e armazena na variavel
            ///Segundo:  Inicia o servidor Appium
            ///Terceiro: Criar as configurações do smartphone
            ///Quarto:   Atribui a variavel DRIVER as configurações feitas e retorna para a BasePage as configurações feitas
            /// </summary>
            server = new AppiumServiceBuilder().UsingAnyFreePort().Build();
            server.Start();
            //var InformacaoDispositivo = ConfigurarDispositivo();
            AppiumOptions InformacaoDispositivo = new AppiumOptions();
            InformacaoDispositivo.AddAdditionalCapability("platformName", "Android");
            InformacaoDispositivo.AddAdditionalCapability("platformVersion", "9");
            InformacaoDispositivo.AddAdditionalCapability("deviceName", "TestAppium");
            InformacaoDispositivo.AddAdditionalCapability("appPackage", "com.cps.originacao.dev");
            InformacaoDispositivo.AddAdditionalCapability("appActivity", "md53a9fc6a18592882b9299cd29a7eddc60.SplashActivity");
            InformacaoDispositivo.AddAdditionalCapability("automationName", "UiAutomator2");
            driver = new AndroidDriver<AndroidElement>(server, InformacaoDispositivo, TimeSpan.FromSeconds(120));
            return driver;
        }

        public void EncerraAppiumServer()
        {
            ///<summary> 
            ///"Mata" o servidor Appium
            ///</summary>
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
