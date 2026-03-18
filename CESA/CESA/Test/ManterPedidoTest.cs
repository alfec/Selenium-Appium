using CESA.PageObject;
using CESA.Util;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Text;

namespace CESA.Test
{
    [TestClass]
    public class ManterPedidoTest
    {
        private static IWebDriver driver;
        private Conexao Conexao = new Conexao(driver);
        private CDULoginPage Login;
        private DashboardPage NavegaMenu;
        private CDUManterPedidoPage Cadastrar;

        [TestInitialize]
        public void ConfiguracaoInicial()
        {
            driver = Conexao.ConectarIWebDriver(driver);
            Login = new CDULoginPage(driver);
            NavegaMenu = new DashboardPage(driver);
            Cadastrar = new CDUManterPedidoPage(driver);

            Login.LoginSucesso("andre.carvalho", "1573ALfc=");
            NavegaMenu.AcionarItemMenu("Pedido");
            Cadastrar.AcionarBtnNOVO();
        }

        [TestMethod]
        public void RealizarNovoCadastropedido()
        {

        }


        [TestCleanup]
        public void Encerrar()
        {
            driver.Close();
            driver.Quit();
        }
    }
}
