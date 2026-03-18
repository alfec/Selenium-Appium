using CESA.PageObject;
using CESA.Util;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;

namespace CESA.Test
{
    [TestClass]
    public class ManterUsuarioTest
    {
        private static IWebDriver driver;
        private Conexao conexao = new Conexao(driver);
        private CDULoginPage login;
        private CDUManterUsuarioPesquisarPage pesquisar;
        private DashboardPage navegaMenu;
        private CDUManterUsuarioCadastrarPage cadastrar;

        [TestInitialize]
        public void ConfiguracaoInicial()
        {
            driver = conexao.ConectarIWebDriver(driver);
            login = new CDULoginPage(driver);
            pesquisar = new CDUManterUsuarioPesquisarPage(driver);
            navegaMenu = new DashboardPage(driver);
            cadastrar = new CDUManterUsuarioCadastrarPage(driver);

            login.LoginSucesso("andre.carvalho", "1573ALfc=");
            navegaMenu.AcionarItemMenu("Manter Usuário");
            pesquisar.AcionarBtnNovo();
        }

        [TestMethod]
        [TestCategory("Fluxo Principal")]
        public void ManterUsuario()
        {
            string Cpf = GerarRandom.GerarCpf();
            string Nome = GerarRandom.GerarNome(5);
            string Telefone = GerarRandom.GerarTelefone("Celular");
            string Email = GerarRandom.GerarEamil(Nome);
            string Perfil = "Cliente";
            string Situacao = "Ativo";
            string Usuario = GerarRandom.GerarUsuario(Nome);
            string Senha = GerarRandom.GerarSenha();
            string Empresa = "LAFARGEHOLCIM (BRASIL) S A";

            pesquisar = cadastrar.CadastrarUsuaio(Cpf, Nome, Telefone, Email, Perfil, Situacao, Usuario, Senha, Empresa);
            Assert.IsTrue(pesquisar.Verificacao("Usuário criado com sucesso.", "alert Usuario Criado"));
        }

        [TestCleanup]
        public void Encerrar()
        {
            driver.Close();
        }
    }
}
