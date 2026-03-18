using System;
using System.Threading;
using CPSOriginacao.Util;
using OpenQA.Selenium;
using OpenQA.Selenium.Appium.Android;
using OpenQA.Selenium.Appium.MultiTouch;
using OpenQA.Selenium.Support.UI;

namespace CPSOriginacao.PageObject
{
    public class ResultadoSimulacaoPage
    {
        private AndroidDriver<AndroidElement> driver;
        MetodosGenericos acao = new MetodosGenericos();
        Espera aguardar = new Espera();

        public ResultadoSimulacaoPage(AndroidDriver<AndroidElement> driver)
        {
            this.driver = driver;
        }

        //Mapeamento da lista de produtos disponiveis na tela CONFIRA O SEU RESULTADO
        public AndroidElement ListaProduto          => driver.FindElementByXPath("/hierarchy/android.widget.FrameLayout/android.widget.LinearLayout/android.widget.FrameLayout" +
                                                        "/android.widget.FrameLayout/android.widget.FrameLayout/android.widget.RelativeLayout/android.view.ViewGroup/android.view.ViewGroup" +
                                                        "/android.view.ViewGroup[2]/android.view.ViewGroup/android.view.ViewGroup/android.widget.ScrollView/android.view.ViewGroup" +
                                                        "/android.view.ViewGroup/android.widget.ScrollView/android.view.ViewGroup/android.view.ViewGroup/android.view.ViewGroup[1]" +
                                                        "/android.widget.FrameLayout/android.view.ViewGroup");        
        public AndroidElement VerTodasPrestacoes    => driver.FindElementByXPath("//*[@class='android.widget.TextView' and @text='Ver todas as prestações']");
        public AndroidElement SimulacaoCompleta     => driver.FindElementByXPath("//*[@class='android.widget.TextView' and @text='Simulação completa']");
        public AndroidElement AlterarSimulacao      => driver.FindElementByXPath("//*[@class='android.widget.TextView' and @text='Alterar simulação']");
        public AndroidElement BtnEnviarProposta     => driver.FindElementByXPath("//android.widget.Button[@text='Enviar proposta']");
        public AndroidElement TituloDaTela          => driver.FindElementByXPath("//*[@class='android.widget.TextView' and @text='Confira o seu resultado']");
        public AndroidElement UltimaParcela          => driver.FindElementByXPath("//*[@class='android.widget.TextView' and @text='Última parcela:']");


        public void AcionarVerTodasPrestacoes() => acao.ClicaUmaVez(VerTodasPrestacoes);
        public void AcionarSimulacaoCompleta()  => acao.ClicaUmaVez(SimulacaoCompleta);
        public void AcionarAlterarSimulacao()   => acao.ClicaUmaVez(AlterarSimulacao);
        public void AcionarBtnEnviarProposta()  => acao.ClicaUmaVez(BtnEnviarProposta);

        public void EscolherProdutoDentroDoSelect(String Produto)
        {
            acao.ClicaUmaVez(ListaProduto);
            acao.SelecionaListaTexto(ListaProduto, driver.FindElementByAndroidUIAutomator($"new UiSelector().textContains(\"{Produto}\");"));
        }

        public EnviarPropostaPage NavegarAteEnviarProposta(AndroidDriver<AndroidElement> driver)
        {
            TouchAction action = new TouchAction(driver);
            action.Press(260,1860).Perform();
            action.MoveTo(400, 310).Perform();
            AcionarBtnEnviarProposta();
            return new EnviarPropostaPage(driver);
        }

        public bool VerificaElemento(String msg, AndroidDriver<AndroidElement> driver)
        {
            return acao.VerificarTextoNaTela(msg, driver);
        }

    }
}
