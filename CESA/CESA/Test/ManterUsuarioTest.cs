using CESA.PageObject;
using CESA.Util;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using System.Threading;

namespace CESA.Test
{
    [TestClass]
    public class ManterUsuarioTest : GerarRandom
    {
        private static IWebDriver driver;
        private Conexao Conexao = new Conexao(driver);
        private CDULoginPage Login;
        private CDUManterUsuarioPesquisarPage Pesquisar;
        private DashboardPage NavegaMenu;
        private CDUManterUsuarioCadastrarPage Cadastrar;

        [TestInitialize]
        public void ConfiguracaoInicial()
        {
            driver = Conexao.ConectarIWebDriver(driver);
            Login = new CDULoginPage(driver);
            Pesquisar = new CDUManterUsuarioPesquisarPage(driver);
            NavegaMenu = new DashboardPage(driver);
            Cadastrar = new CDUManterUsuarioCadastrarPage(driver);

            Login.LoginSucesso("andre.carvalho", "1573ALfc=");
            NavegaMenu.AcionarItemMenu("Manter Usuário");
            Pesquisar.AcionarBtnNovo();
        }

        [TestMethod]
        [TestCategory("Fluxo Principal")]
        public void ManterUsuario()
        {
            string Nome = GerarNome(5);
            Cadastrar.PreencherCpf(GerarCpf());
            Cadastrar.PreencherNome(Nome); 
            Cadastrar.PreencherTelefone(GerarTelefone("Celular"));
            Cadastrar.PreencherEmail(GerarEmail(Nome));
            Cadastrar.EscolherPerfil("Cliente");
            Cadastrar.EscolherSituacao("Ativo");
            Cadastrar.PreencherUsuario(GerarUsuario(Nome));
            Cadastrar.PreencherSenha(GerarSenha());
            Cadastrar.PreencherCampoEmpresa("LAFARGEHOLCIM (BRASIL) S A");
            Cadastrar.AcionarBtnSalvar();

            Assert.IsTrue(Pesquisar.Verificacao("Usuário criado com sucesso.", "alert Usuario Criado"));
        }
        
        [TestCleanup]
        public void Encerrar()
        {
            driver.Close();
            driver.Quit();
        }
    }
}
