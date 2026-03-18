using CPSOriginacao.Util;
using OpenQA.Selenium;
using OpenQA.Selenium.Appium.Android;
using OpenQA.Selenium.Appium.MultiTouch;
using OpenQA.Selenium.Interactions;
using System;
using System.Collections.Generic;
using System.Text;

namespace CPSOriginacao.PageObject
{
    public class ValorDesejadoFinancioamentoPage
    {
        static AndroidDriver<AndroidElement> driver;
        MetodosGenericos acao = new MetodosGenericos();

        public ValorDesejadoFinancioamentoPage(AndroidDriver<AndroidElement> _driver)
        {
            driver = _driver;
        }
        
        public AndroidElement CampoValorImovel      => driver.FindElement(By.XPath("//android.view.ViewGroup[1]/android.widget.FrameLayout/android.view.ViewGroup/android.widget.EditText"));
        public AndroidElement CampoValorFinanciar   => driver.FindElement(By.XPath("//android.view.ViewGroup[2]/android.widget.FrameLayout/android.view.ViewGroup/android.widget.EditText"));
        public AndroidElement CampoDigitarPrazo     => driver.FindElement(By.XPath("//android.widget.EditText[@text='1']"));
        public AndroidElement BtnSimular            => driver.FindElement(By.XPath("//android.widget.Button[@text='Simular']"));
        public AndroidElement SliderBarMeses        => driver.FindElement(By.XPath("//android.widget.SeekBar[@text='Simular']"));
        
        public void PreencherValorDoImovel(string valor)
        {
            acao.PreencherCampoComEnter(CampoValorImovel, valor, driver);
        }

        public void PreencherValorFinanciar(string financiar)
        {
            acao.PreencherCampoComEnter(CampoValorFinanciar, financiar, driver);
        }

        public void EscolherPrazoEmMeses(string prazo)
        {
            TouchAction action = new TouchAction(driver);
            action.LongPress(CampoDigitarPrazo).Perform();
            CampoDigitarPrazo.SendKeys(prazo);
            driver.HideKeyboard();
        }

        public void AcionarBotaoSimular() => acao.ClicaUmaVez(BtnSimular);

        public ResultadoSimulacaoPage NavegarAteResultadoSimulacao(AndroidDriver<AndroidElement> driver)
        {
            AcionarBotaoSimular();
            return new ResultadoSimulacaoPage(driver);
        }

        public void EscolherPrazoEmMesesPeloSlider()
        {
            //TODO
        }

        public ResultadoSimulacaoPage PreencherTodosCampos(AndroidDriver<AndroidElement> driver)
        {
            acao.PreencherCampoComEnter(CampoValorImovel, "250.000,00", driver);
            acao.PreencherCampoComEnter(CampoValorFinanciar, "50.000,00", driver);
            driver.HideKeyboard();
            TouchAction action = new TouchAction(driver);
            action.LongPress(CampoDigitarPrazo).Perform();
            CampoDigitarPrazo.SendKeys("48");
            driver.HideKeyboard();
            AcionarBotaoSimular();
            return new ResultadoSimulacaoPage(driver);
        }
    }
}
