using CPSOriginacao.Util;
using OpenQA.Selenium.Appium.Android;
using OpenQA.Selenium.Appium.MultiTouch;
using System;
using System.Threading;

namespace CPSOriginacao.PageObject
{
    public class EnviarPropostaPage
    {
        private AndroidDriver<AndroidElement> driver;
        MetodosGenericos acao = new MetodosGenericos();

        public EnviarPropostaPage(AndroidDriver<AndroidElement> driver)
        {
            this.driver = driver;
        }

        //public AndroidElement CampoNomeCompleto => driver.FindElementByAndroidUIAutomator("new UiSelector().textContains(\"Nome completo\");");
        //public AndroidElement CampoCPF => driver.FindElementByAndroidUIAutomator("new UiSelector().textContains(\"CPF\");");
        //public AndroidElement CampoEmail => driver.FindElementByAndroidUIAutomator("new UiSelector().textContains(\"E-mail\");");
        //public AndroidElement CampoSenha => driver.FindElementByAndroidUIAutomator("new UiSelector().textContains(\"Senha\");");
        //public AndroidElement CampoConfirmarSenha => driver.FindElementByAndroidUIAutomator("new UiSelector().textContains(\"Confirme a senha\");");
        //public AndroidElement CampoTelefone => driver.FindElementByAndroidUIAutomator("new UiSelector().textContains(\"Telefone:\");");
        //public AndroidElement SelectPrefereContatado => driver.FindElement(By.XPath("//android.widget.ImageView and and @bounds='[422,561][432,616]']"));
        //public AndroidElement SelectHorario => driver.FindElement(By.XPath("//android.widget.ImageView and and @bounds='[422,669][432,724]']"));
        //public AndroidElement BtnEnviar => driver.FindElementByAndroidUIAutomator("new UiSelector().textContains(\"Enviar\");");
        
        public AndroidElement CampoNomeCompleto         => driver.FindElementByXPath("//android.widget.EditText[@text='Nome completo']");
        public AndroidElement CampoCPF                  => driver.FindElementByXPath("//android.widget.EditText[@text='CPF']");
        public AndroidElement CampoEmail                => driver.FindElementByXPath("//android.widget.EditText[@text='E-mail']");
        public AndroidElement CampoSenha                => driver.FindElementByXPath("//*[@class='android.widget.EditText' and @text='Senha']");
        public AndroidElement CampoConfirmarSenha       => driver.FindElementByXPath("//android.widget.EditText[@text='Confirme a senha']");
        public AndroidElement CampoTelefone             => driver.FindElementByXPath("//android.widget.EditText[@text='Telefone:']");
        public AndroidElement SelectPrefereContatado    => driver.FindElementByXPath("//*[@class='android.widget.TextView' and @text='Telefone']");
        public AndroidElement SelectHorario             => driver.FindElementByXPath("//*[@class='android.widget.TextView' and @text='Selecione um horario:']");
        public AndroidElement BtnEnviar                 => driver.FindElementByXPath("//*[@class='android.widget.Button' and @text='Enviar']");
                                                                                     //android.widget.Button[@text='Próximo']    

        public void PreencherNomeCompleto(String Nome)
        {
            acao.PreencherCampoComEnter(CampoNomeCompleto, Nome, driver);
        }

        public void PreencherCPF(String Cpf)
        {
            acao.PreencherCampoComEnter(CampoCPF, Cpf, driver);
        }

        public void PreencherEmail(String Email)
        {
            acao.PreencherCampoComEnter(CampoEmail, Email, driver);
        }

        public void PreencherSenha(String Senha)
        {
            acao.PreencherCampoComEnter(CampoSenha, Senha, driver);
            acao.PreencherCampoComEnter(CampoConfirmarSenha, Senha, driver);
            TouchAction action = new TouchAction(driver);
            action.Press(27, 2255).Perform();
            action.MoveTo(27, 323).Perform();
        }

        public void PreencherTelefone(String Telefone)
        {
            acao.PreencherCampoComEnter(CampoTelefone, Telefone, driver);
        }

        public void AcionarEscolherPreferenciaContato(String FormaContato)
        {
            acao.ClicaUmaVez(SelectPrefereContatado);
            driver.FindElementByXPath("//*[@class='android.widget.TextView' and @text='Telefone']").Click();
        }

        public void EscolherHorario(String Horario)
        {
            acao.ClicaUmaVez(SelectHorario);
            driver.FindElementByXPath($"//*[@class='android.widget.TextView' and @text='{Horario}']").Click();
        }

        public void AcionarBtnEnviar()
        {
            acao.ClicaUmaVez(BtnEnviar);
            Thread.Sleep(TimeSpan.FromSeconds(3));
        }

        public void VerificaElemento(String msg, AndroidDriver<AndroidElement> driver)
        {
            acao.VerificarTextoNaTela(msg, driver);
        }

        public PropostaEnviadaPage EnviarPropostaResidencial(AndroidDriver<AndroidElement> driver)
        {
            Thread.Sleep(TimeSpan.FromSeconds(3));
            return new PropostaEnviadaPage(driver);
        }

        public PropostaEnviadaPage PreencherTodosCampos(AndroidDriver<AndroidElement> driver)
        {
            acao.PreencherCampo(CampoNomeCompleto, "Beatriz Lúcia Luiza Moraes");
            acao.PreencherCampo(CampoCPF, "397.693.336-89");
            acao.PreencherCampo(CampoEmail, "teste.mi@teste.com.br");
            acao.PreencherCampo(CampoSenha, "1234Abcd");
            acao.PreencherCampo(CampoConfirmarSenha, "1234Abcd");
            acao.PreencherCampo(CampoTelefone, "31999998877");
            AcionarEscolherPreferenciaContato("E-mail");
            acao.ClicaUmaVez(BtnEnviar);
            return new PropostaEnviadaPage(driver);
        }
    }
}