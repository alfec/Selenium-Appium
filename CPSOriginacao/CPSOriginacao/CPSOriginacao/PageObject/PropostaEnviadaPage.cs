using System;
using CPSOriginacao.Util;
using OpenQA.Selenium;
using OpenQA.Selenium.Appium.Android;

namespace CPSOriginacao.PageObject
{
    public class PropostaEnviadaPage
    {
        private AndroidDriver<AndroidElement> driver;
        MetodosGenericos acao = new MetodosGenericos();
        Espera aguarda = new Espera();

        public PropostaEnviadaPage(AndroidDriver<AndroidElement> driver)
        {
            this.driver = driver;
        }

        public AndroidElement MsgSucesso    => driver.FindElementByXPath("//*[@class='android.widget.TextView' and @text='Sucesso']");
        public AndroidElement MsgRecebida   => driver.FindElementByXPath("//*[@class='android.widget.TextView' and @text='Aguarde, iremos entrar em contato']");
        public AndroidElement ComandoVoltar => driver.FindElement(By.XPath("//android.widget.ImageButton and @bounds='[16,30][66,73]']"));
        public bool VerificaElemento(String msg, AndroidDriver<AndroidElement> driver)
        {
            var quebrarMsg = msg.Split(' ');
            return acao.VerificarTextoNaTela(quebrarMsg[0], driver);
        }

        public void AcionarComandoVoltar()
        {
            acao.ClicaUmaVez(ComandoVoltar);
        }
    }
}