using CPSOriginacao.PageObejct;
using CPSOriginacao.Util;
using OpenQA.Selenium;
using OpenQA.Selenium.Appium.Android;
using System;
using System.Collections.Generic;
using System.Text;

/// <summary>
/// Formas alternativas de escrever o XPATH
/// XPath("//*[@class='android.widget.Button' and @bounds='[363,767][451,826]']"));
/// xpath("//android.widget.ScrollView[1]/android.widget.LinearLayout[1]/android.widget.LinearLayout[2]/android.widget.Button[1]"));
/// xpath("//*[@class='android.widget.FrameLayout' and @bounds='[418,564][780,885]']");
/// </summary>

namespace CPSOriginacao.PageObject
{
    class InfoInicialPage
    {
        AndroidDriver<AndroidElement> driver;
        MetodosGenericos acao = new MetodosGenericos();

        public InfoInicialPage(AndroidDriver<AndroidElement> driver)
        {
            this.driver = driver;
        }

        //ALTERNATIVA public AndroidElement x => driver.FindElement(By.XPath("//android.widget.Button[@text='Pular']"));
        public AndroidElement BtnPular                          => driver.FindElementByAndroidUIAutomator("new UiSelector().textContains(\"Pular\");");
        public AndroidElement BtnProximo                        => driver.FindElement(By.XPath("//*[@class='android.widget.Button' and @bounds='[363,767][451,826]']"));
        public AndroidElement FrameSimularFinanciamento         => driver.FindElementByAndroidUIAutomator("new UiSelector().textContains(\"Simular Financiamento Imobiliário\");");
        public AndroidElement FrameAcompanharAndamentoProposta  => driver.FindElementByAndroidUIAutomator("new UiSelector().textContains(\"Acompanhar andamento da proposta\");");
        
        public void AcionarBtnPular()
        {
            acao.ClicaUmaVez(BtnPular);
        }

        public void AcionarBtnProximo()
        {
            acao.ClicaUmaVez(BtnProximo);
        }

        public FinalidadeCreditoPage NavegarAteSimularFinanciamento(AndroidDriver<AndroidElement> driver)
        {
            acao.ClicaUmaVez(FrameSimularFinanciamento);
            return new FinalidadeCreditoPage(driver);
        }

        public LoginPage NavegarAteAcompanharProposta()
        {
            acao.ClicaUmaVez(BtnPular);

            acao.ClicaUmaVez(FrameAcompanharAndamentoProposta);

            return new LoginPage(driver);
        }

        public bool Verificacao(string MsgVerificador, AndroidDriver<AndroidElement> driver)
        {
            return acao.VerificarTextoNaTela(MsgVerificador, driver);
        }
    }
}
