using CESA.Util;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;

namespace CESA.PageObject
{
    class CDUCadastroVeiculoPage : MetodosGenericos
    {
        public IWebDriver driver;
        public CDUCadastroVeiculoPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        public IWebElement CampoPlaca                   => driver.FindElement(By.Id("input-placa"));
        public IWebElement CampoRenavam                 => driver.FindElement(By.Id("input-renavam"));
        public IWebElement CampoChassi                  => driver.FindElement(By.Id("input-chassi"));
        public IWebElement CampoAnoFabricacao           => driver.FindElement(By.Id("input-ano-fabricacao"));
        public IWebElement CampoCor                     => driver.FindElement(By.Id("input-cor"));
        public IWebElement CampoTipoVeiculo             => driver.FindElement(By.Id("input-tipo-veiculo"));
        public IWebElement CampoTipoCarroceria          => driver.FindElement(By.Id("input-tipo-carroceria"));
        public IWebElement CampoUF                      => driver.FindElement(By.Id("input-uf-emplacamento"));
        public IWebElement CampoCidade                  => driver.FindElement(By.Id("input-cidade-emplacamento"));
        public IWebElement SelectProprietario           => driver.FindElement(By.XPath("/html[1]/body[1]/div[1]/div[2]/div[1]/div[2]/div[1]/div[1]/div[1]/div[2]/div[1]/div[1]/div[2]/div[1]/div[1]/div[1]/div[1]"));
        public IWebElement CampoDocumentoProprietario   => driver.FindElement(By.XPath("/html[1]/body[1]/div[1]/div[2]/div[1]/div[2]/div[1]/div[1]/div[1]/div[2]/div[1]/div[1]/div[3]/div[1]/div[1]/div[1]/input[1]"));
        public IWebElement SelectBeneficiario           => driver.FindElement(By.XPath("/html[1]/body[1]/div[1]/div[2]/div[1]/div[2]/div[1]/div[1]/div[1]/div[2]/div[2]/div[1]/div[2]/div[1]/div[1]/div[1]/div[1]"));
        public IWebElement CampoDocumentoBeneficiario   => driver.FindElement(By.XPath("/html[1]/body[1]/div[1]/div[2]/div[1]/div[2]/div[1]/div[1]/div[1]/div[2]/div[2]/div[1]/div[3]/div[1]/div[1]/div[1]/input[1]"));
        public IWebElement MensagemDeConfirmacao        => driver.FindElement(By.XPath("/html/body/div[2]/div/div"));
        public IWebElement BtnAnexarCrlv                => driver.FindElement(By.CssSelector("#root > div.MuiContainer-root.jss285.MuiContainer-maxWidthMd > div > div:nth-child(2) > div > div > div:nth-child(1) > div:nth-child(2) > div:nth-child(4) > button"));
        public IWebElement CampoExercAnoLicenModal      => driver.FindElement(By.Id("input-ano-licenciamento"));
        public IWebElement BtnAnexarModal               => driver.FindElement(By.Id("contained-button-file"));
        public IWebElement BtnSalvarAnexoModal          => driver.FindElement(By.CssSelector("button.MuiButton-contained:nth-child(1)"));
        public IWebElement BtnCancelarAnexoModal        => driver.FindElement(By.CssSelector("button.MuiButton-outlined:nth-child(2)"));
        public IWebElement BtnSalvar                    => driver.FindElement(By.CssSelector(".MuiButton-contained > span:nth-child(1)"));
        public IWebElement BtnCancelar                  => driver.FindElement(By.CssSelector("button.jss278:nth-child(1) > span:nth-child(1)"));


        public void AcionarBotaoSalvar()
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            wait.Until(ExpectedConditions.ElementIsVisible(By.CssSelector(".MuiButton-contained > span:nth-child(1)")));
            ClicaUmaVez(BtnSalvar);
            wait.Until(ExpectedConditions.ElementIsVisible(By.XPath("/html/body/div[2]/div/div")));
        }

        public void PreencherPlaca(string Placa)
        {
            PreencherCampo(CampoPlaca, Placa);
        }

        public void PreencherRenavam(string Renavam)
        {
            PreencherCampo(CampoRenavam, Renavam);
        }

        public void PreencherChassi(string Chassi)
        {
            PreencherCampo(CampoChassi, Chassi);
        }

        public void PreencherAnoFabricacao(string AnoFabric)
        {
            PreencherCampo(CampoAnoFabricacao, AnoFabric);
        }

        public void PreencherCor(string Cor) 
        {
            PreencherCampo(CampoCor, Cor);
        }

        public void PreencerTipoVeiculo(string TipoVeiculo)
        {
            PreencherCampoComEnter(CampoTipoVeiculo, TipoVeiculo);
        }

        public void PreencherTipoCorreceria(string TipoCarroceria)
        {
            PreencherCampoComEnter(CampoTipoCarroceria, TipoCarroceria);
        }

        public void PreencherUfCidade(string UF, string Cidade)
        {
            PreencherCampoComEnter(CampoUF, UF);
            CampoCidade.SendKeys(Cidade);
            Thread.Sleep(500);
            CampoCidade.SendKeys(Keys.Enter);            
        }
        
        public void EscolherEPreencherTipoEDocumentoPessoa(string Pessoa, string TipoPessoa, string Documento)
        {
            if (Pessoa == "Proprietário")
            {
                if (TipoPessoa == "Pessoa Fisica")
                {
                    CampoDocumentoProprietario.SendKeys(Documento);
                }
                else if(TipoPessoa == "Pessoa Juridica")
                {
                    SelectProprietario.Click();
                    driver.FindElement(By.XPath("")).Click();
                    CampoDocumentoProprietario.SendKeys(Documento);
                }
            }
            else if(Pessoa == "Beneficiário")
            {
                if (TipoPessoa == "Pessoa Fisica")
                {
                    CampoDocumentoBeneficiario.SendKeys(Documento);
                }
                else if (TipoPessoa == "Pessoa Juridica")
                {
                    SelectBeneficiario.Click();
                    driver.FindElement(By.XPath("")).Click();
                    CampoDocumentoBeneficiario.SendKeys(Documento);
                }
            }
        }
    
        public void AdicionarArquivoAnexo(string Anexo, string ExercAnoLicen)
        {
            ClicaUmaVez(BtnAnexarCrlv);
            PreencherCampo(BtnAnexarModal, Anexo);
            PreencherCampo(CampoExercAnoLicenModal, ExercAnoLicen);
            ClicaUmaVez(BtnSalvarAnexoModal);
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
