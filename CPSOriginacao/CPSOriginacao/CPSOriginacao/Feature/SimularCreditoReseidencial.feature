# language: pt
# encoding: utf-8

Funcionalidade: Simular Crédito Residencial
    Como um usuário 
    Eu desejo realizar uma simulação de Crédito
    Para que eu possa financiar meu imóvel Residencial

Contexto:
    Dado que eu esteja com a aplicação aberta
    E eu tenha pulado a introdução do sistema
    E eu tenha selecionado a opção Simular Financiamento Imobiliário
    Quando aciono a opção Residencial
    E aciono o botão Próximo
    Então o sistema apresenta a tela Dados Básicos

@Fluxos-Sucesso
Cenário: Simular crédito residencial com sucesso
    Dado que eu informo os Dados Básicos
    | Localização do imóvel | Data de nascimento  | Renda mensal |        
    | Minas Gerais          | 08/08/1980          | R$ 6.500,00  |
    E clico em Próximo
    Dado que eu informo os dados de Financiamento
    | Valor do imóvel| Valor a financiar| Prazo em meses| 
    | R$ 250.000,00  | R$ 50.000,00     | 48            |
    Quando aciono o botão Simular
    Então o sistema apresenta a tela de Resultado da Simulação

@Fluxos-Sucesso
 Cenário: Enviar proposta com sucesso
     Dado que eu esteja na tela de Resultado da Simulação
     E clico em Enviar proposta
     Quando eu informo os dados para envio da proposta
     | Nome completo              | CPF            | E-mail                   |
     | Beatriz Lúcia Luiza Moraes | 397.693.336-89 | teste.mi@montreal.com.br |
     E aciono o botão Enviar
     Então o sistema apresenta tela de sucesso no envio da proposta
     E apresenta a mensagem "Aguarde, iremos entrar em contatocom você em breve."

@Regras-Negocio
Cenário: Validar 'Valor a financiar' maior que 'Valor do imóvel'
    Dado que eu informo os dados de Financiamento
    | Valor do imóvel| Valor a financiar| Prazo em meses| 
    | R$ 250.000,00  | R$ 250.000,01    | 48            |
    Quando aciono o botão Simular
    Então o sistema apresenta no campo 'Valor a financiar' a mensagem "Valor inválido"

Esquema do Cenário: Validar campos obrigatórios da tela Dados Básicos
    Dado que eu esteja na tela Dados Básicos
    E informo os <Dados> no campo <Campo>
    Quando aciono o botão Próximo
    Então o sistema apresenta a mensagem no campo "Campo obrigatório"
    Exemplos:
    | Campo                 | Dados |
    | Localização do imóvel |       |
    | Data de nascimento    |       |
    | Renda mensal          |       |

Esquema do Cenário: Validar campos obrigatórios da tela Financiamento
    Dado que eu esteja na tela Financiamento
    E informo os <Dados> no campo <Campo>
    Quando aciono o botão Simular
    Então o sistema apresenta a mensagem no campo "Campo obrigatório"
    Exemplos:
    | Campo             | Dados |
    | Valor do imóvel   |       |
    | Valor a financiar |       |

Esquema do Cenário: Validar campos obrigatórios da tela Enviar Proposta
    Dado que eu esteja na tela Enviar Proposta
    E informo os <Dados> no campo <Campo>
    Quando aciono o botão Enviar
    Então o sistema apresenta a mensagem no campo "Campo obrigatório"
    Exemplos:
    | Campo             | Dados |
    | Nome completo     |       |
    | CPF               |       |
    | E-mail            |       |

Esquema do Cenário: Validar campos preenchidos com valores inválidos na tela Dados Básicos
    Dado que eu esteja na tela Dados Básicos
    E informo os <Dados> no campo <Campo>
    Quando clico fora dos campos
    Então o sistema apresenta a mensagem no campo "Valor Inválido"
    Exemplos:
    | Campo              | Dados      |
    | Data de nascimento | 00/00/0000 |
    | Renda mensal       |   R$ 0,00  |

Esquema do Cenário: Validar campos preenchidos com valores inválidos na tela Financiamento
    Dado que eu esteja na tela Financiamento
    E informo os <Dados> no campo <Campo> 
    Quando clico fora dos campos
    Então o sistema apresenta a mensagem no campo "Valor Inválido"
    Exemplos:
    | Campo             | Dados   | 
    | Valor do imóvel   | R$ 0,00 | 
    | Valor a financiar | R$ 0,00 | 

Esquema do Cenário: Validar campos preenchidos com valores inválidos na tela Enviar Proposta
    Dado que eu esteja na tela Enviar Proposta
    E informo os <Dados> no campo <Campo> 
    Quando clico fora dos campos
    Então o sistema apresenta a mensagem no campo "Valor Inválido"
    Exemplos:
    | Campo  | Dados         | 
    | CPF    | 111.222.333-4 | 
    | E-mail | teste         | 

Cenário: Validar envio de proposta para mesmo CPF
    Dado que exista a seguinte proposta cadastrada
    | Nome completo             | CPF            | E-mail                   | 
    | Maria Joaquina de Amaral  | 630.070.540-44 | teste.mi@montreal.com.br |
    Quando informo os seguintes dados na tela Enviar Proposta
    | Nome completo      | CPF            | E-mail             |
    | Breno Bryan Sales  | 630.070.540-44 | teste@teste.com.br |
    E clico em Enviar
    Então o sistema verifica que já existe proposta cadastrada para o CPF informado
    E apresenta tela de erro com a mensagem "Já existe a proposta 'nº_proposta' vinculada ao CPF informado." 

Esquema do Cenário: Validar simulação de crédito para menores de 18 anos e maiores de 90 anos
    Dado que eu informo os seguintes Dados Básicos
    | Localização do imóvel | Renda mensal |        
    | Minas Gerais          | R$ 6.500,00  |
    E preencho o campo 'Data de nascimento' com <Data nascimento>
    Quando clico em Próximo
    Então o sistema verifica que a idade inserida é menor que 18 anos ou maior que 90 anos
    E apresenta a mensagem no campo "A idade deve estar entre 18 e 90 anos"
    Exemplos:
    |Data nascimento|
    | 07/11/2008    |
    | 21/11/1928    |
