using OpenQA.Selenium.Support;
using System;
using System.Collections.Generic;
using System.Text;
using OpenQA.Selenium;
using CESA.Util;
using OpenQA.Selenium.Support.UI;

namespace CESA.PageObject
{
    class DashboardPage : MetodosGenericos
    {
        private IWebDriver driver;

        public DashboardPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        public IWebElement BtnCadastrar                 => driver.FindElement(By.CssSelector("button.MuiButton-root:nth-child(1)"));
        public IWebElement ItemMenuCadastrarPessoa      => driver.FindElement(By.CssSelector("#main-menu > ul:nth-child(1) > li:nth-child(1)"));
        public IWebElement ItemMenuCadastrarVeiculos    => driver.FindElement(By.CssSelector("#main-menu > ul:nth-child(1) > li:nth-child(2)"));
        public IWebElement ItemMenuCadastrarUsuario     => driver.FindElement(By.CssSelector("#main-menu > ul:nth-child(1) > li:nth-child(3)"));
        public IWebElement ItemMenuManterUsuario        => driver.FindElement(By.CssSelector("button.MuiButtonBase-root:nth-child(2)"));
        public IWebElement ItemMenuPedido               => driver.FindElement(By.CssSelector("button.MuiButtonBase-root:nth-child(3)"));
        public IWebElement MensagemDeConfirmacao        => driver.FindElement(By.XPath("/html/body/div[2]/div/div"));
        public IWebElement BtnDashBoard                 => driver.FindElement(By.LinkText("/portalcesa/main"));

        public void AcionarItemMenu(string Item)
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

            wait.Until(ExpectedConditions.ElementIsVisible(By.CssSelector("#root > div.jss286 > header > div > div.jss290 > a")));

            switch (Item)
            {
                case "Cadastrar - Pessoa":
                    ClicaUmaVez(BtnCadastrar);
                    ClicaUmaVez(ItemMenuCadastrarPessoa);
                    break;

                case "Cadastrar - Veículo":
                    ClicaUmaVez(BtnCadastrar);
                    ClicaUmaVez(ItemMenuCadastrarVeiculos);
                    break;

                case "Cadastrar - Usuários":
                    ClicaUmaVez(BtnCadastrar);
                    ClicaUmaVez(ItemMenuCadastrarUsuario);
                    break;

                case "Manter Usuário":
                    ClicaUmaVez(ItemMenuManterUsuario);
                    break;

                case "Pedido":
                    ClicaUmaVez(ItemMenuPedido);
                    break;

                default:
                    break;
            }
        }

        public void VoltarParaDashborad()
        {
            ClicaUmaVez(BtnDashBoard);
        }

        public bool Verificacao(string TextoParaVerificar)
        {
            Aguarda(driver, 2);

            bool TextoIgual = false;

            if (MensagemDeConfirmacao.Displayed)
            {
                string texto = MensagemDeConfirmacao.Text;

                if (texto.Contains(TextoParaVerificar))
                {
                    return TextoIgual = true;
                }
                return TextoIgual;
            }
            return TextoIgual;
        }
    }
}
