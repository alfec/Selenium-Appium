using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using OpenQA.Selenium.Appium.Android;

namespace MBapp.PageObejct
{
    class DashBoardPage
    {
        private AndroidDriver<AndroidElement> driver;

        public DashBoardPage(AndroidDriver<AndroidElement> driver)
        {
            this.driver = driver;
        }

        AndroidElement FrameAbrirConta      => driver.FindElementByXPath("//*[@class='android.widget.TextView' and @text = 'Não é correntista? Abra sua conta']");
        AndroidElement FrameAtendimento     => driver.FindElementByXPath("//*[@class='android.widget.TextView' and @text='Atendimento']");
        AndroidElement FrameConsultaPagInss => driver.FindElementByXPath("//*[@class='android.widget.TextView' and @text='Consulta de Pagamento do INSS']");
        AndroidElement FrameHomeBroker      => driver.FindElementByXPath("//*[@class='android.widget.TextView' and @text='Home Broker']");
        AndroidElement BtnEntendi           => driver.FindElementByXPath("//*[@class='android.widget.Button' and @text = 'Entendi']");
        
        public AberturaContasCpfPage NavegarParaAbrirConta(AndroidDriver<AndroidElement> driver)
        {
            Thread.Sleep(TimeSpan.FromSeconds(3));
            FrameAbrirConta.Click();
            Thread.Sleep(TimeSpan.FromSeconds(5));
            BtnEntendi.Click();
            return new AberturaContasCpfPage(driver);
        }


    }
}
