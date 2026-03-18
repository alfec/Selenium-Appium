using CESA.Util;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using System;
using System.Threading;

namespace CESA.Test
{
    public class CDUCadastrarPessoaPage : MetodosGenericos
    {
        private IWebDriver driver;

        public CDUCadastrarPessoaPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        public IWebElement CampoCpfCnpj                 => driver.FindElement(By.Id("input-cpf-cnpj"));
        public IWebElement CampoRG                      => driver.FindElement(By.Id("input-rg"));
        public IWebElement CampoDtNasc                  => driver.FindElement(By.Id("date"));
        public IWebElement CampoNomeRazaoSoc            => driver.FindElement(By.Id("input-nomeRazaoSocial"));
        public IWebElement CampoNomeMae                 => driver.FindElement(By.Id("input-nomeMae"));
        public IWebElement CampoNumPisInss              => driver.FindElement(By.Id("input-numPISFGTS"));
        public IWebElement CampoTelefone                => driver.FindElement(By.Id("input-telefone"));
        public IWebElement CheckBoxProprietario         => driver.FindElement(By.CssSelector(".jss976"));
        public IWebElement CampoAntt                    => driver.FindElement(By.Id("input-numeroANTT"));
        public IWebElement CampoDtValidadeAntt          => driver.FindElement(By.Id("date-nomeRazaoSocial"));
        public IWebElement CampoCep                     => driver.FindElement(By.Id("input-cep"));
        public IWebElement CampoTipoLogradouro          => driver.FindElement(By.CssSelector("div.MuiGrid-container:nth-child(4) > div:nth-child(3) > div:nth-child(1) > div:nth-child(1) > div:nth-child(1) > div:nth-child(1)"));
        public IWebElement CampoTipoLogradouroLista     => driver.FindElement(By.CssSelector("li.MuiButtonBase-root:nth-child(5)"));
        public IWebElement CampoLogradouro              => driver.FindElement(By.Id("input-logradouro"));
        public IWebElement CampoNumeroLogradouro        => driver.FindElement(By.Id("input-numeroLogradouro"));
        public IWebElement CampoComplemento             => driver.FindElement(By.Id("input-complemento"));
        public IWebElement CampoUFDiv                   => driver.FindElement(By.XPath("/html/body/div[1]/div[2]/div/div/div[3]/div/div/div[1]/div/div[4]/div[7]/div/div/div/div/div[1]"));
        public IWebElement CampoUF                      => driver.FindElement(By.Id("input-uf-endereco"));
        public IWebElement CampoCidadeDiv               => driver.FindElement(By.XPath("/html/body/div[1]/div[2]/div/div/div[3]/div/div/div[1]/div/div[4]/div[8]/div/div/div/div/div/div[1]"));
        public IWebElement CampoCidade                  => driver.FindElement(By.Id("input-cidade-endereco"));
        public IWebElement CampoBairroDiv               => driver.FindElement(By.XPath("/html/body/div[1]/div[2]/div/div/div[3]/div/div/div[1]/div/div[4]/div[9]/div/div[1]/div/div/div/div[1]"));
        public IWebElement CampoBairro                  => driver.FindElement(By.Id("input-bairro-autocomplete"));
        public IWebElement CampoPAMCARD                 => driver.FindElement(By.CssSelector("div.MuiGrid-grid-sm-5:nth-child(1) > div:nth-child(1) > div:nth-child(1) > div:nth-child(2) > input:nth-child(1)"));
        public IWebElement CampoBanco                   => driver.FindElement(By.CssSelector(".MuiGrid-grid-sm-8 > div:nth-child(1) > div:nth-child(1) > div:nth-child(1) > div:nth-child(1)"));
        public IWebElement CampoAgencia                 => driver.FindElement(By.Id("agencia"));
        public IWebElement CampoOperacao                => driver.FindElement(By.Id("operacao"));
        public IWebElement CampoNumConta                => driver.FindElement(By.Id("numConta"));
        public IWebElement CampoCNH                     => driver.FindElement(By.CssSelector("body > div.MuiDialog-root > div.MuiDialog-container.MuiDialog-scrollPaper > div > div.MuiDialogContent-root > div > div.MuiGrid-root.MuiGrid-container.MuiGrid-spacing-xs-1.MuiGrid-item.MuiGrid-grid-xs-12 > div > div:nth-child(1) > div > div > div > input"));
        public IWebElement CampoCategoriaDIV            => driver.FindElement(By.XPath("/html/body/div[3]/div[3]/div/div[2]/div/div[1]/div/div[2]/div/div/div/div/div/div[1]"));
        public IWebElement CampoCategoria               => driver.FindElement(By.Id("input-categoria"));
        public IWebElement CampoDtEmissao               => driver.FindElement(By.Id("dateEmissao"));
        public IWebElement CampoDtValidade              => driver.FindElement(By.Id("dateValidade"));
        public IWebElement CampoObservacao              => driver.FindElement(By.CssSelector(".MuiFormControl-root > textarea:nth-child(1)"));
        public IWebElement SelectTipoPessoa             => driver.FindElement(By.Id("mui-component-select-cnpjCpf"));
        public IWebElement SelectModalBairroUF          => driver.FindElement(By.CssSelector(""));
        public IWebElement SelectModalBairroCidade      => driver.FindElement(By.CssSelector(""));
        public IWebElement CampoBairroModalBairro       => driver.FindElement(By.CssSelector("body > div.MuiDialog-root > div.MuiDialog-container.MuiDialog-scrollPaper > div > div.MuiGrid-root.MuiGrid-container > div:nth-child(8) > div > div > div > input"));

        public IWebElement BtnAnexar                => driver.FindElement(By.CssSelector(".MuiButton-outlined"));
        public IWebElement BtnAnexarModal           => driver.FindElement(By.Id("contained-button-file"));
        public IWebElement BtnAnexarModalSalvar     => driver.FindElement(By.XPath("/html/body/div[3]/div[3]/div/div[3]/button[1]/span[1]"));
        public IWebElement BtnSalvar                => driver.FindElement(By.CssSelector(".MuiButton-contained"));
        public IWebElement BtnSim                   => driver.FindElement(By.CssSelector(".jss946"));
        public IWebElement BtnNao                   => driver.FindElement(By.CssSelector(".jss947"));
        public IWebElement BtnModalBairroSim        => driver.FindElement(By.CssSelector("body > div.MuiDialog-root > div.MuiDialog-container.MuiDialog-scrollPaper > div > div.MuiDialogActions-root.MuiDialogActions-spacing > button.MuiButtonBase-root.MuiButton-root.MuiButton-text.jss449.MuiButton-textPrimary"));
        public IWebElement BtnModalBairroNao        => driver.FindElement(By.CssSelector("body > div.MuiDialog-root > div.MuiDialog-container.MuiDialog-scrollPaper > div > div.MuiDialogActions-root.MuiDialogActions-spacing > button.MuiButtonBase-root.MuiButton-root.MuiButton-text.jss450.MuiButton-textPrimary"));
        public IWebElement BtnModalBairroSalvar     => driver.FindElement(By.XPath("/html/body/div[3]/div[3]/div/div[3]/button[1]"));

        public IWebElement MensagemDeConfirmacao    => driver.FindElement(By.CssSelector(".Toastify__toast-body"));

        public void PreencherCpfCnpj(string Documento)
        {
            PreencherCampo(CampoCpfCnpj, Documento);
        }

        public void PreencherRG(string RG)
        {
            PreencherCampo(CampoRG, RG);
        }

        public void PreencherCamposData(string QualCampo, string DtEscolhida)
        {
            if (QualCampo == "Data de Nascimento")
            {
                PreencherCampoPeloJS("date", DtEscolhida, driver, CampoDtNasc);
            }
            else if (QualCampo == "Data de Emissão")
            {
                PreencherCampoPeloJS("dateEmissao", DtEscolhida, driver, CampoDtEmissao);
            }
            else if (QualCampo == "Data de Validade")
            {
                PreencherCampoPeloJS("dateValidade", DtEscolhida, driver, CampoDtValidade);
            } 
            else if (QualCampo == "Data de Validade ANTT")
            {
                PreencherCampoPeloJS("date-nomeRazaoSocial", DtEscolhida, driver, CampoDtValidadeAntt);
            }            
            //melhorar a implementação aqui em caso de erro

        }

        public void PreencherNome(string Nome)
        {
            PreencherCampo(CampoNomeRazaoSoc, Nome);
        }
        
        public void PreencherNomeMae(string NomeMae)
        {
            PreencherCampo(CampoNomeMae, NomeMae);
        }

        public void PreencherNumPIS(string NumPIS)
        {
            PreencherCampo(CampoNumPisInss, NumPIS);
        }

        public void PreencherTelefone(string Telefone)
        {
            PreencherCampo(CampoTelefone, Telefone);
        }

        public void PreencherCep(string Cep)
        {
            PreencherCampo(CampoCep, Cep);
        }

        public void PreencherLogradouro(string Logradouro)
        {
            PreencherCampo(CampoLogradouro, Logradouro);
        }

        public void PreencherNumeroLograd(string NumeroLograd)
        {
            PreencherCampo(CampoNumeroLogradouro, NumeroLograd);
        }

        public void PreencherComplemento(string Complemento)
        {
            PreencherCampo(CampoComplemento, Complemento);

        }

        public void PreencherPAMCARD(string PAMCARD)
        {
            PreencherCampo(CampoPAMCARD, PAMCARD);
        }

        public void PreencherAgencia(string Agencia)
        {
            PreencherCampo(CampoAgencia, Agencia);
        }

        public void PreencherOperacao(string Operacao)
        {
            PreencherCampo(CampoOperacao, Operacao);
        }

        public void PreencherNumConta(string NumConta)
        {
            PreencherCampo(CampoNumConta, NumConta);
        }

        public void PreencherCNH(string CNH)
        {
            PreencherCampo(CampoCNH, CNH);
        }

        public void AcionarBotaoSalvar()
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(20));
            ClicaUmaVez(BtnSalvar);
            wait.Until(ExpectedConditions.ElementIsVisible(By.CssSelector(".Toastify__toast-body")));
        }

        public void EscolherTipoPessoa()
        {
            SelectTipoPessoa.Click();
            driver.FindElement(By.CssSelector("#menu-cnpjCpf > div.MuiPaper-root.MuiMenu-paper.MuiPopover-paper.MuiPaper-elevation8.MuiPaper-rounded > ul > li:nth-child(2)")).Click();
        }

        public void PreencherNumeroAntt(string NumAntt)
        {
            PreencherCampo(CampoAntt, NumAntt);
        }

        public bool Verificacao(string TextoParaVerificar)
        {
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

        public void PreencherCampoBairro(string PreencherBairro, string Bairro)
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

            if (PreencherBairro == "Já Existente")
            {
                CampoBairroDiv.Click();
                CampoBairro.SendKeys(Bairro);
                //CampoBairro.SendKeys(Keys.Backspace);
                wait.Until(ExpectedConditions.TextToBePresentInElementValue(CampoBairro, Bairro));
                CampoBairro.SendKeys(Keys.Enter);
            }
            else if(PreencherBairro == "Novo Bairro")
            {
                CampoBairroDiv.Click();
                CampoBairro.SendKeys(Bairro);
                CampoBairro.SendKeys(Keys.Enter);
                BtnModalBairroSim.Click();
                CampoBairroModalBairro.SendKeys(Bairro);
                BtnModalBairroSalvar.Click();
            }
            
        }

        public void PreencherCampoCidade(string Cidade)
        {
            CampoCidadeDiv.Click();
            CampoCidade.SendKeys(Cidade);
            CampoCidade.SendKeys(Keys.Backspace);
            CampoCidade.SendKeys(Keys.Enter);
        }

        public void PreencherCampoUF(string UF)
        {
            CampoUFDiv.Click();
            CampoUF.SendKeys(UF);
            CampoUF.SendKeys(Keys.Enter);
        }

        public void EscolherBanco(string BancoEscolhido)
        {
            CampoBanco.Click();
            switch (BancoEscolhido)
            {
                case "Banco do Brasil":
                    driver.FindElement(By.CssSelector("#menu- > div.MuiPaper-root.MuiMenu-paper.MuiPopover-paper.MuiPaper-elevation8.MuiPaper-rounded > ul > li:nth-child(2)")).Click();
                    break;

                case "Banco do Nordeste":
                    driver.FindElement(By.CssSelector("#menu- > div.MuiPaper-root.MuiMenu-paper.MuiPopover-paper.MuiPaper-elevation8.MuiPaper-rounded > ul > li:nth-child(3)")).Click();
                    break;

                case "Banco Sant Meridional":
                    driver.FindElement(By.CssSelector("#menu- > div.MuiPaper-root.MuiMenu-paper.MuiPopover-paper.MuiPaper-elevation8.MuiPaper-rounded > ul > li:nth-child(4)")).Click();
                    break;

                case "Banco Banestes":
                    driver.FindElement(By.CssSelector("#menu- > div.MuiPaper-root.MuiMenu-paper.MuiPopover-paper.MuiPaper-elevation8.MuiPaper-rounded > ul > li:nth-child(5)")).Click();
                    break;

                case "Banco Banerj":
                    driver.FindElement(By.CssSelector("#menu- > div.MuiPaper-root.MuiMenu-paper.MuiPopover-paper.MuiPaper-elevation8.MuiPaper-rounded > ul > li:nth-child(6)")).Click();
                    break;

                case "Banco Santander":
                    driver.FindElement(By.CssSelector("#menu- > div.MuiPaper-root.MuiMenu-paper.MuiPopover-paper.MuiPaper-elevation8.MuiPaper-rounded > ul > li:nth-child(7)")).Click();
                    break;

                    case "Banco do Estado do Para":
                    driver.FindElement(By.CssSelector("#menu- > div.MuiPaper-root.MuiMenu-paper.MuiPopover-paper.MuiPaper-elevation8.MuiPaper-rounded > ul > li:nth-child(8)")).Click();
                    break;

                case "Banco Banrisul":
                    driver.FindElement(By.CssSelector("#menu- > div.MuiPaper-root.MuiMenu-paper.MuiPopover-paper.MuiPaper-elevation8.MuiPaper-rounded > ul > li:nth-child(9)")).Click();
                    break;

                case "Banco Inter":
                    driver.FindElement(By.CssSelector("#menu- > div.MuiPaper-root.MuiMenu-paper.MuiPopover-paper.MuiPaper-elevation8.MuiPaper-rounded > ul > li:nth-child(10)")).Click();
                    break;

                case "Banco Unicred":
                    driver.FindElement(By.CssSelector("#menu- > div.MuiPaper-root.MuiMenu-paper.MuiPopover-paper.MuiPaper-elevation8.MuiPaper-rounded > ul > li:nth-child(11)")).Click();
                    break;

                case "Bnaco Caixa Econimica":
                    driver.FindElement(By.CssSelector("#menu- > div.MuiPaper-root.MuiMenu-paper.MuiPopover-paper.MuiPaper-elevation8.MuiPaper-rounded > ul > li:nth-child(12)")).Click();
                    break;

                case "Banco BBM":
                    driver.FindElement(By.CssSelector("#menu- > div.MuiPaper-root.MuiMenu-paper.MuiPopover-paper.MuiPaper-elevation8.MuiPaper-rounded > ul > li:nth-child(13)")).Click();
                    break;

                case "Unicred do Brasil":
                    driver.FindElement(By.CssSelector("#menu- > div.MuiPaper-root.MuiMenu-paper.MuiPopover-paper.MuiPaper-elevation8.MuiPaper-rounded > ul > li:nth-child(14)")).Click();
                    break;

                case "Banco Nossa Caixa":
                    driver.FindElement(By.CssSelector("#menu- > div.MuiPaper-root.MuiMenu-paper.MuiPopover-paper.MuiPaper-elevation8.MuiPaper-rounded > ul > li:nth-child(15)")).Click();
                    break;

                case "Banco Bonsucesso":
                    driver.FindElement(By.CssSelector("#menu- > div.MuiPaper-root.MuiMenu-paper.MuiPopover-paper.MuiPaper-elevation8.MuiPaper-rounded > ul > li:nth-child(16)")).Click();
                    break;

                case "Banco Credit Agricole Brasil":
                    driver.FindElement(By.CssSelector("#menu- > div.MuiPaper-root.MuiMenu-paper.MuiPopover-paper.MuiPaper-elevation8.MuiPaper-rounded > ul > li:nth-child(17)")).Click();
                    break;

                case "Banco Bradesco":
                    driver.FindElement(By.CssSelector("#menu- > div.MuiPaper-root.MuiMenu-paper.MuiPopover-paper.MuiPaper-elevation8.MuiPaper-rounded > ul > li:nth-child(18)")).Click();
                    break;

                case "Banco ABC Brasil":
                    driver.FindElement(By.CssSelector("#menu- > div.MuiPaper-root.MuiMenu-paper.MuiPopover-paper.MuiPaper-elevation8.MuiPaper-rounded > ul > li:nth-child(19)")).Click();
                    break;

                case "Banco de Credito Nacional":
                    driver.FindElement(By.CssSelector("#menu- > div.MuiPaper-root.MuiMenu-paper.MuiPopover-paper.MuiPaper-elevation8.MuiPaper-rounded > ul > li:nth-child(20)")).Click();
                    break;
                    
                case "Banco BMG":
                    driver.FindElement(By.CssSelector("#menu- > div.MuiPaper-root.MuiMenu-paper.MuiPopover-paper.MuiPaper-elevation8.MuiPaper-rounded > ul > li:nth-child(21)")).Click();
                    break;
                    
                case "Banco BIC":
                    driver.FindElement(By.CssSelector("#menu- > div.MuiPaper-root.MuiMenu-paper.MuiPopover-paper.MuiPaper-elevation8.MuiPaper-rounded > ul > li:nth-child(22)")).Click();
                    break;
                    
                case "Banco Itau":
                    driver.FindElement(By.CssSelector("#menu- > div.MuiPaper-root.MuiMenu-paper.MuiPopover-paper.MuiPaper-elevation8.MuiPaper-rounded > ul > li:nth-child(23)")).Click();
                    break;
                    
                case "Banco Sudameris":
                    driver.FindElement(By.CssSelector("#menu- > div.MuiPaper-root.MuiMenu-paper.MuiPopover-paper.MuiPaper-elevation8.MuiPaper-rounded > ul > li:nth-child(24)")).Click();
                    break;
                    
                case "Banco Merc do Brasil":
                    driver.FindElement(By.CssSelector("#menu- > div.MuiPaper-root.MuiMenu-paper.MuiPopover-paper.MuiPaper-elevation8.MuiPaper-rounded > ul > li:nth-child(25)")).Click();
                    break;
                    
                case "Banco Merc Finasa":
                    driver.FindElement(By.CssSelector("#menu- > div.MuiPaper-root.MuiMenu-paper.MuiPopover-paper.MuiPaper-elevation8.MuiPaper-rounded > ul > li:nth-child(26)")).Click();
                    break;
                    
                case "Banco HSBC":
                    driver.FindElement(By.CssSelector("#menu- > div.MuiPaper-root.MuiMenu-paper.MuiPopover-paper.MuiPaper-elevation8.MuiPaper-rounded > ul > li:nth-child(27)")).Click();
                    break;
                    
                case "Banco Unibanco":
                    driver.FindElement(By.CssSelector("#menu- > div.MuiPaper-root.MuiMenu-paper.MuiPopover-paper.MuiPaper-elevation8.MuiPaper-rounded > ul > li:nth-child(28)")).Click();
                    break;
                    
                case "Banco Safra":
                    driver.FindElement(By.CssSelector("#menu- > div.MuiPaper-root.MuiMenu-paper.MuiPopover-paper.MuiPaper-elevation8.MuiPaper-rounded > ul > li:nth-child(29)")).Click();
                    break;                    
                    
                case "Banco Rural":
                    driver.FindElement(By.CssSelector("#menu- > div.MuiPaper-root.MuiMenu-paper.MuiPopover-paper.MuiPaper-elevation8.MuiPaper-rounded > ul > li:nth-child(30)")).Click();
                    break;                    
                    
                case "Banco Bank Boston":
                    driver.FindElement(By.CssSelector("#menu- > div.MuiPaper-root.MuiMenu-paper.MuiPopover-paper.MuiPaper-elevation8.MuiPaper-rounded > ul > li:nth-child(31)")).Click();
                    break;                    
                    
                case "Banco VR":
                    driver.FindElement(By.CssSelector("#menu- > div.MuiPaper-root.MuiMenu-paper.MuiPopover-paper.MuiPaper-elevation8.MuiPaper-rounded > ul > li:nth-child(32)")).Click();
                    break;                    
                    
                case "Banco Bilbao Viscaya":
                    driver.FindElement(By.CssSelector("#menu- > div.MuiPaper-root.MuiMenu-paper.MuiPopover-paper.MuiPaper-elevation8.MuiPaper-rounded > ul > li:nth-child(33)")).Click();
                    break;                    
                    
                case "Banco Pine":
                    driver.FindElement(By.CssSelector("#menu- > div.MuiPaper-root.MuiMenu-paper.MuiPopover-paper.MuiPaper-elevation8.MuiPaper-rounded > ul > li:nth-child(34)")).Click();
                    break;                    
                    
                case "Banco Votorantim":
                    driver.FindElement(By.CssSelector("#menu- > div.MuiPaper-root.MuiMenu-paper.MuiPopover-paper.MuiPaper-elevation8.MuiPaper-rounded > ul > li:nth-child(35)")).Click();
                    break;                    
                    
                case "Banco Citibank":
                    driver.FindElement(By.CssSelector("#menu- > div.MuiPaper-root.MuiMenu-paper.MuiPopover-paper.MuiPaper-elevation8.MuiPaper-rounded > ul > li:nth-child(36)")).Click();
                    break;                    
                    
                case "Banco Coop Sicredi":
                    driver.FindElement(By.CssSelector("#menu- > div.MuiPaper-root.MuiMenu-paper.MuiPopover-paper.MuiPaper-elevation8.MuiPaper-rounded > ul > li:nth-child(37)")).Click();
                    break;                    
                    
                case "Banco BNP":
                    driver.FindElement(By.CssSelector("#menu- > div.MuiPaper-root.MuiMenu-paper.MuiPopover-paper.MuiPaper-elevation8.MuiPaper-rounded > ul > li:nth-child(38)")).Click();
                    break;                    
                    
                case "Banco SICOOB":
                    driver.FindElement(By.CssSelector("#menu- > div.MuiPaper-root.MuiMenu-paper.MuiPopover-paper.MuiPaper-elevation8.MuiPaper-rounded > ul > li:nth-child(39)")).Click();
                    
                    break;
                                        
                default:
                    break;


            }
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

        public void EscolherTipoLogradouro(string TipoLogradouro)
        {
            CampoTipoLogradouro.Click();
            switch (TipoLogradouro)
            {
                case "Aeroporto":
                    driver.FindElement(By.CssSelector("div.MuiPaper - root:nth - child(3) > ul:nth - child(1) > li:nth - child(2)")).Click();                    
                    break;
                    
                case "Alameda":
                    driver.FindElement(By.CssSelector("div.MuiPaper-root:nth-child(3) > ul:nth-child(1) > li:nth-child(3)")).Click();
                    break;
                    
                case "Área":
                    driver.FindElement(By.CssSelector("div.MuiPaper-root:nth-child(3) > ul:nth-child(1) > li:nth-child(4)")).Click();
                    break;
                    
                case "Avenida":
                    driver.FindElement(By.CssSelector("li.MuiButtonBase-root:nth-child(5)")).Click();
                    break;
                    
                case "Campo":
                    driver.FindElement(By.CssSelector("li.MuiButtonBase-root:nth-child(6)")).Click();
                    break;
                    
                case "Chácara":
                    driver.FindElement(By.CssSelector("li.MuiButtonBase-root:nth-child(7)")).Click();
                    break;
                    
                case "Colônia":
                    driver.FindElement(By.CssSelector("li.MuiButtonBase-root:nth-child(8)")).Click();
                    break;
                    
                case "Condomínio":
                    driver.FindElement(By.CssSelector("li.MuiButtonBase-root:nth-child(9)")).Click();
                    break;
                    
                case "Conjunto":
                    driver.FindElement(By.CssSelector("li.MuiButtonBase-root:nth-child(10)")).Click();
                    break;
                    
                case "Distrito":
                    driver.FindElement(By.CssSelector("li.MuiButtonBase-root:nth-child(11)")).Click();
                    break;
                    
                case "Esplanada":
                    driver.FindElement(By.CssSelector("li.MuiButtonBase-root:nth-child(12)")).Click();
                    break;
                    
                case "Estação":
                    driver.FindElement(By.CssSelector("li.MuiButtonBase-root:nth-child(13)")).Click();
                    break;
                    
                case "Estrada":
                    driver.FindElement(By.CssSelector("li.MuiButtonBase-root:nth-child(14)")).Click();
                    break;
                    
                case "Favela":
                    driver.FindElement(By.CssSelector("li.MuiButtonBase-root:nth-child(15)")).Click();
                    break;
                    
                case "Fazenda":
                    driver.FindElement(By.CssSelector("li.MuiButtonBase-root:nth-child(16)")).Click();
                    break;
                    
                case "Feira":
                    driver.FindElement(By.CssSelector("li.MuiButtonBase-root:nth-child(17)")).Click();
                    break;
                    
                case "Jardim":
                    driver.FindElement(By.CssSelector("li.MuiButtonBase-root:nth-child(18)")).Click();
                    break;
                    
                case "Ladeira":
                    driver.FindElement(By.CssSelector("li.MuiButtonBase-root:nth-child(19)")).Click();
                    break;
                    
                case "Lago":
                    driver.FindElement(By.CssSelector("li.MuiButtonBase-root:nth-child(20)")).Click();
                    break;
                    
                case "Lagoa":
                    driver.FindElement(By.CssSelector("li.MuiButtonBase-root:nth-child(21)")).Click();
                    break;
                    
                case "Largo":
                    driver.FindElement(By.CssSelector("li.MuiButtonBase-root:nth-child(22)")).Click();
                    break;
                    
                case "Loteamento":
                    driver.FindElement(By.CssSelector("li.MuiButtonBase-root:nth-child(23)")).Click();
                    break;
                    
                case "Morro":
                    driver.FindElement(By.CssSelector("li.MuiButtonBase-root:nth-child(24)")).Click();
                    break;
                    
                case "Outros":
                    driver.FindElement(By.CssSelector("li.MuiButtonBase-root:nth-child(25)")).Click();
                    break;
                    
                case "Parque":
                    driver.FindElement(By.CssSelector("li.MuiButtonBase-root:nth-child(26)")).Click();
                    break;
                    
                case "Passarela":
                    driver.FindElement(By.CssSelector("li.MuiButtonBase-root:nth-child(27)")).Click();
                    break;
                    
                case "Pátio":
                    driver.FindElement(By.CssSelector("li.MuiButtonBase-root:nth-child(28)")).Click();
                    break;
                    
                case "Praça":
                    driver.FindElement(By.CssSelector("li.MuiButtonBase-root:nth-child(29)")).Click();
                    break;
                    
                case "Quadra":
                    driver.FindElement(By.CssSelector("li.MuiButtonBase-root:nth-child(30)")).Click();
                    break;
                    
                case "Recanto":
                    driver.FindElement(By.CssSelector("li.MuiButtonBase-root:nth-child(31)")).Click();
                    break;
                    
                case "Residencial":
                    driver.FindElement(By.CssSelector("li.MuiButtonBase-root:nth-child(32)")).Click();
                    break;
                    
                case "Rodovia":
                    driver.FindElement(By.CssSelector("li.MuiButtonBase-root:nth-child(33)")).Click();
                    break;
                    
                case "Setor":
                    driver.FindElement(By.CssSelector("li.MuiButtonBase-root:nth-child(35)")).Click();
                    break;
                    
                case "Sítio":
                    driver.FindElement(By.CssSelector("li.MuiButtonBase-root:nth-child(36)")).Click();
                    break;
                    
                case "Travessa":
                    driver.FindElement(By.CssSelector("li.MuiButtonBase-root:nth-child(37)")).Click();
                    break;
                     
                case "Trecho":
                    driver.FindElement(By.CssSelector("li.MuiButtonBase-root:nth-child(38)")).Click();
                    break;
                     
                case "Trevo":
                    driver.FindElement(By.CssSelector("li.MuiButtonBase-root:nth-child(39)")).Click();
                    break;
                     
                case "Vale":
                    driver.FindElement(By.CssSelector("li.MuiButtonBase-root:nth-child(40)")).Click();
                    break;
                     
                case "Vereda":
                    driver.FindElement(By.CssSelector("li.MuiButtonBase-root:nth-child(41)")).Click();
                    break;
                     
                case "Via":
                    driver.FindElement(By.CssSelector("li.MuiButtonBase-root:nth-child(42)")).Click();
                    break;
                     
                case "Viaduto":
                    driver.FindElement(By.CssSelector("li.MuiButtonBase-root:nth-child(43)")).Click();
                    break;
                     
                case "Viela":
                    driver.FindElement(By.CssSelector("li.MuiButtonBase-root:nth-child(44)")).Click();
                    break;
                     
                case "Vila":
                    driver.FindElement(By.CssSelector("li.MuiButtonBase-root:nth-child(45)")).Click();
                    break;
                     
                case "Praia":
                    driver.FindElement(By.CssSelector("li.MuiButtonBase-root:nth-child(46)")).Click();
                    break;
                     
                case "Núcleo":
                    driver.FindElement(By.CssSelector("li.MuiButtonBase-root:nth-child(47)")).Click();
                    break;
                     
                case "Calçada":
                    driver.FindElement(By.CssSelector("li.MuiButtonBase-root:nth-child(48)")).Click();
                    break;
                    
                default:
                    //Rua
                    driver.FindElement(By.CssSelector("li.MuiButtonBase-root:nth-child(34)")).Click();
                    break;
                    
            }

        }

        public void AcionarCheckBox()
        {
            ClicaUmaVez(CheckBoxProprietario);
        }

        public void AcionarBotaoSalvarModalCNH()
        {
            ClicaUmaVez(BtnAnexarModalSalvar);
        }

    }
}