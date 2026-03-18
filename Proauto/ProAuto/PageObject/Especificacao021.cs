using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace ProAuto.PageObject
{
    [TestClass]
    class Especificacao021
    {
        private IWebDriver driver;
        
        //TestCategory("asd")]
        public void AdicionarTodosTipoDocumento()
        {
            IWebElement botãoAddTodos = driver.FindElement(By.Id("btnAllRightTipoDocumento"));
            botãoAddTodos.Click();            
            Assert.IsFalse(botãoAddTodos.Enabled);
        }

        public void RemoverTodosTipoDocumento()
        {
            IWebElement botãoRemoveTodos = driver.FindElement(By.Id("btnAllLeftTipoDocumento"));
            botãoRemoveTodos.Click();
            Assert.IsFalse(botãoRemoveTodos.Enabled);
        }

        public void AdicionarUmTipoDocumento()
        {
            //transformar em um Metodo separado 
            IWebElement tipoDocumentoSelecionar = driver.FindElement(By.Id("lstBoxTipoDocumentoDisponivel"));
            SelectElement itens = new SelectElement(tipoDocumentoSelecionar);
            itens.SelectByIndex(4);

            IWebElement botaoAdicionar = driver.FindElement(By.Id("btnRightTipoDocumento"));
            botaoAdicionar.Click();

            var text = driver.FindElement(By.XPath("//*[@id='lstBoxTipoDocumentoSalvar']")).Text;
            Assert.AreEqual("ADESÃO", text);

        }

        public void RemoverUmTipoDocumento() {/*TODO*/}

        public void VerificarRemoverUmHabilitadoSemItemTipoDocumento() { }

        public void VerificarAdicionarUmHabilitadoSemItemTipoDocumento() { }

        //--------------------------------------------

        public void AdicionarTodosSituacaoDocumento()
        {
            IWebElement botãoAddTodos = driver.FindElement(By.Id("btnAllRightSituacaoDocumento"));
            botãoAddTodos.Click();
            Assert.IsFalse(botãoAddTodos.Enabled);
        }

        public void RemoverTodosSituacaoDocumento()
        {
            IWebElement botãoRemoveTodos = driver.FindElement(By.Id("btnAllLeftSituacaoDocumento"));
            botãoRemoveTodos.Click();
            Assert.IsFalse(botãoRemoveTodos.Enabled);
        }

        public void AdicionarUmSituacaoDocumento() { }

        public void RemoverUmSituacaoDocumento() { }

        public void VerificarRemoverUmHabilitadoSemItemSituacaoDocumento() { }

        public void VerificarAdicionarUmHabilitadoSemItemSituacaoDocumento() { }

        public void Navegar()
        {
            driver.FindElement(By.XPath("//*[@id='mm - 0']/ul/li[13]/a[1]")).Click();
            driver.FindElement(By.XPath("//*[@id='mm - 12']/ul/li[5]/a"));
        }

    }
}
