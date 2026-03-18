using CESA.Util;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Text;

namespace CESA.PageObject
{
    class CDUCadastroVeiculoPage
    {
        public IWebDriver driver;
        MetodosGenericos campo = new MetodosGenericos();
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
        public IWebElement SelectProprietario           => driver.FindElement(By.XPath("/html/body/div[1]/div[2]/div/div[2]/div/div/div[2]/div/div[1]/div/div[2]/div/div/div/svg"));
        public IWebElement OpcapProprietario            => driver.FindElement(By.XPath("/html/body/div[3]/div[3]/ul"));
        public IWebElement CampoDocumentoProprietario   => driver.FindElement(By.XPath("/html/body/div[1]/div[2]/div/div[2]/div/div/div[2]/div/div[1]/div/div[3]/div/div/div/input"));
        public IWebElement SelectBeneficiario           => driver.FindElement(By.XPath("/html/body/div[1]/div[2]/div/div[2]/div/div/div[2]/div/div[2]/div/div[2]/div/div/div/svg"));
        public IWebElement OpcapBeneficiario            => driver.FindElement(By.XPath("/html/body/div[3]/div[3]/ul"));
        public IWebElement CampoDocumentoBeneficiario   => driver.FindElement(By.XPath("/html/body/div[1]/div[2]/div/div[2]/div/div/div[2]/div/div[2]/div/div[3]/div/div/div/input"));
        public IWebElement BtnAnexarCrlv                => driver.FindElement(By.XPath("/html/body/div[1]/div[2]/div/div[2]/div/div/div[2]/div/div[4]/button"));
        public IWebElement CampoExercAnoLicen           => driver.FindElement(By.Id("input-ano-licenciamento"));
        public IWebElement BtnAnexar                    => driver.FindElement(By.Id("contained-button-file"));///html/body/div[3]/div[3]/div/div[1]/div/label/span
        public IWebElement BtnSalvarAnexo               => driver.FindElement(By.XPath("/html/body/div[3]/div[3]/div/div[3]/button[1]"));
        public IWebElement BtnCancelarAnexo             => driver.FindElement(By.XPath("/html/body/div[3]/div[3]/div/div[3]/button[2]"));
        public IWebElement BtnVoltar                    => driver.FindElement(By.XPath("/html/body/div[1]/div[2]/div/div[2]/div/div/div[3]/button[1]"));
        public IWebElement BtnSalvarNovoVeiculo         => driver.FindElement(By.XPath("/html/body/div[1]/div[2]/div/div[2]/div/div/div[3]/button[2]"));
        public IWebElement BtnProximo                   => driver.FindElement(By.XPath("/html/body/div[1]/div[2]/div/div[2]/div/div/div[3]/button"));
    
        public DashboardPage CadastrarVeiculo(String Placa, String Renavam, String Chassi, String AnoFabric, String Cor, String TipoVeiculo, String TipoCarroceria,
            String UF, String Cidade, String DocumentoProprietario, String DocumentoBeneficiario, String Anexo, String ExercAnoLicen)
        {
            campo.PreencherCampo(CampoPlaca, Placa);
            campo.PreencherCampo(CampoRenavam, Renavam);
            campo.PreencherCampo(CampoChassi, Chassi);
            campo.PreencherCampo(CampoAnoFabricacao, AnoFabric);
            campo.PreencherCampo(CampoCor, Cor);
            campo.PreencherCampoComEnter(CampoTipoVeiculo, TipoVeiculo);
            campo.PreencherCampoComEnter(CampoTipoCarroceria, TipoCarroceria);
            campo.PreencherCampoComEnter(CampoUF, UF);
            campo.PreencherCampoComEnter(CampoCidade, Cidade);
            campo.ClicaUmaVez(BtnProximo);
            campo.PreencherCampo(CampoDocumentoProprietario, DocumentoProprietario);
            campo.PreencherCampo(CampoDocumentoBeneficiario, DocumentoBeneficiario);
            campo.ClicaUmaVez(BtnAnexarCrlv);
            campo.PreencherCampo(BtnAnexar, Anexo);
            campo.PreencherCampo(CampoExercAnoLicen, ExercAnoLicen);
            campo.ClicaUmaVez(BtnSalvarAnexo);
            campo.ClicaUmaVez(BtnSalvarNovoVeiculo);
            return new DashboardPage(driver);
        }
                
    }
}
