using System;
using OpenQA.Selenium;
using CESA.Util;

namespace CESA.PageObject
{
    class CDUManterUsuarioPesquisarPage
    {
        public IWebDriver driver;
        MetodosGenericos campo = new MetodosGenericos();
        public CDUManterUsuarioPesquisarPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        public IWebElement BtnUsuarioDashboard  => driver.FindElement(By.LinkText("/usuarios"));
        public IWebElement BtnNOVO              => driver.FindElement(By.XPath("/html/body/div[1]/div[2]/div/div[1]/div/button"));
        public IWebElement BtnPesquisar         => driver.FindElement(By.XPath("/html/body/div[1]/div[2]/div/div[2]/div/div/div[5]/button[1]"));
        public IWebElement BtnLimpar            => driver.FindElement(By.ClassName("MuiButtonBase-root.MuiButton-root.jss3.MuiButton-outlined"));
        public IWebElement CampoCPF             => driver.FindElement(By.Id("input-cpf"));
        public IWebElement CampoNome            => driver.FindElement(By.Id("input-nome"));
        public IWebElement SelectSituacao       => driver.FindElement(By.Id("input-situacao"));
        public IWebElement SelectEmpresa        => driver.FindElement(By.Id("input-empresa"));
        public IWebElement TabelaResultados     => driver.FindElement(By.XPath("/html/body/div[1]/div[2]/div/div[3]"));
        public IWebElement MsgUsuarioCriado     => driver.FindElement(By.XPath("/html/body/div[2]/div/div"));

        public void PesquisarPorCPF(String cpf)
        {
            campo.PreencherCampo(CampoCPF, cpf);
            campo.ClicaUmaVez(BtnPesquisar);
        }

        public void PesquisarPorNome(String nome)
        {
            campo.PreencherCampo(CampoNome, nome);
            campo.ClicaUmaVez(BtnPesquisar);
        }
        
        public void PesquisarPorSituação(String situacao)
        {
            campo.PreencherCampo(SelectSituacao, situacao);
            SelectSituacao.SendKeys(Keys.Enter);
            campo.ClicaUmaVez(BtnPesquisar);
        }
       
        public void PesquisarPorEmpresa(String empresa)
        {
            campo.PreencherCampo(SelectSituacao, empresa);
            SelectSituacao.SendKeys(Keys.Enter);
            campo.ClicaUmaVez(BtnPesquisar);
        }
        
        public void AcionarBtnNovo()
        {
            campo.ClicaUmaVez(BtnNOVO);
        }
        
        public bool LimparCamposPesquisa(string cpf, string nome, string empresa, string situacao)
        {
            string _situacao = "Todos";//variavel criada para saber se após limpar os campos, a Situação voltou para o valor default (TODOS)

            campo.PreencherCampo(CampoCPF, cpf);
            campo.PreencherCampo(CampoCPF, nome);

            campo.PreencherCampo(SelectSituacao, situacao);
            SelectSituacao.SendKeys(Keys.Enter);

            campo.PreencherCampo(SelectSituacao, empresa);
            SelectSituacao.SendKeys(Keys.Enter);

            campo.ClicaUmaVez(BtnLimpar);

            bool VerificarCpf = campo.VerificarCampoNuloOuBranco(CampoCPF);
            bool VerificarNome = campo.VerificarCampoNuloOuBranco(CampoNome);
            bool VerificarEmpresa = campo.VerificarCampoNuloOuBranco(SelectEmpresa);
            bool VerificarSituacao = campo.VerificarTextoTela(SelectSituacao, _situacao);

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
                return campo.VerificarTextoTela(TabelaResultados, TextoParaVerificar);
            }
            else if(OqueVerificar == "alert Usuario Criado")
            {
                return campo.VerificarTextoTela(MsgUsuarioCriado, TextoParaVerificar);
            }
            return false;
        }

    }
}
