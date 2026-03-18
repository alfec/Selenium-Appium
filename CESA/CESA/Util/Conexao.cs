using OpenQA.Selenium;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.Chrome;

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
            browser = new ChromeDriver();
            browser.Manage().Window.Maximize();
            browser.Navigate().GoToUrl("http://10.2.12.92:3019/portalcesa/login");
            return browser;
        }
                
    }
}
