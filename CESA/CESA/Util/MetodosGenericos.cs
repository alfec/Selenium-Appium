using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using OpenQA.Selenium.Support;
using System.Collections.Generic;
using System.Text;

namespace CESA.Util
{
    public class MetodosGenericos
    {
        public void ClicaUmaVez(IWebElement Elemento)
        {
            Elemento.Click();
        }

        public void ClicaDuasVezes(IWebElement Elemento, IWebDriver driver)
        {
            new Actions(driver).DoubleClick(Elemento).Perform();
        }

        public void PreencherCampo(IWebElement Campo, string Texto)
        {
           Campo.SendKeys(Texto);
        }

        public void PreencherCampoComEnter(IWebElement Campo, string Texto)
        {
            Campo.SendKeys(Texto);
            Campo.SendKeys(Keys.Enter);
        }

        public void PreencherCampoPeloJS(string IdCampo, string dataAAMMDD, IWebDriver driver, IWebElement Elemento)
        {
            IJavaScriptExecutor js = (IJavaScriptExecutor)driver;

            //string jscript = "document.getElementById('" + IdCampo + "').value='" + dataAAMMDD + "'";
            // aqui um exemplo do texto como o javascript deve ser executado:
            // document.getElementById('date').value='1988-01-01'

            string JscriptToText = "document.getElementById('" + IdCampo + "').type='text'";

            string ExecutarJS = (string)js.ExecuteScript(JscriptToText);

            Elemento.SendKeys(dataAAMMDD);

            string JscriptToDate = "document.getElementById('" + IdCampo + "').type='date'";

            ExecutarJS = (string)js.ExecuteScript(JscriptToDate);
        }

        public void SelecionaListaIndex(IWebElement lista, int Item)
        {
            SelectElement SelecionarItem = new SelectElement(lista);
            SelecionarItem.SelectByIndex(Item);
        }

        public void SelecionaListaTexto(IWebElement lista, bool TextouValue, string Item)
        {
            //metodo usado para escolher o Item dentro do Select pelo Texto (SelectByText) ou pelo Value do Elemento (SelectByValue) 
            SelectElement SelecionarItem = new SelectElement(lista);
            if (TextouValue == true)
            {
                SelecionarItem.SelectByText($"{Item}");
            }
            else
            {
                SelecionarItem.SelectByValue($"{Item}");
            }

        }

        public void Navegar(IWebDriver driver, string url)
        {
            driver.Navigate().GoToUrl($"{url}");
        }

        public bool VerificarTextoTela(IWebElement Elemento, string Msg)
        {
            /// <summary>
            /// Metodo criado para verificar se há uma frase/Texto presente na tela
            /// </summary>

            bool TextoIgual = false;

            if (Elemento.Displayed)
            {
                string Texto = Elemento.Text;

                if (Texto.Contains(Msg))
                {
                    return TextoIgual = true;
                }
                return TextoIgual;
            }
            else
            {
                return TextoIgual;
            }
        }

        public bool VerificarCampoNuloOuBranco(IWebElement Elemento)
        {
            /// <summary>
            /// Metodo criado para verificar se algum Campo está em branco
            /// Cria uma variavel generica e atribue o Elemento em questão e pega seu valor
            /// Após fazer isso verifica se ele está nulo ou em branco e retorna o resultado
            /// </summary>

            var Campo = Elemento.GetAttribute("value");

            if (string.IsNullOrEmpty(Campo))
            {
                return true;
            }
            else
            {
                return false;
            }

        }

        public void Aguarda(IWebDriver driver, int Segundos)
        {
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(Segundos);
        }

        public void PreencherData(IWebElement Campo, string Data, IWebDriver driver)
        {
            Campo.Click();
        }
    }
}
