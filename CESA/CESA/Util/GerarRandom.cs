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
            var Random = new Random();
            string Seed;

            do
            {
                Seed = Random.Next(1, 999999999).ToString().PadLeft(9, '0');
            }
            while (
                   Seed == "000000000"
                || Seed == "111111111"
                || Seed == "222222222"
                || Seed == "333333333"
                || Seed == "444444444"
                || Seed == "555555555"
                || Seed == "666666666"
                || Seed == "777777777"
                || Seed == "888888888"
                || Seed == "999999999"
            );

            Seed += CalcularDigitoVerificador(Seed).ToString();
            Seed += CalcularDigitoVerificador(Seed).ToString();
            return Seed;
        }
        
        public static string GerarCNPJ()
        {
            ///<summary>
            ///Codigo feito por LUCAS_NAJA 
            ///Tirado do site https://pastebin.com/LFf3MT98
            ///Gerar 8 números aleatórios de 0 a 9 e 4 números (0001), e depois calcular eles
            /// Colocar eles na maskedTextBox
            /// </summary>

            Random rnd = new Random();
            int n1 = rnd.Next(0, 10);
            int n2 = rnd.Next(0, 10);
            int n3 = rnd.Next(0, 10);
            int n4 = rnd.Next(0, 10);
            int n5 = rnd.Next(0, 10);
            int n6 = rnd.Next(0, 10);
            int n7 = rnd.Next(0, 10);
            int n8 = rnd.Next(0, 10);
            int n9 = 0;
            int n10 = 0;
            int n11 = 0;
            int n12 = 1;

            int Soma1 = n1 * 5 + n2 * 4 + n3 * 3 + n4 * 2 + n5 * 9 + n6 * 8 + n7 * 7 + n8 * 6 + n9 * 5 + n10 * 4 + n11 * 3 + n12 * 2;

            int DV1 = Soma1 % 11;

            if (DV1 < 2)
            {
                DV1 = 0;
            }
            else
            {
                DV1 = 11 - DV1;
            }

            int Soma2 = n1 * 6 + n2 * 5 + n3 * 4 + n4 * 3 + n5 * 2 + n6 * 9 + n7 * 8 + n8 * 7 + n9 * 6 + n10 * 5 + n11 * 4 + n12 * 3 + DV1 * 2;

            int DV2 = Soma2 % 11;

            if (DV2 < 2)
            {
                DV2 = 0;
            }
            else
            {
                DV2 = 11 - DV2;
            }

            return n1.ToString() + n2 + n3 + n4 + n5 + n6 + n7 + n8 + n9 + n10 + n11 + n12 + DV1 + DV2;

        }
        
        public static int CalcularDigitoVerificador(string Seed)
        {
            int Soma = 0;
            int Resto = 0;
            int[] Multiplicadores = new int[10] { 11, 10, 9, 8, 7, 6, 5, 4, 3, 2 };

            int IFinal = Multiplicadores.Count();
            var IInicial = IFinal - Seed.Count();

            for (int i = IInicial; i < IFinal; i++)
            {
                Soma += int.Parse(Seed[i - IInicial].ToString()) * Multiplicadores[i];
            }

            Resto = Soma % 11;

            if (Resto < 2)
            {
                Resto = 0;
            }
            else
            {
                Resto = 11 - Resto;
            }

            return Resto;
        }

        public static string GerarNome(int Tamanho)
        {
            /**
             * Codigo tirado do site /https://codereview.stackexchange.com/questions/146916/pronounceable-Nome-generator
             */
            const string Vogal = "aeiou";
            const string Consoante = "bcdfghjklmnpqrstvwxyz";

            var Rnd = new Random();
            var Nome = new StringBuilder();

            Tamanho = Tamanho % 2 == 0 ? Tamanho : Tamanho + 1;

            for (var i = 0; i < Tamanho / 2; i++)
            {
                Nome
                    .Append(Vogal[Rnd.Next(Vogal.Length)])
                    .Append(Consoante[Rnd.Next(Consoante.Length)]);
            }

            var SobreNome = new StringBuilder();
            for (var i = 0; i < Tamanho / 2; i++)
            {
                SobreNome
                    .Append(Vogal[Rnd.Next(Vogal.Length)])
                    .Append(Consoante[Rnd.Next(Consoante.Length)]);
            }

            string NomeCompleto = Nome.ToString() + " " + SobreNome.ToString();

            return NomeCompleto;
        }

        public static string GerarEmail(string Nome)
        {
            string Email = Nome.Replace(" ", "") + "@teste.com";
            return Email;
        }

        public static string GerarTelefone(string TipoTelefone)
        {
            var Random = new Random();
            string Telefone;

            if (TipoTelefone == "Celular")
            {

                Telefone = Random.Next(10000000, 99999999).ToString();
                Telefone = "319" + Telefone;
            }
            else if (TipoTelefone == "Fixo")
            {
                Telefone = Random.Next(1000000, 9999999).ToString();
                Telefone = "313" + Telefone;
            }
            else
            {
                Telefone = "31" + Random.Next(900000000, 999999999).ToString();
            }

            return Telefone;
        }

        public static string GerarUsuario(string Nome)
        {
            string Usuario;

            Usuario = Nome.Replace(" ", ".");

            return Usuario;
        }

        public static string GerarSenha()
        {
            Random Random = new Random();

            int TamanhoArrayCaracteres;

            string[] Caracteres = { "0", "1", "b", "2", "4", "5", "6", "7", "8", "9", "a", "b", "c", "d", "e", "f", "g",
                                    "h", "i", "j", "k", "l", "m", "n", "o", "p", "q", "r", "s", "t", "u", "v", "w", "x",
                                    "y", "z", "#", "$", "@", "%", "&", "*", "A", "B", "C", "D", "E", "F", "G", "H", "I",
                                    "J", "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T", "U", "V", "X", "W", "Y", "Z"};

            string[] Caracterespecil = { "!", "@", "#", "$", "%", "&", "*", "(", ")", "-", "=", "[", "]", "/", "+" };

            string[] CaracterMaiusculo = {"A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M",
                                          "N", "O", "P", "Q", "R", "S", "T", "U", "V", "X", "W", "Y", "Z"};
            string[] CaracterNumerico = { "0", "1", "b", "2", "4", "5", "6", "7", "8", "9" };

            StringBuilder Senha = new StringBuilder();

            TamanhoArrayCaracteres = Caracteres.Length;

            for (int i = 0; i < 4; i++)
            {
                int PosicaoDentroArray = Random.Next(TamanhoArrayCaracteres);
                Senha.Append(Caracteres[PosicaoDentroArray]);
            }

            TamanhoArrayCaracteres = Caracterespecil.Length;
            int PosicaoDentroArray5 = Random.Next(TamanhoArrayCaracteres);
            Senha.Append(Caracterespecil[PosicaoDentroArray5]);

            TamanhoArrayCaracteres = CaracterMaiusculo.Length;
            int PosicaoDentroArray6 = Random.Next(TamanhoArrayCaracteres);
            Senha.Append(CaracterMaiusculo[PosicaoDentroArray6]);

            TamanhoArrayCaracteres = CaracterNumerico.Length;
            int PosicaoDentroArray7 = Random.Next(TamanhoArrayCaracteres);
            Senha.Append(CaracterNumerico[PosicaoDentroArray7]);

            return Senha.ToString();
        }

        public static string GerarPlaca()
        {
            string[] Letras = { "a", "b", "c", "d", "e", "f", "g", "h", "i", "j", "k", "l", "m",
                                "n", "o", "p", "q", "r", "s", "t", "u", "v", "w", "x", "y", "z"};

            string[] Numeros = { "0", "1", "b", "2", "4", "5", "6", "7", "8", "9" };

            string placa = "";
            Random Random = new Random();

            int TamanhoLetras = Letras.Length;
            int TamanhoNumeros = Numeros.Length;

            for (int i = 0; i <= 7; i++)
            {
                if (i <= 2)
                {
                    int posicaoArray1 = Random.Next(TamanhoLetras);
                    placa += (Letras[posicaoArray1]);
                }
                else if (i >= 3)
                {
                    int posicaoArray2 = Random.Next(TamanhoNumeros);
                    placa += (Numeros[posicaoArray2]);
                }

            }
            return placa.ToString();
        }

        public static string GerarChassi(IWebDriver driver)
        {
            Random Random = new Random();
            string[] Caracteres = { "0", "1", "b", "2", "4", "5", "6", "7", "8", "9", "a", "b", "c", "d", "e", "f", "g",
                                    "h", "i", "j", "k", "l", "m", "n", "o", "p", "q", "r", "s", "t", "u", "v", "w", "x",
                                    "y", "z"};
            string Chassi ="";
            int TamanhoArray = Caracteres.Length;

            for (int i = 0; i <= 14; i++)
            {
                int PosicaoDentroArray = Random.Next(TamanhoArray);
                Chassi += (Caracteres[PosicaoDentroArray]);
            }

            for (int i = 0; i <= 3; i++)
            {
                Chassi += Random.Next(0, 9);
            }

            return Chassi;
        }

        public static string GerarNumerosAleatorios(string Campo)
        {
            Random Random = new Random();

            switch (Campo)
            {
                case "Renavam":
                    string Renavam = "";
                    Renavam += Random.Next(1, 9);
                    for (int i = 0; i < 10; i++)
                    {
                        Renavam += Random.Next(1, 9);
                    }
                    return Renavam;

                case "Ano de Fabricação":
                    string AnoFabricacao = "";
                    AnoFabricacao = Random.Next(1960, 2020).ToString();
                    return AnoFabricacao;

                case "Exercício/Ano Licenciamento":
                    string ExercAnoLicenc = "";
                    ExercAnoLicenc = Random.Next(1960, 2020).ToString();
                    return ExercAnoLicenc;

                case "RG":
                    string RG = "";
                    for (int i = 0; i < 14; i++)
                    {
                        RG += Random.Next(0, 9);
                    }
                    
                    return RG.ToString();

                case "CNH":
                    string Cnh = "";
                    for (int i = 0; i < 11; i++)
                    {
                        Cnh += Random.Next(0, 9);
                    }
                    
                    return Cnh.ToString();

                case "NumPisInss":
                    string NumPisInss = "";
                    for (int i = 0; i < 11; i++)
                    {
                        NumPisInss += Random.Next(0, 9);
                    }
                    
                    return NumPisInss.ToString();

                case "PAMCARD":
                    string PAMCARD = "";
                    for (int i = 0; i < 20; i++)
                    {
                        PAMCARD += Random.Next(0, 9);
                    }
                    
                    return PAMCARD.ToString();
                
                case "ANTT":
                    string ANTT = "";
                    for (int i = 0; i < 15; i++)
                    {
                        ANTT += Random.Next(0, 9);
                    }

                    return ANTT.ToString();

                default:
                    break;
            }

            return null;
        }

        public static string EscolherCor()
        {
            string[] Cor = { "Abóbora", "Água", "Água-marinha", "Água-marinha, média", "Alizarim", "Amarelo", "Amarelo, claro", "Amarelo, esverdeado", "Amarelo, ouro, claro",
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
            string CorEscolhida = EscolherPosicaoArray(Cor);
            return CorEscolhida;
        }

        public static string EscolherUF()
        {
            string[] UF = { "AC", "AL", "AP", "AM", "BA", "CE", "DF", "ES", "GO", "MA", "MT", "MS", "MG",
                            "PA", "PB", "PR", "PE", "PI", "RJ", "RN", "RS", "RO", "RR", "SC", "SP", "SE",
                            "TO"};
            return EscolherPosicaoArray(UF);
        }

        public static string EscolherCidade()
        {
            //TODO
            return null;
        }

        public static string EscolherTipoVeiculo()
        {
            string[] TipoVeiculo = { "Cavalo Toco (2 eixos)", "Cavalo Trucado (3 eixos)",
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
            string[] TipoCarroceria = {"Baú", "Poliguindaste",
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

        public static string EscolherPosicaoArray(string[] Lista)
        {
            Random Random = new Random();
            string ItemSorteado;
            int TamanhoArray;
            TamanhoArray = Lista.Length;
            int PosicaoDentroArray = Random.Next(TamanhoArray);
            ItemSorteado = (Lista[PosicaoDentroArray]);
            return ItemSorteado;
        }

    }
}