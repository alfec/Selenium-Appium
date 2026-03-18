using CPSOriginacao.Util;
using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Android;
using OpenQA.Selenium.Appium.MultiTouch;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Text;

namespace CPSOriginacao.Util
{
    class MetodosGenericos
    {
        private Espera espera = new Espera();

        private AndroidDriver<AndroidElement> driver;

        public void ClicaUmaVez(AndroidElement elemento)
        {
            elemento.Click();
        }

        public void ClicaDuasVezes(AndroidElement elemento, AndroidDriver<AndroidElement> driver)
        {
            new Actions(driver).DoubleClick(elemento).Perform();
        }

        public void PreencherCampo(AndroidElement campo, string texto)
        {
            campo.SendKeys(texto);
        }

        public void PreencherCampoComEnter(AndroidElement campo, string texto, AndroidDriver<AndroidElement> driver)
        {
            campo.Click();
            campo.SendKeys(texto);
            driver.HideKeyboard();
        }

        public bool VerificarTextoNaTela(string msg, AndroidDriver<AndroidElement> driver)
        {
            bool verificaTexto = driver.PageSource.Contains($"{msg}");
            return verificaTexto;
        }

        public void SelecionaListaTexto(AndroidElement campoLista, AndroidElement itemLista)
        {
            ClicaUmaVez(campoLista);
            espera.Aguarda(driver, 3);
            ClicaUmaVez(itemLista);
        }
    
        public void TocarEDeslisar(AndroidElement elemento, int CoordenadaX, int CoordenadaY)
        {
            //TODO
            TouchAction action = new TouchAction(driver);
            action.Press(elemento).MoveTo(10, 30).Perform();
        }
    
    }
}
