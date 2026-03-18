using CESA.PageObject;
using CESA.Util;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;

namespace CESA.Test
{
    [TestClass]
    public class PesquisarUsuarioTest
    {
        private static IWebDriver driver;
        private Conexao conexao = new Conexao(driver);
        CDUManterUsuarioPesquisarPage pesquisar;

        [TestInitialize]
        public void ConfiguracaoInicial()
        {
            driver = conexao.ConectarIWebDriver(driver);
            CDULoginPage login = new CDULoginPage(driver);
            DashboardPage navegaMenu = new DashboardPage(driver);
            pesquisar = new CDUManterUsuarioPesquisarPage(driver);

            login.LoginSucesso("andre.carvalho", "1573ALfc=");
            navegaMenu.AcionarItemMenu("Manter Usuário");
        }
        
        [TestMethod]
        [TestCategory("Fluxo Principal"), Priority(1)]
        public void PesquisarPorCPF()
        {
            pesquisar.PesquisarPorCPF("730.675.897-77");
            Assert.IsTrue(pesquisar.Verificacao("730.675.897-77", "Tabela"));
        }

        [TestMethod]
        [TestCategory("Fluxo Principal")]
        public void PesquisarPorNome()
        {
            pesquisar.PesquisarPorNome("Andre");
            Assert.IsTrue(pesquisar.Verificacao("Andre", "Tabela"));
        }

        [TestMethod]
        [TestCategory("Fluxo Principal")]
        public void PesquisarPorSituacao()
        {
            pesquisar.PesquisarPorSituação("Ativo");
            Assert.IsTrue(pesquisar.Verificacao("Sim", "Tabela"));

            pesquisar.PesquisarPorSituação("Inativo");
            Assert.IsTrue(pesquisar.Verificacao("Não", "Tabela"));
        }

        [TestMethod]
        [TestCategory("Fluxo Principal")]
        public void PesquisarPorEmpresa()
        {
            pesquisar.PesquisarPorEmpresa("LAFARGEHOLCIM (BRASIL) S A");
            Assert.IsFalse(pesquisar.Verificacao("Nenhum resultado encontrado", "Tabela"));
        }

        [TestMethod]
        [TestCategory("Fluxo Alternativo")]
        public void LimparCampos()
        {
            string cpf = "730.675.897-77";
            string nome = "Douglas";
            string empresa = "LAFARGEHOLCIM (BRASIL) S A";
            string situacao = "Ativo";

            Assert.IsTrue(pesquisar.LimparCamposPesquisa(cpf, nome, empresa, situacao));
        }

        [TestCleanup]
        public void Encerrar()
        {
            driver.Close();
        }
    }
}
