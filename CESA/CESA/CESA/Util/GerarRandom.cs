using OpenQA.Selenium;
using System;
using System.Linq;
using System.Text;
using System.Threading;

namespace CESA.Util
{
    public class GerarRandom
    {

        public static string GerarCpf()
        {
            var random = new Random();
            string semente;

            do
            {
                semente = random.Next(1, 999999999).ToString().PadLeft(9, '0');
            }
            while (
                   semente == "000000000"
                || semente == "111111111"
                || semente == "222222222"
                || semente == "333333333"
                || semente == "444444444"
                || semente == "555555555"
                || semente == "666666666"
                || semente == "777777777"
                || semente == "888888888"
                || semente == "999999999"
            );

            semente += CalcularDigitoVerificador(semente).ToString();
            semente += CalcularDigitoVerificador(semente).ToString();
            return semente;
        }

        public static int CalcularDigitoVerificador(string semente)
        {
            int soma = 0;
            int resto = 0;
            int[] multiplicadores = new int[10] { 11, 10, 9, 8, 7, 6, 5, 4, 3, 2 };

            int iFinal = multiplicadores.Count();
            var iInicial = iFinal - semente.Count();

            for (int i = iInicial; i < iFinal; i++)
            {
                soma += int.Parse(semente[i - iInicial].ToString()) * multiplicadores[i];
            }

            resto = soma % 11;

            if (resto < 2)
            {
                resto = 0;
            }
            else
            {
                resto = 11 - resto;
            }

            return resto;
        }

        public static string GerarNome(int tamanho)
        {
            /**
             * Codigo tirado do site /https://codereview.stackexchange.com/questions/146916/pronounceable-nome-generator
             */
            const string vogal = "aeiou";
            const string consoante = "bcdfghjklmnpqrstvwxyz";

            var rnd = new Random();
            var Nome = new StringBuilder();

            tamanho = tamanho % 2 == 0 ? tamanho : tamanho + 1;

            for (var i = 0; i < tamanho / 2; i++)
            {
                Nome
                    .Append(vogal[rnd.Next(vogal.Length)])
                    .Append(consoante[rnd.Next(consoante.Length)]);
            }

            var SobreNome = new StringBuilder();
            for (var i = 0; i < tamanho / 2; i++)
            {
                SobreNome
                    .Append(vogal[rnd.Next(vogal.Length)])
                    .Append(consoante[rnd.Next(consoante.Length)]);
            }

            String NomeCompleto = Nome.ToString() + " " + SobreNome.ToString();

            return NomeCompleto;
        }

        public static string GerarEamil(string nome)
        {
            string email = nome.Replace(" ", "") + "@teste.com";
            return email;
        }

        public static string GerarTelefone(string tipoTelefone)
        {
            var random = new Random();
            string telefone;

            if (tipoTelefone == "Celular")
            {

                telefone = random.Next(10000000, 99999999).ToString();
                telefone = "319" + telefone;
            }
            else if (tipoTelefone == "Fixo")
            {
                telefone = random.Next(1000000, 9999999).ToString();
                telefone = "313" + telefone;
            }
            else
            {
                telefone = "31" + random.Next(900000000, 999999999).ToString();
            }

            return telefone;
        }

        public static string GerarUsuario(string nome)
        {
            string usuario;

            usuario = nome.Replace(" ", ".");

            return usuario;
        }

        public static string GerarSenha()
        {
            Random random = new Random();

            int TamanhoArrayCaracteres;

            String[] caracteres = { "0", "1", "b", "2", "4", "5", "6", "7", "8", "9", "a", "b", "c", "d", "e", "f", "g",
                                    "h", "i", "j", "k", "l", "m", "n", "o", "p", "q", "r", "s", "t", "u", "v", "w", "x",
                                    "y", "z", "#", "$", "@", "%", "&", "*", "A", "B", "C", "D", "E", "F", "G", "H", "I",
                                    "J", "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T", "U", "V", "X", "W", "Y", "Z"};

            String[] caracterEspecil = { "!", "@", "#", "$", "%", "&", "*", "(", ")", "-", "=", "[", "]", "/", "+" };

            String[] caracterMaiusculo = {"A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M",
                                          "N", "O", "P", "Q", "R", "S", "T", "U", "V", "X", "W", "Y", "Z"};
            String[] caracterNumerico = { "0", "1", "b", "2", "4", "5", "6", "7", "8", "9" };

            StringBuilder senha = new StringBuilder();

            TamanhoArrayCaracteres = caracteres.Length;

            for (int i = 0; i < 4; i++)
            {
                int posicaoDentroArray = random.Next(TamanhoArrayCaracteres);
                senha.Append(caracteres[posicaoDentroArray]);
            }

            TamanhoArrayCaracteres = caracterEspecil.Length;
            int posicaoDentroArray5 = random.Next(TamanhoArrayCaracteres);
            senha.Append(caracterEspecil[posicaoDentroArray5]);

            TamanhoArrayCaracteres = caracterMaiusculo.Length;
            int posicaoDentroArray6 = random.Next(TamanhoArrayCaracteres);
            senha.Append(caracterMaiusculo[posicaoDentroArray6]);

            TamanhoArrayCaracteres = caracterNumerico.Length;
            int posicaoDentroArray7 = random.Next(TamanhoArrayCaracteres);
            senha.Append(caracterNumerico[posicaoDentroArray7]);

            return senha.ToString();
        }

        public static string GerarPlaca()
        {
            String[] Letras = { "a", "b", "c", "d", "e", "f", "g", "h", "i", "j", "k", "l", "m",
                                "n", "o", "p", "q", "r", "s", "t", "u", "v", "w", "x", "y", "z"};

            String[] Numeros = { "0", "1", "b", "2", "4", "5", "6", "7", "8", "9" };

            String placa = "";
            Random random = new Random();

            int TamanhoLetras = Letras.Length;
            int TamanhoNumeros = Numeros.Length;

            for (int i = 0; i <= 7; i++)
            {
                if (i <= 2)
                {
                    int posicaoArray1 = random.Next(TamanhoLetras);
                    placa += (Letras[posicaoArray1]);
                }
                else if (i >= 3)
                {
                    int posicaoArray2 = random.Next(TamanhoNumeros);
                    placa += (Numeros[posicaoArray2]);
                }

            }
            return placa.ToString();
        }

        public static string GerarChassi(IWebDriver driver)
        {
            Random random = new Random();
            String[] caracteres = { "0", "1", "b", "2", "4", "5", "6", "7", "8", "9", "a", "b", "c", "d", "e", "f", "g",
                                    "h", "i", "j", "k", "l", "m", "n", "o", "p", "q", "r", "s", "t", "u", "v", "w", "x",
                                    "y", "z"};
            string chassi ="";
            int TamanhoArray = caracteres.Length;

            for (int i = 0; i <= 14; i++)
            {
                int posicaoDentroArray = random.Next(TamanhoArray);
                chassi += (caracteres[posicaoDentroArray]);
            }

            for (int i = 0; i <= 3; i++)
            {
                chassi += random.Next(0, 9);
            }

            return chassi;
        }

        public static string GerarNumerosAleatorios(string campo)
        {
            Random random = new Random();

            switch (campo)
            {
                case "Renavam":
                    string Renavam = "";
                    Renavam += random.Next(1, 9);
                    for (int i = 0; i < 10; i++)
                    {
                        Renavam += random.Next(1, 9);
                    }
                    return Renavam;

                case "Ano de Fabricação":
                    string AnoFabricacao;
                    AnoFabricacao = random.Next(1960, 2020).ToString();
                    return AnoFabricacao;

                case "Exercício/Ano Licenciamento":
                    string ExercAnoLicenc;
                    ExercAnoLicenc = random.Next(1960, 2020).ToString();
                    return ExercAnoLicenc;

                default:
                    break;
            }

            return null;
        }

        public static string EscolherCor()
        {
            String[] cor = { "Abóbora", "Água", "Água-marinha", "Água-marinha, média", "Alizarim", "Amarelo", "Amarelo, claro", "Amarelo, esverdeado", "Amarelo, ouro, claro",
                            "Amarelo, queimado", "Âmbar", "Ameixa", "Ametista", "Amêndoa", "Aspargo", "Azul", "Azul, alice", "Azul, ardósia", "Azul, areado", "Azul, aço",
                            "Azul, cadete", "Azul, camarada", "Azul, celeste", "Azul, claro", "Azul, cobalto", "Azul, céu", "Azul, escuro", "Azul, flor, de, milho", "Azul, furtivo",
                            "Azul, manteiga", "Azul, marinho", "Azul, meia-noite", "Azul, médio", "Azul, petróleo", "Azul, pólvora", "Azul, real", "Azul, violeta", "Açafrão",
                            "Bege", "Bordô", "Borgonha", "Branco", "Branco, antigo", "Branco, fantasma", "Branco, floral", "Branco, fumaça", "Branco, navajo", "Bronze", "Caqui",
                            "Cardo", "Carmesim", "Castanho, avermelhado", "Castanho, claro", "Cenoura", "Cereja", "Chocolate", "Ciano, claro", "Ciano, escuro", "Cinza", "Cinza, ardósia",
                            "Cinza, ardósia, claro", "Cinza, ardósia, escuro", "Cinza, claro", "Cinza, escuro", "Cinza, fosco", "Cinza, médio", "Cobre", "Concha", "Coral", "Coral, claro",
                            "Couro", "Creme", "Creme, de, marisco", "Creme, de, menta", "Caqui, escuro", "Damasco", "Dourado", "Dourado, escuro", "Dourado, pálido", "Escarlate", "Esmeralda",
                            "Feldspato", "Ferrugem", "Fuligem", "Fúchsia", "Grená", "Hortelã", "Índigo", "Jade", "Jambo", "Laranja", "Laranja, escuro", "Lavanda", "Lavanda, avermelhada",
                            "Lilás", "Lima", "Limão", "Linho", "Loiro", "Madeira", "Magenta", "Magenta, escuro", "Malva", "Mamão, batido", "Maná", "Marfim", "Marrom", "Marrom, amarelado",
                            "Marrom, claro", "Marrom, rosado", "Marrom, sela", "Milho", "Milho, Claro", "Mocassim", "Mostarda", "Naval", "Neve", "Ocre", "Oliva", "Oliva, escura",
                            "Oliva, parda", "Orquídea", "Orquídea, escura", "Orquídea, média", "Ouro", "Prata", "Preto", "Púrpura", "Rosa", "Rosa, claro", "Rosa, embaçado", "Roxo",
                            "Rútilo", "Salmão", "Salmão, claro", "Salmão, escuro", "Seda", "Siena", "Sépia", "Tan", "Terracota", "Tijolo, refratário", "Tomate", "Trigo", "Triássico",
                            "Turquesa", "Turquesa, escura", "Turquesa, média", "Turquesa, pálida", "Irucum", "Verde", "Verde, espectro", "Verde, amarelado", "Verde, claro", "Verde, escuro",
                            "Verde, floresta", "Verde, fluorescente", "Verde, lima", "Verde, grama", "Verde, mar, claro", "Verde, mar, escuro", "Verde, mar, médio", "Verde, militar",
                            "Verde, Paris", "Verde, primavera", "Verde, pálido", "Verde-azulado", "Vermelho", "Vermelho, escuro", "Vermelho, indiano", "Vermelho, violeta",
                            "Vermelho, violeta, pálido", "Violeta", "Violeta, escuro" };
            string CorEscolhida = EscolherPosicaoArray(cor);
            return CorEscolhida;
        }

        public static string EscolherUF()
        {
            String[] UF = { "AC", "AL", "AP", "AM", "BA", "CE", "DF", "ES", "GO", "MA", "MT", "MS", "MG",
                            "PA", "PB", "PR", "PE", "PI", "RJ", "RN", "RS", "RO", "RR", "SC", "SP", "SE",
                            "TO"};
            return EscolherPosicaoArray(UF);
        }

        public static string EscolherCidade()
        {
            return null;
        }

        public static string EscolherTipoVeiculo()
        {
            String[] TipoVeiculo = { "Cavalo Toco (2 eixos)", "Cavalo Trucado (3 eixos)",
                                                "Toco (2 eixos)", "Truck (3 eixos)",
                                                "Truck Articulado - BiTruck (4 eixos)",
                                                "Veículo 3/4 (2 eixos)", "Veículo 3/4 (3 eixos)",
                                                "Cavalo Articulado - BiTruck (4 eixos)",
                                                "Utilitário até 3.000 Kg (2 eixos)",
                                                "Utilitário até 1.600 Kg (2 eixos)",
                                                "Utilitário até 1.500 Kg (2 eixos)",
                                                "Utilitário até 1.000 Kg (2 eixos)",
                                                "Carreta Simples (2 eixos)", "Carreta Simples (3 eixos)",
                                                "Carreta Vanderleia (2 eixos)", "Carreta Vanderleia (3 eixos)",
                                                "Carreta Bitrem (2 eixos)", "Carreta Bitrem (3 eixos)",
                                                "Carreta Rodotrem (2 eixos)", "Carreta Rodotrem (3 eixos)",
                                                "Carreta Rodotrem (4 eixos)", "Carreta Tritrem (2 eixos)"};
            return EscolherPosicaoArray(TipoVeiculo);
        }

        public static string EscolherTipoCarroceria()
        {
            String[] TipoCarroceria = {"Baú", "Poliguindaste",
                                        "Baú", "Frigorífico", "Sider",
                                        "Caçamba", "Basculante",
                                        "Carga", "Seca", "(Grade", "Baixa)",
                                        "Graneleiro", "(Grade", "Alta)",
                                        "Prancha", "Bug", "Porta", "Container",
                                        "Silo", "Tanque", "Gaiola",
                                        "Cegonha", "Boiadeira", "Munk",
                                        "Plataforma", "Canavieira", "Florestal"};
            return EscolherPosicaoArray(TipoCarroceria);
        }

        public static String EscolherPosicaoArray(String[] Lista)
        {
            Random random = new Random();
            String ItemSorteado;
            int TamanhoArray;
            TamanhoArray = Lista.Length;
            int posicaoDentroArray = random.Next(TamanhoArray);
            ItemSorteado = (Lista[posicaoDentroArray]);
            return ItemSorteado;
        }

    }
}