using OpenQA.Selenium.Appium.Android;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MBapp.Util;
using MBapp.PageObejct;
using System.Threading;
using System;

namespace MBapp
{
    [TestClass]
    public class Test
    {
        private static AndroidDriver<AndroidElement> driver;

        Configuracao Conectar = new Configuracao(driver);
        ConfiguracaoAmbientePage ConfiAmb;
        DashBoardPage DashBoard;
        AberturaContasCpfPage AberturaConta;
        AberturaContasInformacoesPage AberturaInformacao;
        AberturaContasCodCelPage CodigoRecebido;

        [TestInitialize]
        public void IniciarTeste()
        {
            driver = Conectar.IniciarApp(driver);
            ConfiAmb = new ConfiguracaoAmbientePage(driver);
        }

        [TestMethod]
        public void TestMethod1()
        {
            DashBoard = ConfiAmb.NavegarParaDashBoard(driver);
            Thread.Sleep(TimeSpan.FromSeconds(2));
            AberturaConta = DashBoard.NavegarParaAbrirConta(driver);
            Thread.Sleep(TimeSpan.FromSeconds(3));
            AberturaInformacao = AberturaConta.NavegarParaInformacoes();
            Thread.Sleep(TimeSpan.FromSeconds(2));
            CodigoRecebido = AberturaInformacao.PreencherDadosENavegarParaCodigoCelular(driver);

        }

        [TestCleanup]
        public void Encerrar()
        {
            driver.CloseApp();
            Conectar.EncerraAppiumServer();
        }
    }
}
