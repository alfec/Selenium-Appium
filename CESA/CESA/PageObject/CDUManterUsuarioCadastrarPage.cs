using CESA.Util;
using OpenQA.Selenium;
using System;
using System.Threading;

namespace CESA.PageObject
{
    class CDUManterUsuarioCadastrarPage : MetodosGenericos
    {
        private IWebDriver driver;

        public CDUManterUsuarioCadastrarPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        public IWebElement CampoCPF         => driver.FindElement(By.Id("input-cadastro-cpf"));
        public IWebElement CampoNome        => driver.FindElement(By.Id("input-nome"));
        public IWebElement CampoTelefone    => driver.FindElement(By.Id("input-cadastro-telefone"));
        public IWebElement CampoEmail       => driver.FindElement(By.Id("input-cadastro-email"));
        public IWebElement CampoPerfil      => driver.FindElement(By.Id("input-cadastro-perfil"));
        public IWebElement CampoSituacao    => driver.FindElement(By.Id("input-cadastro-situacao"));
        public IWebElement CampoUsuario     => driver.FindElement(By.Id("input-cadastro-usuario"));
        public IWebElement CampoSenha       => driver.FindElement(By.Id("input-cadastro-senha"));
        public IWebElement CampoEmpresa     => driver.FindElement(By.CssSelector("#react-select-4-input"));
        public IWebElement BtnAdicionar     => driver.FindElement(By.CssSelector(".MuiButton-outlinedPrimary"));
        public IWebElement BtnSalvar        => driver.FindElement(By.CssSelector(".MuiButton-contained"));
        public IWebElement BtnCancelar      => driver.FindElement(By.CssSelector("div.MuiGrid-root:nth-child(14) > button:nth-child(2)"));

        public CDUManterUsuarioPesquisarPage AcionarBtnSalvar()
        {
            ClicaUmaVez(BtnSalvar);
            return new CDUManterUsuarioPesquisarPage(driver);
        }

        public void PreencherCpf(string Cpf)
        {
            PreencherCampo(CampoCPF, Cpf);
        }
        
        public void PreencherNome(string Nome)
        {
            PreencherCampo(CampoNome, Nome);
        }
        
        public void PreencherTelefone(string Telefone)
        {
            PreencherCampo(CampoTelefone, Telefone);
        }
        
        public void PreencherEmail(string Email)
        {
            PreencherCampo(CampoEmail, Email);
        }
        
        public void EscolherPerfil(string Perfil)
        {
            PreencherCampoComEnter(CampoPerfil, Perfil);
        }
        
        public void EscolherSituacao(string Situacao)
        {
            PreencherCampoComEnter(CampoSituacao, Situacao);
        }
        
        public void PreencherUsuario(string Usuario)
        {
            PreencherCampo(CampoUsuario, Usuario);
        }
        
        public void PreencherSenha(string Senha)
        {
            PreencherCampo(CampoSenha, Senha);
        }
        
        public void AcionarBtnAdicionar()
        {
            ClicaUmaVez(BtnAdicionar);
        }
        
        public void PreencherCampoEmpresa(string Empresa)
        {
            driver.FindElement(By.CssSelector("#root > div.MuiContainer-root.jss285.MuiContainer-maxWidthMd > div > div:nth-child(2) " +
                    "> div > div > div.MuiGrid-root.MuiGrid-container.MuiGrid-item.MuiGrid-grid-xs-12 > div.MuiGrid-root.jss492.MuiGrid-" +
                    "item.MuiGrid-grid-xs-12 > div > div > div.css-1wy0on6 > div > svg")).Click();
            CampoEmpresa.SendKeys(Empresa);
            CampoEmpresa.SendKeys(Keys.Space);
            CampoEmpresa.SendKeys(Keys.Backspace);            
            Thread.Sleep(2000);
            CampoEmpresa.SendKeys(Keys.Enter);
        }

    }
}
