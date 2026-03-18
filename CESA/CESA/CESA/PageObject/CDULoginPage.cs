using System;
using System.Threading;
using CESA.Util;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;

namespace CESA.PageObject
{

    class CDULoginPage
    {
        public IWebDriver driver;
        MetodosGenericos campos = new MetodosGenericos();

        public CDULoginPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        public IWebElement CampoLogin => driver.FindElement(By.Id("input-login"));
        public IWebElement CampoSenha => driver.FindElement(By.Id("input-senha"));
        public IWebElement BotaoEntrar => driver.FindElement(By.CssSelector(".MuiButtonBase-root"));
        public IWebElement EsqueciSenha => driver.FindElement(By.XPath("//*[@id='root']/div/div/div/div[2]/span/button"));
        public IWebElement CampoCPF => driver.FindElement(By.Id("input-reset"));
        public IWebElement BotaoEnviar => driver.FindElement(By.CssSelector(".MuiButton-root"));
        public IWebElement ContaUsuario => driver.FindElement(By.XPath("/html/body/div[1]/div[1]/header/div/div[2]/button"));
        public IWebElement UsuarioLogado => driver.FindElement(By.XPath("/html/body/div[2]/div[3]/ul/li[1]"));
        public IWebElement MsgTrocarSenha => driver.FindElement(By.XPath("/html/body/div[2]/div/div/div/div[1]"));

        [Description("Fluxo Login")]
        public void LogarUserBranco(string senha)
        {
            //exibir a MSG002
            campos.PreencherCampo(CampoSenha, senha);
            campos.ClicaUmaVez(BotaoEntrar);
        }

        public void LogarSenhaBranco(string usuario)
        {
            //exibir a MSG002 
            campos.PreencherCampo(CampoLogin, usuario);
            campos.ClicaUmaVez(BotaoEntrar);
        }

        public void LogarUserIncorreto(string usuario, string senha)
        {
            //exibir a MSG006
            campos.PreencherCampo(CampoLogin, usuario);
            campos.PreencherCampo(CampoSenha, senha);
            campos.ClicaUmaVez(BotaoEntrar);
        }

        public void LogarSenhaIncorreta(string usuario, string senha)
        {
            //exibir a MSG006 
            campos.PreencherCampo(CampoLogin, usuario);
            campos.PreencherCampo(CampoSenha, senha);
            campos.ClicaUmaVez(BotaoEntrar);
        }

        public void LoginSucesso(string usuario, string senha)
        {
            campos.PreencherCampo(CampoLogin, usuario);
            campos.PreencherCampo(CampoSenha, senha);
            campos.ClicaUmaVez(BotaoEntrar);
        }

        [Description("Fluxo Esqueci senha")]
        public void EsqueciSenhaCPFBranco()
        {
            //exibir a MSG006
            campos.ClicaUmaVez(EsqueciSenha);
            campos.ClicaUmaVez(BotaoEnviar);
        }

        public void EsqueciSenhaCPFMenor(string cpf)
        {
            campos.PreencherCampo(CampoCPF, cpf);
            campos.ClicaUmaVez(BotaoEnviar);
        }

        public void EsqueciSenhaCPFNumeroSequencial(string cpf)
        {
            //não dever permitir cpfs do tipo 1111111111
            campos.PreencherCampo(CampoCPF, cpf);
            campos.ClicaUmaVez(BotaoEnviar);
            MetodosGenericos.Esperar(driver, 5);
        }

        public void EsqueciSenhaTrocarSenha(string cpf)
        {
            campos.PreencherCampo(CampoCPF, cpf);
            campos.ClicaUmaVez(BotaoEnviar);
        }

        public bool Verificacao(string MsgVerificador)
        {
            campos.ClicaUmaVez(ContaUsuario);
            return campos.VerificarTextoTela(UsuarioLogado, MsgVerificador);
        }
    }
}
