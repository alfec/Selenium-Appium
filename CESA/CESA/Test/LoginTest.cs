using CESA.PageObject;
using CESA.Util;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using System.Threading;

namespace CESA.Test
{
    [TestClass]
    public class LoginTest
    {
        private static IWebDriver driver;
        private Conexao Conexao = new Conexao(driver);
        private CDULoginPage Login;

        [TestInitialize]
        public void ConfiguracaoInicial()
        {
            driver = Conexao.ConectarIWebDriver(driver);
            Login = new CDULoginPage(driver);
        }

        [TestMethod]
        [TestCategory("Fluxo Principal")]
        public void FazerLoginNoSistema()
        {
            Login.LoginSucesso("andre.carvalho", "1573ALfc=");
            Assert.IsTrue(Login.Verificacao("andre.carvalho"));
        }

        [TestMethod]
        [TestCategory("Fluxo Alternativo")]
        public void VerificarAlterarSenha()
        {
            Login.EsqueciSenha();
            Login.EsqueciSenhaTrocarSenha("78498642043");
            Assert.IsTrue(Login.Verificacao("E-mail para alteração de senha enviado com sucesso!"));
        }

        [TestCleanup]
        public void Encerrar()
        {
            driver.Close();
            driver.Quit();
        }

    }
}
