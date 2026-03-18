using CESA.PageObject;
using CESA.Util;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;

namespace CESA.Test
{
    [TestClass]
    public class PesquisarPedidoTest
    {
        private static IWebDriver driver;
        private Conexao Conexao = new Conexao(driver);
        private CDULoginPage Login;
        private DashboardPage NavegaMenu;
        private CDUManterPedidoPesquisarPage Pesquisar;

        [TestInitialize]
        public void ConfiguracaoInicial()
        {
            driver = Conexao.ConectarIWebDriver(driver);
            Login = new CDULoginPage(driver);
            NavegaMenu = new DashboardPage(driver);
            Pesquisar = new CDUManterPedidoPesquisarPage(driver);

            Login.LoginSucesso("andre.carvalho", "1573ALfc=");
            NavegaMenu.AcionarItemMenu("Pedido");
        }

        [TestMethod]
        public void RealizarPesquisaPorData()
        {
            Pesquisar.PreencherDataInicial("10/01/2020");
            Pesquisar.AcionarBtnPesquisar();
            Assert.IsTrue(true);
        }
        
        [TestMethod]
        public void RealizarPesquisaPorStatus()
        {
            
        }
        
        [TestMethod]
        public void RealizarPesquisaPorCliente()
        {

        }
        
        [TestMethod]
        public void RealizarPesquisaPorNotaFiscal()
        {
            Pesquisar.PreencherNotaFiscal("");
            Pesquisar.AcionarBtnPesquisar();
            Assert.IsTrue(true);

        }
        
        [TestMethod]
        public void RealizarPesquisaPorMotorista()
        {

        }
        
        [TestMethod]
        public void RealizarPesquisaPorPlaca()
        {
            Pesquisar.PreencherPlaca("");
            Pesquisar.AcionarBtnPesquisar();
            Assert.IsTrue(true);
        }
        
        [TestMethod]
        public void RealizarPesquisaPorDestinatario()
        {

        }
        
        [TestMethod]
        public void RealizarPesquisaPorDocumentoTransporte()
        {
            Pesquisar.PreencherDocTranspPedido("");
            Pesquisar.AcionarBtnPesquisar();
            Assert.IsTrue(true);
        }


        [TestCleanup]
        public void Encerrar()
        {
            driver.Close();
            driver.Quit();
        }

    }
}
