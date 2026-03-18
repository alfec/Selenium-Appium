using System;
using System.Collections.Generic;
using System.Text;
using MBapp.Util;
using OpenQA.Selenium.Appium.Android;

namespace MBapp.PageObejct
{
    class AberturaContasCpfPage
    {
        private AndroidDriver<AndroidElement> driver;

        public AberturaContasCpfPage(AndroidDriver<AndroidElement> driver)
        {
            this.driver = driver;
        }

        AndroidElement CampoCpf => driver.FindElementByXPath("//*[@class='android.widget.EditText' and @text = 'Digite apenas os números.']");
        AndroidElement BtnContinuar => driver.FindElementByXPath("//*[@class='android.widget.Button' and @text = 'Continuar']");
        
        public void PreencherCpf()
        {
            CampoCpf.SendKeys(GerarRandom.GerarCpf());
        }

        public void AcionarContinuar() => BtnContinuar.Click();
    
        public AberturaContasInformacoesPage NavegarParaInformacoes()
        {
            CampoCpf.SendKeys(GerarRandom.GerarCpf()); //metodo para gerar um cpf valido aleaorio
            BtnContinuar.Click();
            return new AberturaContasInformacoesPage(driver);
        }
    
    
    }
}
