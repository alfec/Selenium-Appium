using CESA.PageObject;
using CESA.Util;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;


namespace CESA.Test
{
    [TestClass]
    public class CadastrarVeiculoTest
    {
        private static IWebDriver driver;
        private Conexao conexao = new Conexao(driver);
        private CDULoginPage login;
        private DashboardPage navegaMenu;
        private CDUCadastroVeiculoPage cadastrar;

        [TestInitialize]
        public void ConfiguracaoInicial()
        {
            driver = conexao.ConectarIWebDriver(driver);
            login = new CDULoginPage(driver);
            navegaMenu = new DashboardPage(driver);
            cadastrar = new CDUCadastroVeiculoPage(driver);

            login.LoginSucesso("andre.carvalho", "1573ALfc=");
            navegaMenu.AcionarItemMenu("Cadastrar - Veículo");
        }

        [TestMethod]
        public void CadastrarNovoVeiculo()
        {
            string Placa = GerarRandom.GerarPlaca();
            string Renavam = GerarRandom.GerarNumerosAleatorios("Renavam");
            string Chassi = GerarRandom.GerarChassi(driver);
            string AnoFabric = GerarRandom.GerarNumerosAleatorios("Ano de Fabricação");
            string Cor = GerarRandom.EscolherCor();
            string TipoVeiculo = GerarRandom.EscolherTipoVeiculo();
            string TipoCarroceria = GerarRandom.EscolherTipoCarroceria();
            string UF = "MG";
            string Cidade = "Belo Horizonte";
            string CpfProprietario = "81545622868";
            string CpfBeneficiario = "81545622868";
            string CaminhoAnexo = "C:\\projetos\\CESA\\moria.jpg";
            string ExercAnoLicen = GerarRandom.GerarNumerosAleatorios("Exercício/Ano Licenciamento");
            navegaMenu = cadastrar.CadastrarVeiculo(Placa, Renavam, Chassi, AnoFabric, Cor, TipoVeiculo, TipoCarroceria, UF,
                                        Cidade, CpfProprietario, CpfBeneficiario, CaminhoAnexo, ExercAnoLicen);

            Assert.IsTrue(navegaMenu.Verificacao("Registro incluído com sucesso."));
        }

        [TestCleanup]
        public void Encerrar()
        {
            driver.Close();
        }
    }
}
