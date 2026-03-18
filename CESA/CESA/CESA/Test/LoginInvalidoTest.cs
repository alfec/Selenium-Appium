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
        private Conexao conexao = new Conexao(driver);
        CDULoginPage login;

        [TestInitialize]
        public void ConfiguracaoInicial()
        {
            driver = conexao.ConectarIWebDriver(driver);
            login = new CDULoginPage(driver);
        }

        [TestMethod]
        [TestCategory("Fluxo Alternativo")]
        public void LogarComSenhaEmBranco()
        {
            login.LogarSenhaBranco("andre.carvalho");
            Assert.IsTrue(login.Verificacao("O campo senha é obrigatório."));
        }

        [TestMethod]
        [TestCategory("Fluxo Alternativo")]
        public void LogarComUsuarioEmBranco()
        {
            login.LogarUserBranco("1573ALfc+");
            Assert.IsTrue(login.Verificacao("O campo login é obrigatório."));
        }
                
        [TestMethod]
        [TestCategory("Fluxo Alternativo")]
        public void LogarComUsuarioIncorreto()
        {
            login.LogarUserIncorreto("andre.carvalh", "1573ALfc+");
            Assert.IsTrue(login.Verificacao("Login ou Senha incorretos"));
        }
        
        [TestMethod]
        [TestCategory("Fluxo Alternativo")]
        public void LogarComSenhaIncorreta()
        {
            login.LogarSenhaIncorreta("andre.carvalh", "1573ALfc/");
            Assert.IsTrue(login.Verificacao("Login ou Senha incorretos"));
        }
        
        [TestCleanup]
        public void Encerrar()
        {
            driver.Close();
        }

    }
}
