using CESA.Util;
using OpenQA.Selenium;
using System;

namespace CESA.PageObject
{
    class CDUManterUsuarioCadastrarPage
    {
        private IWebDriver driver;

        MetodosGenericos campo = new MetodosGenericos();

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
        public IWebElement CampoEmpresa     => driver.FindElement(By.Id("react-select-2-input"));
        public IWebElement BtnAdicionar     => driver.FindElement(By.XPath("/html/body/div[1]/div[2]/div/div[2]/div/div/div[11]/div[2]/button"));
        public IWebElement BtnSalvar        => driver.FindElement(By.XPath("/html/body/div[1]/div[2]/div/div[2]/div/div/div[14]/button[1]"));
        public IWebElement BtnCancelar      => driver.FindElement(By.XPath("/html/body/div[1]/div[2]/div/div[2]/div/div/div[14]/button[2]"));

        public CDUManterUsuarioPesquisarPage CadastrarUsuaio(String Cpf, String Nome, String Telefone, String Email, String Perfil,
            String Situacao, String Usuario, String Senha, String Empresa)
        {
            campo.PreencherCampo(CampoCPF, Cpf);
            campo.PreencherCampo(CampoNome, Nome);
            campo.PreencherCampo(CampoTelefone, Telefone);
            campo.PreencherCampo(CampoEmail, Email);
            campo.PreencherCampoComEnter(CampoPerfil, Perfil);
            campo.PreencherCampoComEnter(CampoSituacao, Situacao);
            campo.PreencherCampo(CampoUsuario, Usuario);
            campo.PreencherCampo(CampoSenha, Senha);
            campo.PreencherCampoComEnter(CampoEmpresa, Empresa);
            campo.ClicaUmaVez(BtnAdicionar);
            campo.ClicaUmaVez(BtnSalvar);

            return new CDUManterUsuarioPesquisarPage(driver);
        }

    }
}
