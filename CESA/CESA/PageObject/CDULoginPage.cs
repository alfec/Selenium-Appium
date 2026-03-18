using System;
using System.Threading;
using CESA.Util;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;

namespace CESA.PageObject
{

    class CDULoginPage : MetodosGenericos
    {
        public IWebDriver driver;

        public CDULoginPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        public IWebElement CampoLogin           => driver.FindElement(By.Id("input-login"));
        public IWebElement CampoSenha           => driver.FindElement(By.Id("input-senha"));
        public IWebElement BotaoEntrar          => driver.FindElement(By.CssSelector(".MuiButtonBase-root"));
        public IWebElement LinkEsqueciSenha     => driver.FindElement(By.XPath("//*[@id='root']/div/div/div/div[2]/span/button"));
        public IWebElement CampoCPF             => driver.FindElement(By.Id("input-reset"));
        public IWebElement BotaoEnviar          => driver.FindElement(By.CssSelector(".MuiButton-root"));
        public IWebElement ContaUsuario         => driver.FindElement(By.XPath("/html/body/div[1]/div[1]/header/div/div[2]/button/span[1]"));
        public IWebElement UsuarioLogado        => driver.FindElement(By.CssSelector("li.Mui-disabled:nth-child(1)"));
        public IWebElement MsgTrocarSenha       => driver.FindElement(By.XPath("/html/body/div[2]/div/div/div/div[1]"));

        [Description("Fluxo Login")]
        public void LogarUserBranco(string senha)
        {
            //exibir a MSG002
            PreencherCampo(CampoSenha, senha);
            ClicaUmaVez(BotaoEntrar);
        }

        public void LogarSenhaBranco(string usuario)
        {
            //exibir a MSG002 
            PreencherCampo(CampoLogin, usuario);
            ClicaUmaVez(BotaoEntrar);
        }

        public void LogarUserIncorreto(string usuario, string senha)
        {
            //exibir a MSG006
            PreencherCampo(CampoLogin, usuario);
            PreencherCampo(CampoSenha, senha);
            ClicaUmaVez(BotaoEntrar);
        }

        public void LogarSenhaIncorreta(string usuario, string senha)
        {
            //exibir a MSG006 
            PreencherCampo(CampoLogin, usuario);
            PreencherCampo(CampoSenha, senha);
            ClicaUmaVez(BotaoEntrar);
        }

        public void LoginSucesso(string usuario, string senha)
        {
            PreencherCampo(CampoLogin, usuario);
            PreencherCampo(CampoSenha, senha);
            ClicaUmaVez(BotaoEntrar);
        }

        [Description("Fluxo Esqueci senha")]
        public void EsqueciSenha()
        {
            ClicaUmaVez(LinkEsqueciSenha);
        }

        public void EsqueciSenhaCPFBranco()
        {
            //exibir a MSG006
            ClicaUmaVez(LinkEsqueciSenha);
            ClicaUmaVez(BotaoEnviar);
        }

        public void EsqueciSenhaCPFMenor(string cpf)
        {
            PreencherCampo(CampoCPF, cpf);
            ClicaUmaVez(BotaoEnviar);
        }

        public void EsqueciSenhaCPFNumeroSequencial(string cpf)
        {
            //não dever permitir cpfs do tipo 1111111111
            PreencherCampo(CampoCPF, cpf);
            ClicaUmaVez(BotaoEnviar);
            Aguarda(driver, 5);
        }

        public void EsqueciSenhaTrocarSenha(string cpf)
        {
            PreencherCampo(CampoCPF, cpf);
            ClicaUmaVez(BotaoEnviar);
        }

        public bool Verificacao(string MsgVerificador)
        {
            ClicaUmaVez(ContaUsuario);
            return VerificarTextoTela(UsuarioLogado, MsgVerificador);
        }
    }
}
