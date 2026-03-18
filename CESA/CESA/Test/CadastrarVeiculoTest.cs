using CESA.PageObject;
using CESA.Util;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using System.Threading;

namespace CESA.Test
{
    [TestClass]
    public class CadastrarVeiculoTest : GerarRandom
    {
        private static IWebDriver driver;
        private Conexao Conexao = new Conexao(driver);
        private CDULoginPage Login;
        private DashboardPage NavegaMenu;
        private CDUCadastroVeiculoPage Cadastrar;

        [TestInitialize]
        public void ConfiguracaoInicial()
        {
            driver = Conexao.ConectarIWebDriver(driver);
            Login = new CDULoginPage(driver);
            NavegaMenu = new DashboardPage(driver);
            Cadastrar = new CDUCadastroVeiculoPage(driver);

            Login.LoginSucesso("andre.carvalho", "1573ALfc=");
            NavegaMenu.AcionarItemMenu("Cadastrar - Veículo");
        }

        [TestMethod]
        [TestCategory("Fluxo Principal")]
        public void CadastrarNovoVeiculo()
        {
            Cadastrar.PreencherPlaca(GerarPlaca());
            Cadastrar.PreencherRenavam(GerarNumerosAleatorios("Renavam"));
            Cadastrar.PreencherChassi(GerarChassi(driver));
            Cadastrar.PreencherAnoFabricacao(GerarNumerosAleatorios("Ano de Fabricação"));
            Cadastrar.PreencherCor(EscolherCor());
            Cadastrar.PreencerTipoVeiculo(EscolherTipoVeiculo());
            Cadastrar.PreencherTipoCorreceria(EscolherTipoCarroceria());
            Cadastrar.PreencherUfCidade("MG", "Belo Horizonte");
            Cadastrar.EscolherEPreencherTipoEDocumentoPessoa("Proprietário", "Pessoa Fisica", "23106352000");
            Cadastrar.EscolherEPreencherTipoEDocumentoPessoa("Beneficiário", "Pessoa Fisica", "23106352000");
            Cadastrar.AdicionarArquivoAnexo("C:\\projetos\\CESA\\moria.jpg", GerarNumerosAleatorios("Exercício/Ano Licenciamento"));
            Cadastrar.AcionarBotaoSalvar();
            Assert.IsTrue(Cadastrar.Verificacao("Registro incluído com sucesso."));
        }

        [TestCleanup]
        public void Encerrar()
        {
            driver.Close();
            driver.Quit();
        }
    }
}
