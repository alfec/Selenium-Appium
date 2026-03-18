using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using OpenQA.Selenium.Firefox;
using System.IO;
using System.Reflection;
using System.Data.Sql;
using System.Data.SqlClient;

namespace CESA.Util
{
    public class Conexao
    {
        private IWebDriver browser;

        public Conexao(IWebDriver driver)
        {
            this.browser = driver;
        }

        public IWebDriver ConectarIWebDriver(IWebDriver driver)
        {
            browser = new FirefoxDriver();
            browser.Manage().Window.Maximize();
            browser.Navigate().GoToUrl("http://10.2.12.58:3000/login");
            return browser;
        }

        
    }
}
