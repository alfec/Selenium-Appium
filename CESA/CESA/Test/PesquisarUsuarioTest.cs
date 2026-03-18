using CESA.PageObject;
using CESA.Util;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using System.Threading;

namespace CESA.Test
{
    [TestClass]
    public class PesquisarUsuarioTest
    {
        private static IWebDriver driver;
        private Conexao Conexao = new Conexao(driver);
        private CDUManterUsuarioPesquisarPage Pesquisar;
        private DashboardPage NavegaMenu;
        private CDULoginPage Login;

        [TestInitialize]
        public void ConfiguracaoInicial()
        {
            driver = Conexao.ConectarIWebDriver(driver);
            Login = new CDULoginPage(driver);
            NavegaMenu = new DashboardPage(driver);
            Pesquisar = new CDUManterUsuarioPesquisarPage(driver);

            Login.LoginSucesso("andre.carvalho", "1573ALfc=");
            NavegaMenu.AcionarItemMenu("Manter Usuário");
        }
        
        [TestMethod]
        [TestCategory("Fluxo Principal"), Priority(1)]
        public void PesquisarPorCPF()
        {
            Pesquisar.PesquisarPorCpf("730.675.897-77");
            Assert.IsTrue(Pesquisar.Verificacao("730.675.897-77", "Tabela"));
        }

        [TestMethod]
        [TestCategory("Fluxo Principal")]
        public void PesquisarPorNome()
        {
            Pesquisar.PesquisarPorNome("Andre");
            Assert.IsTrue(Pesquisar.Verificacao("Andre", "Tabela"));
        }

        [TestMethod]
        [TestCategory("Fluxo Principal")]
        public void PesquisarPorSituacao()
        {
            Pesquisar.PesquisarPorSituação("Ativo");
            Assert.IsTrue(Pesquisar.Verificacao("Sim", "Tabela"));

            Pesquisar.PesquisarPorSituação("Inativo");
            Assert.IsTrue(Pesquisar.Verificacao("Não", "Tabela"));
        }

        [TestMethod]
        [TestCategory("Fluxo Principal")]
        public void PesquisarPorEmpresa()
        {
            Pesquisar.PesquisarPorEmpresa("JJCP");
            Assert.IsTrue(Pesquisar.Verificacao("Nenhum resultado encontrado", "Tabela"));
        }

        [TestMethod]
        [TestCategory("Fluxo Alternativo")]
        public void LimparCampos()
        {
            string Cpf = "730.675.897-77";
            string Nome = "Douglas";
            string Empresa = "LAFARGEHOLCIM (BRASIL) S A";
            string Situacao = "Ativo";

            Assert.IsTrue(Pesquisar.LimparCamposPesquisa(Cpf, Nome, Empresa, Situacao));
        }

        [TestCleanup]
        public void Encerrar()
        {
            driver.Close();
            driver.Quit();
        }
    }
}
