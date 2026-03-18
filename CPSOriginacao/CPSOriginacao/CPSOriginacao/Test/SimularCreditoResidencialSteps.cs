using System;
using TechTalk.SpecFlow;
using OpenQA.Selenium;
using OpenQA.Selenium.Appium.Android;
using CPSOriginacao.Util;
using OpenQA.Selenium.Appium.Service;
using CPSOriginacao.PageObject;
using CPSOriginacao.PageObejct;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Linq;
using CESA.Util;
using System.Threading;

namespace CPSOriginacao.Test
{
    [Binding]
    public class SimularCreditoResidencialSteps
    {
        private static AndroidDriver<AndroidElement> driver;
        Configuracao conectar = new Configuracao(driver);
        Espera aguardar = new Espera();
        InfoInicialPage InfoInicial;
        FinalidadeCreditoPage Finalidade;
        DadosLocalImovelPage DadosImovel;
        ValorDesejadoFinancioamentoPage ValorFinanciamento;
        ResultadoSimulacaoPage ResultadoSimulacao;
        EnviarPropostaPage EnviarProposta;
        PropostaEnviadaPage PropostaEnviada;
        
        [Given(@"que eu esteja com a aplicação aberta")]
        public void DadoQueEuEstejaComAAplicacaoAberta()
        {
            driver = conectar.IniciarApp(driver);
            InfoInicial = new InfoInicialPage(driver);
            Assert.IsTrue(InfoInicial.Verificacao("Facilitamos", driver));
        }
        
        [Given(@"eu tenha pulado a introdução do sistema")]
        public void DadoEuTenhaPuladoAIntroducaoDoSistema()
        {
            
            InfoInicial.AcionarBtnPular();
        }
        
        [Given(@"eu tenha selecionado a opção Simular Financiamento Imobiliário")]
        public void DadoEuTenhaSelecionadoAOpcaoSimularFinanciamentoImobiliario()
        {
            Finalidade = InfoInicial.NavegarAteSimularFinanciamento(driver);
        }
        
        [When(@"aciono a opção Residencial")]
        public void QuandoAcionoAOpcaoResidencial()
        {
            Finalidade.EscolherOpcao("Residencial");
        }
        
        [When(@"aciono o botão Próximo")]
        public void QuandoAcionoOBotaoProximo()
        {
            Finalidade.AcionarProximo();
        }
        
        [Then(@"o sistema apresenta a tela Dados Básicos")]
        public void EntaoOSistemaApresentaATelaDadosBasicos()
        {
            DadosImovel = Finalidade.NavegarPara("Residencial");
            Thread.Sleep(TimeSpan.FromSeconds(1));
            Assert.IsTrue(DadosImovel.Verificacao("Quais são"));
        }
        //Fim do contexto

        [Given(@"que eu informo os Dados Básicos")]
        public void DadoQueEuInformoOsDadosBasicos(Table table)
        {
            String[] LocalizacaoImovel = table.Rows.Select(r => r[0]).ToArray();
            String[] DtNasc = table.Rows.Select(r => r[1]).ToArray();
            String[] RendaMensal = table.Rows.Select(r => r[2]).ToArray();
            DadosImovel.EscolherLocalizacao(LocalizacaoImovel[0]);
            DadosImovel.PreencherDtNascimento(DtNasc[0]);
            DadosImovel.PreencherRendaMensal(RendaMensal[0]);
        }

        [Given(@"clico em Próximo")]
        public void DadoClicoEmProximo()
        {
            ValorFinanciamento = DadosImovel.NavegarParaDadosFinanciamento(driver);
        }

        [Given(@"que eu informo os dados de Financiamento")]
        public void DadoQueEuInformoOsDadosDeFinanciamento(Table table)
        {
            String[] ValorDoImovel = table.Rows.Select(r => r[0]).ToArray();
            String[] ValorFinanciar = table.Rows.Select(r => r[1]).ToArray();
            String[] PrazoEmMeses = table.Rows.Select(r => r[2]).ToArray();
            ValorFinanciamento.PreencherValorDoImovel(ValorDoImovel[0]);
            ValorFinanciamento.PreencherValorFinanciar(ValorFinanciar[0]);
            ValorFinanciamento.EscolherPrazoEmMeses(PrazoEmMeses[0]);           
        }

        [When(@"aciono o botão Simular")]
        public void QuandoAcionoOBotaoSimular()
        {
           ResultadoSimulacao = ValorFinanciamento.NavegarAteResultadoSimulacao(driver);
        }

        [Then(@"o sistema apresenta a tela de Resultado da Simulação")]
        public void EntaoOSistemaApresentaATelaDeResultadoDaSimulacao()
        {
            Thread.Sleep(TimeSpan.FromSeconds(3));
            Assert.IsTrue(ResultadoSimulacao.VerificaElemento("Confira o seu resultado", driver));
        }
        //Primeiro cenario sucesso

        [Given(@"que eu esteja na tela de Resultado da Simulação")]
        public void DadoQueEuEstejaNaTelaDeResultadoDaSimulacao()
        {
            ValorFinanciamento = DadosImovel.PreencherTodosCampos(driver);            
            ResultadoSimulacao = ValorFinanciamento.PreencherTodosCampos(driver);
            Thread.Sleep(TimeSpan.FromSeconds(2));
            Assert.IsTrue(ResultadoSimulacao.VerificaElemento("Confira o seu resultado", driver));
        }

        [Given(@"clico em Enviar proposta")]
        public void DadoClicoEmEnviarProposta()
        {
            EnviarProposta = ResultadoSimulacao.NavegarAteEnviarProposta(driver);
        }

        [When(@"eu informo os dados para envio da proposta")]
        public void QuandoEuInformoOsDadosParaEnvioDaProposta(Table table)
        {
            string[] NomeCompleto = table.Rows.Select(r => r[0]).ToArray();
            //String[] CPF = table.Rows.Select(r => r[1]).ToArray();  CAMINHO FELIZ USADO NA DESCRIÇÃO DO CENARIO, mas o cpf já foi usado em outro teste
            //String[] Email = table.Rows.Select(r => r[2]).ToArray();
            //string Email = "beatriz.luiza22@teste.com.br";
            string CPF = GerarRandom.GerarCpf();
            string Email = GerarRandom.GerarEmail(NomeCompleto[0]);            
            //string Senha = GerarRandom.GerarSenha();
            string Senha = "123Abcd=";
            string Telefone = GerarRandom.GerarTelefone("Celular");
            string Contato = "Telefone";
            string Horario = "06:00";
            EnviarProposta.PreencherNomeCompleto(NomeCompleto[0]);
            EnviarProposta.PreencherCPF(CPF);
            EnviarProposta.PreencherEmail(Email);
            EnviarProposta.PreencherSenha(Senha);
            EnviarProposta.PreencherTelefone(Telefone);
            EnviarProposta.AcionarEscolherPreferenciaContato(Contato);
            EnviarProposta.EscolherHorario(Horario);
        }

        [When(@"aciono o botão Enviar")]
        public void QuandoAcionoOBotaoEnviar()
        {
            EnviarProposta.AcionarBtnEnviar();
            PropostaEnviada = EnviarProposta.EnviarPropostaResidencial(driver);
        }

        [Then(@"o sistema apresenta tela de sucesso no envio da proposta")]
        public void EntaoOSistemaApresentaTelaDeSucessoNoEnvioDaProposta()
        {
            Thread.Sleep(TimeSpan.FromSeconds(3));
            Assert.IsTrue(PropostaEnviada.VerificaElemento("Sucesso", driver));
        }

        [Then(@"apresenta a mensagem ""(.*)""")]
        public void EntaoApresentaAMensagem(string p0)
        {
            Thread.Sleep(TimeSpan.FromSeconds(3));
            Assert.IsTrue(PropostaEnviada.VerificaElemento(p0, driver));
        }
        //fim fluxo sucesso

        [AfterScenario]
        public void Encerra()
        {
            driver.CloseApp();
            conectar.EncerraAppiumServer();
        }

    }
}
