using OpenQA.Selenium;
using OpenQA.Selenium.Appium.Android;
using OpenQA.Selenium.Appium.MultiTouch;
using System;
using System.Threading;

namespace MBapp.PageObejct
{
    internal class AberturaContasInformacoesPage
    {
        private AndroidDriver<AndroidElement> driver;

        public AberturaContasInformacoesPage(AndroidDriver<AndroidElement> driver)
        {
            this.driver = driver;
        }

        public AndroidElement CampoCep => driver.FindElementByXPath("//*[@class='android.widget.EditText' and @content-desc = 'entry_460']");
        public AndroidElement CampoEmail => driver.FindElementByXPath("//*[@class='android.widget.EditText' and @content-desc = 'entry_007']");
        public AndroidElement CampoConfirmEmail => driver.FindElementByXPath("//*[@class='android.widget.EditText' and @content-desc = 'entry_008']");
        public AndroidElement CampoCelular => driver.FindElementByXPath("//*[@class='android.widget.EditText' and @content-desc = 'entry_009']");
        public AndroidElement CampoTelefone => driver.FindElementByXPath("//*[@class='android.widget.EditText' and @content-desc = 'entry_010']");
        public AndroidElement BtnContinuar => driver.FindElementByXPath("//*[@class='android.widget.Button' and @text = 'Continuar']");

        public AberturaContasCodCelPage PreencherDadosENavegarParaCodigoCelular(AndroidDriver<AndroidElement> driver)
        {
            Thread.Sleep(TimeSpan.FromSeconds(3));
            TouchAction action = new TouchAction(driver);
            CampoCep.SendKeys("31310250");
            CampoEmail.SendKeys("t@t.com");
            //Comandos utilizados para "burlar" a restrição que o campo Confirmar email tem
            CampoConfirmEmail.Click();
            driver.PressKeyCode(48);
            driver.PressKeyCode(77);
            driver.PressKeyCode(48);
            driver.PressKeyCode(56);
            driver.PressKeyCode(31);
            driver.PressKeyCode(43);
            driver.PressKeyCode(41);
            driver.HideKeyboard();
            CampoCelular.SendKeys("31999311568");
            action.Press(260, 1860).Perform();
            action.MoveTo(400, 310).Perform();
            action.Tap(400, 310).Perform();
            BtnContinuar.Click();

            return new AberturaContasCodCelPage(driver);
        }
        
        public void PreencherEConfirmarEmail(String Email)
        {
            CampoEmail.SendKeys(Email);
            CampoConfirmEmail.Click();
            driver.PressKeyCode(48);
            driver.PressKeyCode(77);
            driver.PressKeyCode(48);
            driver.PressKeyCode(56);
            driver.PressKeyCode(31);
            driver.PressKeyCode(43);
            driver.PressKeyCode(41);
            driver.HideKeyboard();
        }

        public void PreencherCampoCelular(String Celular)
        {
            CampoCelular.SendKeys(Celular);
        }

        public void PreencherCampoTelefone(String Telefone)
        {
            CampoTelefone.SendKeys(Telefone);
        }

        public void PreencherCampoCep(String Cep)
        {
            CampoCep.SendKeys(Cep);
        }

        public void AcionarContinuar() => BtnContinuar.Click();
    }
}