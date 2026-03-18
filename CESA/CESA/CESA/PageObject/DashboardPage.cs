using OpenQA.Selenium.Support;
using System;
using System.Collections.Generic;
using System.Text;
using OpenQA.Selenium;
using CESA.Util;

namespace CESA.PageObject
{
    class DashboardPage
    {
        private IWebDriver driver;
        MetodosGenericos campo = new MetodosGenericos();

        public DashboardPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        public IWebElement BtnCadastrar => driver.FindElement(By.XPath("/html/body/div[1]/div[1]/header/div/div[1]/div/button"));
        public IWebElement ItemMenuCadastrarPessoa => driver.FindElement(By.Id("cadastraPessoa"));
        public IWebElement ItemMenuCadastrarVeiculos => driver.FindElement(By.Id("cadastraVeiculo"));
        public IWebElement ItemMenuCadastrarUsuario => driver.FindElement(By.Id("cadastraUsuario"));
        public IWebElement ItemMenuManterUsuario => driver.FindElement(By.XPath("/html/body/div[1]/div[1]/header/div/div[1]/div/a"));
        public IWebElement MensagemDeConfirmacao => driver.FindElement(By.XPath("/html/body/div[2]/div/div"));

        public void AcionarItemMenu(String item)
        {
            switch (item)
            {
                case "Cadastrar - Pessoa":
                    campo.ClicaUmaVez(BtnCadastrar);
                    campo.ClicaUmaVez(ItemMenuCadastrarPessoa);
                    break;

                case "Cadastrar - Veículo":
                    campo.ClicaUmaVez(BtnCadastrar);
                    campo.ClicaUmaVez(ItemMenuCadastrarVeiculos);
                    break;

                case "Cadastrar - Usuários":
                    campo.ClicaUmaVez(BtnCadastrar);
                    campo.ClicaUmaVez(ItemMenuCadastrarUsuario);
                    break;

                case "Manter Usuário":
                    campo.ClicaUmaVez(ItemMenuManterUsuario);
                    break;

                default:
                    break;
            }
        }

        public bool Verificacao(string TextoParaVerificar)
        {
            campo.Aguarda(driver, 2);

            bool textoIgual = false;

            if (MensagemDeConfirmacao.Displayed)
            {
                string texto = MensagemDeConfirmacao.Text;

                if (texto.Contains(TextoParaVerificar))
                {
                    return textoIgual = true;
                }
                return textoIgual;
            }
            return textoIgual;
        }
    }
}
