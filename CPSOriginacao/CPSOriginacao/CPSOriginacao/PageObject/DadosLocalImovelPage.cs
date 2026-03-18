using CPSOriginacao.PageObject;
using CPSOriginacao.Util;
using OpenQA.Selenium;
using OpenQA.Selenium.Appium.Android;
using OpenQA.Selenium.Appium.MultiTouch;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;

namespace CPSOriginacao.PageObejct
{
    public class DadosLocalImovelPage
    {
        static AndroidDriver<AndroidElement> driver;
        MetodosGenericos acao = new MetodosGenericos();

        public DadosLocalImovelPage(AndroidDriver<AndroidElement> _driver)
        {
            driver = _driver;
        }

        TouchAction action = new TouchAction(driver);

        public AndroidElement CampoLocalizacaoImovel => driver.FindElement(By.XPath("//android.widget.TextView[@text='Selecione um estado']"));
        public AndroidElement CampoDtNascimento      => driver.FindElement(By.XPath("//android.widget.EditText[@text='Data de nascimento']"));
        public AndroidElement CampoRendaMensal       => driver.FindElement(By.XPath("//android.widget.EditText[@text='R$']"));
        public AndroidElement BtnProximo             => driver.FindElement(By.XPath("//android.widget.Button[@text='Próximo']"));

        public void PreencherDtNascimento(string dtnascimento)
        {
            acao.PreencherCampoComEnter(CampoDtNascimento, dtnascimento, driver);
        }

        public void PreencherRendaMensal(string valorRenda)
        {
            acao.PreencherCampoComEnter(CampoRendaMensal, valorRenda, driver);
        }

        public void EscolherLocalizacao(string UF)
        {
            ///<summary>
            ///Metodo criado para escolher uma UF na lista
            ///O driver loga apos o comando ClicaUmaVez foi criado para auxiliar na escolha porque o Appium não estava 
            ///reconhecendo os outros elementos da lista
            ///</summary>
            acao.ClicaUmaVez(CampoLocalizacaoImovel);
            driver.FindElementByXPath("//*[@class='android.widget.TextView' and @text='Acre']").Click();

        }
        
        public bool Verificacao(string MsgVerificador)
        {
            return acao.VerificarTextoNaTela(MsgVerificador, driver);
        }

        public ValorDesejadoFinancioamentoPage NavegarParaDadosFinanciamento(AndroidDriver<AndroidElement> driver)
        {
            ///<summary>
            ///Metodo criada para retornar um obj para a navegação de telas
            ///A variavel ClicaFora foi criada para tirar o foco do ultimo campo que aparece na tela
            ///para que o Appium consiga mapear o Botão PROXIMO
            /// </summary>
            AcioneBtnProximo();
            return new ValorDesejadoFinancioamentoPage(driver);
        }
        
        public void AcioneBtnProximo() => acao.ClicaUmaVez(BtnProximo);

        public ValorDesejadoFinancioamentoPage PreencherTodosCampos(AndroidDriver<AndroidElement> driver)
        {
            acao.ClicaUmaVez(CampoLocalizacaoImovel);
            driver.FindElementByXPath("//*[@class='android.widget.TextView' and @text='Acre']").Click();
            acao.PreencherCampoComEnter(CampoDtNascimento, "08/08/1980", driver);
            acao.PreencherCampoComEnter(CampoRendaMensal, "6.500,00", driver);
            AcioneBtnProximo();
            return new ValorDesejadoFinancioamentoPage(driver);
        }
    }
}
