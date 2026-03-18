using OpenQA.Selenium.Appium.Android;

namespace MBapp.PageObejct
{
    public class AberturaContasCodCelPage
    {
        private AndroidDriver<AndroidElement> driver;

        public AberturaContasCodCelPage(AndroidDriver<AndroidElement> driver)
        {
            this.driver = driver;
        }

        public AndroidElement CampoCodigo => driver.FindElementByXPath("//*[@class='android.widget.EditText' and @content-desc = 'entry_010']");
        public AndroidElement BtnContinuar => driver.FindElementByXPath("//*[@class='android.widget.Button' and @text = 'Continuar']");

        //TODO



    }
}