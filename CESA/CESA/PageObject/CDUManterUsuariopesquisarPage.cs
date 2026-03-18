using System;
using OpenQA.Selenium;
using CESA.Util;
using OpenQA.Selenium.Support.UI;

namespace CESA.PageObject
{
    class CDUManterUsuarioPesquisarPage : MetodosGenericos
    {
        public IWebDriver driver;
        public CDUManterUsuarioPesquisarPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        public IWebElement BtnUsuarioDashboard  => driver.FindElement(By.LinkText("/usuarios"));
        public IWebElement BtnNOVO              => driver.FindElement(By.XPath("/html/body/div[1]/div[2]/div/div[1]/div/button"));
        public IWebElement BtnPesquisar         => driver.FindElement(By.XPath("/html/body/div[1]/div[2]/div/div[2]/div/div/div[5]/button[1]"));
        public IWebElement BtnLimpar            => driver.FindElement(By.ClassName("MuiButtonBase-root.MuiButton-root.jss3.MuiButton-outlined"));
        public IWebElement CampoCpf             => driver.FindElement(By.Id("input-cpf"));
        public IWebElement CampoNome            => driver.FindElement(By.Id("input-nome"));
        public IWebElement SelectSituacao       => driver.FindElement(By.CssSelector("#input-situacao"));
        public IWebElement SelectEmpresa        => driver.FindElement(By.CssSelector("#input-empresa"));
        public IWebElement TabelaResultados     => driver.FindElement(By.XPath("/html/body/div[1]/div[2]/div/div[3]"));
        public IWebElement MsgUsuarioCriado     => driver.FindElement(By.XPath("/html/body/div[2]/div/div"));

        public void PesquisarPorCpf(string Cpf)
        {
            PreencherCampo(CampoCpf, Cpf);
            ClicaUmaVez(BtnPesquisar);
        }

        public void PesquisarPorNome(string Nome)
        {
            PreencherCampo(CampoNome, Nome);
            ClicaUmaVez(BtnPesquisar);
        }
        
        public void PesquisarPorSituação(string Situacao)
        {
            PreencherCampo(SelectSituacao, Situacao);
            SelectSituacao.SendKeys(Keys.Enter);
            ClicaUmaVez(BtnPesquisar);
        }
       
        public void PesquisarPorEmpresa(string Empresa)
        {
            SelectEmpresa.SendKeys(Empresa);
            SelectEmpresa.SendKeys(Keys.Enter);
            ClicaUmaVez(BtnPesquisar);
        }
        
        public void AcionarBtnNovo()
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            wait.Until(ExpectedConditions.ElementIsVisible(By.XPath("/html/body/div[1]/div[2]/div/div[1]/div/button")));
            ClicaUmaVez(BtnNOVO);
        }
        
        public bool LimparCamposPesquisa(string Cpf, string Nome, string Empresa, string Situacao)
        {
            string _Situacao = "Todos";//variavel criada para saber se após limpar os campos, a Situação voltou para o valor default (TODOS)

            PreencherCampo(CampoCpf, Cpf);
            PreencherCampo(CampoCpf, Nome);

            PreencherCampo(SelectSituacao, Situacao);
            SelectSituacao.SendKeys(Keys.Enter);

            PreencherCampo(SelectSituacao, Empresa);
            SelectSituacao.SendKeys(Keys.Enter);

            ClicaUmaVez(BtnLimpar);

            bool VerificarCpf = VerificarCampoNuloOuBranco(CampoCpf);
            bool VerificarNome = VerificarCampoNuloOuBranco(CampoNome);
            bool VerificarEmpresa = VerificarCampoNuloOuBranco(SelectEmpresa);
            bool VerificarSituacao = VerificarTextoTela(SelectSituacao, _Situacao);

            if(VerificarCpf == true && VerificarNome == true && VerificarEmpresa == true && VerificarSituacao == true)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool Verificacao(string TextoParaVerificar, string OqueVerificar)
        {

            if (OqueVerificar == "Tabela")
            {
                WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
                wait.Until(ExpectedConditions.TextToBePresentInElement(TabelaResultados, TextoParaVerificar));

                return VerificarTextoTela(TabelaResultados, TextoParaVerificar);
            }
            else if(OqueVerificar == "alert Usuario Criado")
            {
                WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
                wait.Until(ExpectedConditions.TextToBePresentInElement(MsgUsuarioCriado, TextoParaVerificar));

                return VerificarTextoTela(MsgUsuarioCriado, TextoParaVerificar);
            }
            return false;
        }

    }
}
