using CESA.PageObject;
using CESA.Util;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using System.Threading;

namespace CESA.Test
{
    [TestClass]
    public class CadastrarPessoaTest : GerarRandom
    {
        private static IWebDriver driver;
        private Conexao Conexao = new Conexao(driver);
        private CDULoginPage Login;
        private DashboardPage NavegaMenu;
        private CDUCadastrarPessoaPage CadastrarPessoa;

        [TestInitialize]
        public void ConfiguracaoInicial()
        {
            driver = Conexao.ConectarIWebDriver(driver);
            Login = new CDULoginPage(driver);
            NavegaMenu = new DashboardPage(driver);
            CadastrarPessoa = new CDUCadastrarPessoaPage(driver);

            Login.LoginSucesso("andre.carvalho", "1573ALfc=");
            NavegaMenu.AcionarItemMenu("Cadastrar - Pessoa");
        }

        [TestMethod]
        [TestCategory("Fluxo Principal")]
        public void RealizarCadastroNovaPessoaFisica()
        {
            CadastrarPessoa.PreencherCpfCnpj(GerarCpf());
            CadastrarPessoa.PreencherRG(GerarNumerosAleatorios("RG"));
            CadastrarPessoa.PreencherCamposData("Data de Nascimento", "1994-03-13");
            CadastrarPessoa.PreencherNome(GerarNome(5));
            CadastrarPessoa.PreencherNomeMae(GerarNome(4));
            CadastrarPessoa.PreencherNumPIS(GerarNumerosAleatorios("NumPisInss"));
            CadastrarPessoa.PreencherTelefone(GerarTelefone("Celular"));
            CadastrarPessoa.PreencherCep("31310-290");
            CadastrarPessoa.EscolherTipoLogradouro("Avenida");
            CadastrarPessoa.PreencherLogradouro("Avenida Mustafar");
            CadastrarPessoa.PreencherNumeroLograd("3");
            CadastrarPessoa.PreencherComplemento("bloco 1");
            CadastrarPessoa.PreencherCampoUF("MG");
            CadastrarPessoa.PreencherCampoCidade("Belo Horizonte");
            CadastrarPessoa.PreencherCampoBairro("Já Existente", "Santa Amelia");
            CadastrarPessoa.PreencherPAMCARD(GerarNumerosAleatorios("PAMCARD"));
            CadastrarPessoa.EscolherBanco("Banco Santander");
            CadastrarPessoa.PreencherAgencia("1022");
            CadastrarPessoa.PreencherOperacao("01");
            CadastrarPessoa.PreencherNumConta("66123546");
            CadastrarPessoa.EscolherArquivoAnexo("C:\\projetos\\CESA\\moria.jpg");
            CadastrarPessoa.PreencherCNH(GerarNumerosAleatorios("CNH"));
            CadastrarPessoa.EscolherCategoriaCnh("B");
            CadastrarPessoa.PreencherCamposData("Data de Emissão", "2019-03-13");
            CadastrarPessoa.PreencherCamposData("Data de Validade", "2025-03-13");
            CadastrarPessoa.AcionarBotaoSalvarModalCNH();
            CadastrarPessoa.AcionarBotaoSalvar();

            Assert.IsTrue(CadastrarPessoa.Verificacao("Registro Incluído com Sucesso."));
        }

        [TestMethod]
        [TestCategory("Fluxo Principal")]
        public void RealizarCadastroNovaPessoaJuridica()
        {
            CadastrarPessoa.EscolherTipoPessoa();
            CadastrarPessoa.PreencherCpfCnpj(GerarCNPJ());
            CadastrarPessoa.PreencherNome(GerarNome(5));
            CadastrarPessoa.PreencherTelefone(GerarTelefone("Celular"));
            CadastrarPessoa.AcionarCheckBox();
            CadastrarPessoa.PreencherNumeroAntt(GerarNumerosAleatorios("ANTT"));
            CadastrarPessoa.PreencherCamposData("Data de Validade ANTT", "2021-10-10");
            CadastrarPessoa.PreencherCep("31310-300");
            CadastrarPessoa.EscolherTipoLogradouro("Avenida");
            CadastrarPessoa.PreencherLogradouro("Avenida Dagobah");
            CadastrarPessoa.PreencherNumeroLograd("3");
            CadastrarPessoa.PreencherComplemento("bloco 1");
            CadastrarPessoa.PreencherCampoCidade("Belo Horizonte");
            CadastrarPessoa.PreencherCampoBairro("Já Existente", "PAMPULHA");
            CadastrarPessoa.PreencherPAMCARD(GerarNumerosAleatorios("PAMCARD"));
            CadastrarPessoa.EscolherBanco("Banco Santander");
            CadastrarPessoa.PreencherAgencia("1022");
            CadastrarPessoa.PreencherOperacao("01");
            CadastrarPessoa.PreencherNumConta("66123546");
            CadastrarPessoa.EscolherArquivoAnexo("C:\\projetos\\CESA\\moria.jpg");
            CadastrarPessoa.PreencherCNH(GerarNumerosAleatorios("CNH"));
            CadastrarPessoa.EscolherCategoriaCnh("D");
            CadastrarPessoa.PreencherCamposData("Data de Emissão", "2019-03-13");
            CadastrarPessoa.PreencherCamposData("Data de Validade", "2025-03-13");
            CadastrarPessoa.AcionarBotaoSalvarModalCNH();
            CadastrarPessoa.AcionarBotaoSalvar();

            Assert.IsTrue(CadastrarPessoa.Verificacao("Registro Incluído com Sucesso."));
        }

        [TestMethod]
        [TestCategory("Fluxo Alternativo")]
        public void CadastrarBairro()
        {
            CadastrarPessoa.PreencherCep("31310-230");
            CadastrarPessoa.EscolherTipoLogradouro("Avenida");
            CadastrarPessoa.PreencherLogradouro("Avenida Endor");
            CadastrarPessoa.PreencherNumeroLograd("3");
            CadastrarPessoa.PreencherComplemento("bloco 1");
            CadastrarPessoa.PreencherCampoCidade("Belo Horizonte");
            CadastrarPessoa.PreencherCampoBairro("Novo Bairro", GerarNome(4));
            Assert.IsTrue(CadastrarPessoa.Verificacao("Bairro cadastrado com sucesso."));
        }

        [TestCleanup]
        public void Encerrar()
        {
            driver.Close();
            driver.Quit();
        }
    
    }
}
