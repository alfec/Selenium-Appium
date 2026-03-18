using CESA.PageObject;
using CESA.Util;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;

namespace CESA.Test
{
    [TestClass]
    public class LoginTest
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
        [TestCategory("Fluxo Principal")]
        public void FazerLoginNoSistema()
        {
            login.LoginSucesso("andre.carvalho", "1573ALfc=");
            Assert.IsTrue(login.Verificacao("andre.carvalho"));
        }

        [TestMethod]
        [TestCategory("Fluxo Alternativo")]
        public void TestCDULoginEsqueciSenha()
        {
            login.EsqueciSenhaCPFBranco();
            login.EsqueciSenhaCPFMenor("111111111");
            login.EsqueciSenhaCPFNumeroSequencial("11111111111");
            login.EsqueciSenhaTrocarSenha("78498642043");
            Assert.IsTrue(login.Verificacao("E-mail para alteração de senha enviado com sucesso!"));
        }

        [TestCleanup]
        public void Encerrar()
        {
            driver.Close();
        }

    }
}
