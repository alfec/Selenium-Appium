using CESA.Util;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Text;

namespace CESA.PageObject
{
    class CDUManterPedidoPesquisarPage : MetodosGenericos
    {
        private IWebDriver driver;

        public CDUManterPedidoPesquisarPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        IWebElement CampoDataInicial        => driver.FindElement(By.Id("input-dt-inicial"));
        IWebElement CampoDataFinal          => driver.FindElement(By.Id("input-dt-final"));
        IWebElement HabilitarSelectStatus   => driver.FindElement(By.Id(""));
        IWebElement SelectStatus            => driver.FindElement(By.Id(""));
        IWebElement SelectCliente           => driver.FindElement(By.Id(""));
        IWebElement CampoNF                 => driver.FindElement(By.Id("input-nota-fiscal"));
        IWebElement SelectMotorista         => driver.FindElement(By.Id(""));
        IWebElement CampoPlaca              => driver.FindElement(By.Id("input-placa"));
        IWebElement SelectDestinatario      => driver.FindElement(By.Id(""));
        IWebElement CampoDocTransp          => driver.FindElement(By.Id("input-doc-transporte"));
        IWebElement CampoAcaoEditarPedido   => driver.FindElement(By.Id(""));


        IWebElement BtnPesquisar        => driver.FindElement(By.Id("#root > div.MuiContainer-root.jss1.MuiContainer-maxWidthMd > div > div:nth-child(2) > div > div > div.MuiGrid-root.jss283.MuiGrid-item.MuiGrid-grid-xs-12 > button.MuiButtonBase-root.MuiButton-root.MuiButton-contained.jss284.MuiButton-containedPrimary > span.MuiButton-label"));
        IWebElement BtnLimpar           => driver.FindElement(By.Id("#root > div.MuiContainer-root.jss1.MuiContainer-maxWidthMd > div > div:nth-child(2) > div > div > div.MuiGrid-root.jss283.MuiGrid-item.MuiGrid-grid-xs-12 > button.MuiButtonBase-root.MuiButton-root.MuiButton-outlined.jss284 > span.MuiButton-label"));
        IWebElement BtnNovo             => driver.FindElement(By.Id("#root > div.MuiContainer-root.jss1.MuiContainer-maxWidthMd > div > div:nth-child(1) > div > button > span.MuiButton-label"));
    

        public void PreencherDataInicial(string DataInicial)
        {
            PreencherCampo(CampoDataInicial, DataInicial);
        }

        public void PreencherDataFinal(string DataFinal)
        {
            PreencherCampo(CampoDataFinal, DataFinal);
        }
    
        public void PreencherNotaFiscal(string NF)
        {
            PreencherCampo(CampoNF, NF);
        }
    
        public void PreencherPlaca(string Placa)
        {
            PreencherCampo(CampoPlaca, Placa);
        }
    
        public void PreencherDocTranspPedido(string DocTransp)
        {
            PreencherCampo(CampoDocTransp, DocTransp);
        }
    
        public void AcionarBtnPesquisar()
        {
            ClicaUmaVez(BtnPesquisar);
        }
    
        public void AcionarBtnLimpar()
        {
            ClicaUmaVez(BtnLimpar);
        }

        public void AcionarBtnNovo()
        {
            ClicaUmaVez(BtnNovo);
        }








    }
}
