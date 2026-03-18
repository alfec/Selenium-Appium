using CPSOriginacao.Util;
using OpenQA.Selenium;
using OpenQA.Selenium.Appium.Android;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;

namespace CPSOriginacao.PageObejct
{
    class FinalidadeCreditoPage
    {
        AndroidDriver<AndroidElement> driver;

        public FinalidadeCreditoPage(AndroidDriver<AndroidElement> driver)
        {
            this.driver = driver;
        }

        Espera aguardar = new Espera();
        MetodosGenericos acao = new MetodosGenericos();

        public AndroidElement FrameResidencial  => driver.FindElement(By.XPath("//android.widget.TextView[@text='Residencial']"));
        public AndroidElement FrameComercial    => driver.FindElement(By.XPath("//android.widget.TextView[@text='Comercial']"));
        public AndroidElement FrameTerreno      => driver.FindElement(By.XPath("//android.widget.TextView[@text='Terreno']"));
        public AndroidElement FrameConstrucao   => driver.FindElement(By.XPath("//android.widget.TextView[@text='Construção']"));
        public AndroidElement FrameMateriais    => driver.FindElement(By.XPath("//android.widget.TextView[@text='Materiais']"));
        public AndroidElement FrameGarantia     => driver.FindElement(By.XPath("//android.widget.TextView[@text='Garantia']"));
        public AndroidElement BtnProximo        => driver.FindElement(By.XPath("//android.widget.Button[@text='Próximo']"));
        public AndroidElement ValidarBotoes     => driver.FindElementByXPath("//*[@class='android.view.ViewGroup' and @bounds='[10,260][470,508]']");

        public void VerificaElemento(String msg, AndroidDriver<AndroidElement> driver)
        {
            acao.VerificarTextoNaTela(msg, driver);
        }

        public DadosLocalImovelPage NavegarPara(String Escolha)
        {
            if (Escolha == "Residencial")
            {
                return new DadosLocalImovelPage(driver);
            }
            else if (Escolha == "Comercial")
            {
                return new DadosLocalImovelPage(driver);
            }
            else if (Escolha == "Terreno")
            {
                return new DadosLocalImovelPage(driver);
            }
            else if (Escolha == "Construção")
            {
                return new DadosLocalImovelPage(driver);
            }
            else if (Escolha == "Materiais")
            {
                return new DadosLocalImovelPage(driver);
            }
            else if (Escolha == "Garantia")
            {
                return new DadosLocalImovelPage(driver);
            }
            return null;
        }

        public void EscolherOpcao(String Escolha)
        {
            Thread.Sleep(TimeSpan.FromSeconds(3));

            if (Escolha == "Residencial")
            {
                acao.ClicaUmaVez(FrameResidencial);
            }
            else if (Escolha == "Comercial")
            {
                acao.ClicaUmaVez(FrameComercial);
            }
            else if (Escolha == "Terreno")
            {
                acao.ClicaUmaVez(FrameTerreno);
            }
            else if (Escolha == "Construção")
            {
                acao.ClicaUmaVez(FrameConstrucao);

            }
            else if (Escolha == "Materiais")
            {
                acao.ClicaUmaVez(FrameMateriais);

            }
            else if (Escolha == "Garantia")
            {
                acao.ClicaUmaVez(FrameGarantia);
            }
        }

        public void AcionarProximo() => acao.ClicaUmaVez(BtnProximo);

    }
}
