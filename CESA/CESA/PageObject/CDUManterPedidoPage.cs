using CESA.Util;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Text;

namespace CESA.PageObject
{
    class CDUManterPedidoPage : MetodosGenericos
    {
        private IWebDriver driver;

        public CDUManterPedidoPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        //Mapeamento CadastrarPedido
        IWebElement BtnNovo => driver.FindElement(By.XPath("/html/body/div[1]/div[3]/div/div[1]/div/div/button/span[1]"));
        //Passo 1 Dados
        IWebElement CampoDocTranspDadosPedido => driver.FindElement(By.Id("input-doc-transporte"));
        IWebElement EmbarcadorDIV => driver.FindElement(By.XPath("/html/body/div[1]/div[2]/div/div[2]/div/div/div[2]/div[2]/div[2]/div/div/div/div/div/div[1]"));
        IWebElement SelectEmbarcadorDadosPedido => driver.FindElement(By.Id("input-cliente-embarcador"));
        IWebElement RemetenteDIV => driver.FindElement(By.XPath("/html/body/div[1]/div[2]/div/div[2]/div/div/div[2]/div[2]/div[3]/div/div/div/div/div/div[1]"));
        IWebElement SelectERemetenteDadosPedido => driver.FindElement(By.Id("input-embarcador-remetente"));
        IWebElement CampoCpfCnpjRemetenteDadosPedido => driver.FindElement(By.Id("input-cpf-cnpj-id-endereco-remetente"));
        IWebElement MaisLocalColetaDIV => driver.FindElement(By.XPath("/html/body/div[1]/div[2]/div/div[2]/div/div/div[2]/div[2]/div[4]/div/div/div/div/div/div/div[1]"));
        IWebElement SelectPossuiMaisLocalColetaDadosPedido => driver.FindElement(By.Id("input-mulpitlos-locais-coleta"));
        IWebElement LocalColetaDiferenteDIV => driver.FindElement(By.XPath("/html/body/div[1]/div[2]/div/div[2]/div/div/div[2]/div[2]/div[4]/div[2]/div/div/div/div/div/div[1]"));
        IWebElement SelectLocalColetaDiferenteDadosPedido => driver.FindElement(By.Id("input-endereco-remetente"));
        IWebElement CampoCpfCnpjColetaDadosPedido => driver.FindElement(By.Id("input-cpf-cnpj-id-endereco-coleta"));
        IWebElement EnderecoEspecialDIV => driver.FindElement(By.XPath("/html/body/div[1]/div[2]/div/div[2]/div/div/div[2]/div[2]/div[8]/div/div/div/div/div[1]"));
        IWebElement SelectEnderecoEspecialDadosPedido => driver.FindElement(By.Id("input-endereco-especial"));
        IWebElement BtnProximo => driver.FindElement(By.CssSelector("div.MuiContainer-root.jss285.MuiContainer-maxWidthXl div.MuiGrid-root.MuiGrid-container.MuiGrid-spacing-xs-1 div.MuiGrid-root.MuiGrid-item.MuiGrid-grid-xs-12:nth-child(2) div.MuiPaper-root.jss376.jss590.MuiPaper-elevation1.MuiPaper-rounded div.MuiGrid-root.MuiGrid-container.MuiGrid-spacing-xs-5 div.MuiGrid-root.MuiGrid-item.MuiGrid-grid-xs-12:nth-child(2) div.MuiGrid-root.MuiGrid-container.MuiGrid-spacing-xs-1 div.MuiGrid-root.MuiGrid-container.MuiGrid-item.MuiGrid-justify-xs-flex-end.MuiGrid-grid-xs-12:nth-child(11) > button.MuiButtonBase-root.MuiButton-root.MuiButton-contained.jss356.MuiButton-containedPrimary"));

        //Passo 2 Veículos
        IWebElement BtnAdicionarEditarVeiculo => driver.FindElement(By.XPath("/html/body/div[1]/div[2]/div/div[2]/div/div/div[2]/div[2]/div[3]/button[1]/span[1]"));
        IWebElement BtnVisualizarVeiculo => driver.FindElement(By.XPath("/html/body/div[1]/div[2]/div/div[2]/div/div/div[2]/div[2]/div[3]/button[2]/span[1]"));
        IWebElement BtnExcluirLimparVeiculo => driver.FindElement(By.XPath("/html/body/div[1]/div[2]/div/div[2]/div/div/div[2]/div[2]/div[3]/button[3]/span[1]"));
        IWebElement CampoCpfMotorista => driver.FindElement(By.Id("input-cpf-motorista-undefined"));
        IWebElement CampoPlacaVeiculoPrincipal => driver.FindElement(By.Id("input-busca-veiculo--veiculo-principal"));
        IWebElement CampoPlacaSemi1 => driver.FindElement(By.Id("input-busca-veiculo--veiculo-reboque-1"));
        IWebElement CampoPlacaSemi2 => driver.FindElement(By.Id("input-busca-veiculo--veiculo-reboque-2"));
        IWebElement CampoPlacaSemi3 => driver.FindElement(By.Id("input-busca-veiculo--veiculo-reboque-3"));
        IWebElement CampoQtdLitros => driver.FindElement(By.Id("quantidade-litros"));
        IWebElement CampoVlrAbastecimento => driver.FindElement(By.Id("valor-abastecimento"));
        IWebElement BtnAnexarCnh => driver.FindElement(By.XPath("/html/body/div[4]/div[3]/div/div/div[2]/div/div/div[1]/div[2]/div[4]/button/span[1]/svg"));
        IWebElement BtnAnexarCrlvPrincipal => driver.FindElement(By.XPath("/html/body/div[4]/div[3]/div/div/div[2]/div/div/div[1]/div[3]/div[4]/button"));
        IWebElement BtnAnexarCrlvSemi1      => driver.FindElement(By.XPath("/html/body/div[4]/div[3]/div/div/div[2]/div/div/div[1]/div[4]/div[4]/button"));
        IWebElement BtnAnexarCrlvSemi2 => driver.FindElement(By.XPath("/html/body/div[4]/div[3]/div/div/div[2]/div/div/div[1]/div[5]/div[4]/button"));
        IWebElement BtnAnexarCrlvSemi3 => driver.FindElement(By.XPath("/html/body/div[4]/div[3]/div/div/div[2]/div/div/div[1]/div[6]/div[4]/button"));


        //Passo 3 Notas Fiscais
        IWebElement BtnAdicionarNF => driver.FindElement(By.Id(""));
        IWebElement BtnBaixarNF => driver.FindElement(By.Id(""));
        IWebElement BtnVisualizarNF => driver.FindElement(By.Id(""));
        IWebElement BtnEditarNF => driver.FindElement(By.Id(""));
       
        IWebElement BtnExcluirNF => driver.FindElement(By.Id(""));
        IWebElement BtnSimModalExclusao => driver.FindElement(By.Id(""));
        IWebElement BtnNaoModalExclusao => driver.FindElement(By.Id(""));

        //Passo 4 Dados CTe
        IWebElement CampoVlrFrtPeso => driver.FindElement(By.Id(""));
        IWebElement CampoVlrOutroDescarga => driver.FindElement(By.Id(""));
        IWebElement CampoVlrPedagio => driver.FindElement(By.Id(""));
        IWebElement CampoAdvalorem => driver.FindElement(By.Id(""));
        IWebElement SelectTipoFrete => driver.FindElement(By.Id(""));
        IWebElement SelectTipoOperacao => driver.FindElement(By.Id(""));
        IWebElement BtnAnexarEspelhoFrete => driver.FindElement(By.Id(""));
        IWebElement SelectPagarFrtPara => driver.FindElement(By.Id(""));
        IWebElement SelectFormaPagamentoFrete => driver.FindElement(By.Id(""));
        IWebElement CampoAgencia => driver.FindElement(By.Id(""));
        IWebElement CampoOperacao => driver.FindElement(By.Id(""));
        IWebElement CampoNumConta => driver.FindElement(By.Id(""));
        IWebElement SelectPagarPedagioPara => driver.FindElement(By.Id(""));
        IWebElement SelectFormaPedagio => driver.FindElement(By.Id(""));
        IWebElement CampoPamcardTag => driver.FindElement(By.Id(""));

        //Passo 5 Conclusão
        IWebElement CampoOrigemInicial => driver.FindElement(By.Id(""));
        IWebElement CampoDestino => driver.FindElement(By.Id(""));
        IWebElement SelectLinhaViagem => driver.FindElement(By.Id(""));
        IWebElement CampoObservacao => driver.FindElement(By.Id(""));
        IWebElement BtnSalvar => driver.FindElement(By.Id(""));

        public void PreencherDocTransporteDadosPedido(string DocTransporte)
        {
            CampoDocTranspDadosPedido.SendKeys(DocTransporte);
        }

        public void EscolherCategoriaCnh(string Categoria)
        {
            CampoCategoriaDIV.Click();
            CampoCategoria.SendKeys(Categoria);
            CampoCategoria.SendKeys(Keys.Enter);
        }

        public void EscolherArquivoAnexo(string CaminhoAnexo)
        {
            BtnAnexar.Click();
            BtnAnexarModal.SendKeys(CaminhoAnexo);
        }

        public void AcionarBtnNOVO()
        {
            BtnNovo.Click();
        }
    }
}
