using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using ProAuto.PageObject;

namespace ProAuto
{
    [TestClass]
    public class TestPage
    {
        private IWebDriver driver;
        Especificacao021 paramFechamento = new Especificacao021();

        [TestInitialize]
        public void Inicializar()
        {
            driver = new ChromeDriver();
            driver.Manage().Window.Maximize();
        }

        [TestMethod, TestCategory("Especificação021")]
        public void ValidarAdicionarTodos()
        {    
            paramFechamento.AdicionarTodosTipoDocumento();
        }

        [TestCleanup]
        public void Encerrar()
        {
            driver.Quit();
        }
    }
}
