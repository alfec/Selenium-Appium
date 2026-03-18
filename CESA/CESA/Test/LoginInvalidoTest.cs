using CESA.PageObject;
using CESA.Util;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;

namespace CESA.Test
{
    [TestClass]
    public class LoginInvalidoTest
    {
        private static IWebDriver driver;
        private Conexao Conexao = new Conexao(driver);
        CDULoginPage Login;

        [TestInitialize]
        public void ConfiguracaoInicial()
        {
            driver = Conexao.ConectarIWebDriver(driver);
            Login = new CDULoginPage(driver);
        }

        [TestMethod]
        [TestCategory("Fluxo Alternativo")]
        public void LogarComSenhaEmBranco()
        {
            Login.LogarSenhaBranco("andre.carvalho");
            Assert.IsTrue(Login.Verificacao("O campo senha é obrigatório."));
        }

        [TestMethod]
        [TestCategory("Fluxo Alternativo")]
        public void LogarComUsuarioEmBranco()
        {
            Login.LogarUserBranco("1573ALfc+");
            Assert.IsTrue(Login.Verificacao("O campo Login é obrigatório."));
        }
                
        [TestMethod]
        [TestCategory("Fluxo Alternativo")]
        public void LogarComUsuarioIncorreto()
        {
            Login.LogarUserIncorreto("andre.carvalh", "1573ALfc+");
            Assert.IsTrue(Login.Verificacao("Login ou Senha incorretos"));
        }
        
        [TestMethod]
        [TestCategory("Fluxo Alternativo")]
        public void LogarComSenhaIncorreta()
        {
            Login.LogarSenhaIncorreta("andre.carvalh", "1573ALfc/");
            Assert.IsTrue(Login.Verificacao("Login ou Senha incorretos"));
        }

        [TestCleanup]
        public void Encerrar()
        {
            driver.Close();
            driver.Quit();
        }
    }
}
