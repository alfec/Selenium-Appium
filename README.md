# Projetos
Projeto feito para armazenar os codigos das automações desenvolvidas.

PASSO A PASSO PARA FAZER A CONFIGURAÇÃO DO APPIUM c# NO VISUAL STUDIO

1 - Fazer o download e instalar o Java JDK e JRE 7

	1.1.0 - Link para download do Java "https://www.oracle.com/technetwork/java/javase/downloads/jdk8-downloads-2133151.html" e "https://www.oracle.com/technetwork/java/javase/downloads/jre8-downloads-2133155.html"
	1.1 - Adicionar o Java nas variaveis de ambiente
	1.2 - No teclado apertar a tecla Windows e digite Variáveis de Ambiente e apertar ENTER
	1.3 - Clicar em Variáveis de Ambiente...
	1.4 - Em Variáveis do sistema Clicar em Novo...
	1.5 - Adicionar o nome JAVA_HOME em "Nome da variável"
	1.6 - Adicionar o caminha onde foi instalado o Java em "Valor da variável" (geralmente em C:\Arquivos de Programas\Java\jdk1.8.0_221)
	1.7 - Adicionar o Java JDK bin na variavel Path. Para isso basta clicar Duas vezes em Path
	1.8 - Dentro do Path, Clique em NOVO e cole o caminho da pasta BIN ou cole o seguinte atalho %JAVA_HOME%\bin\java.exe
	1.9 - Cole tambem dentro do Path o caminho do JRE (geralmente em C:\Program Files\Java\jre1.8.0_221)
	OBS: o JRE é opcional, eu gosto de colocar ele tambem e Não precisa fechar a tela de Variáveis de Ambiente
	

2 - Fazer o download e instalar o Node.js

	2.1 - Link para download do "https://nodejs.org/en/download/"

3 - Fazer o download do Visual Studio 

	3.1 - Link para download do Visual Studio "https://visualstudio.microsoft.com/downloads/"
	3.2 - Instalar o Visual Studio
	3.3 - Agora selecione as opções "Desenvolvimento para desktop com .NET" e "Desenvolvimento mobile com .NET"
	3.4 - Espere terminar o download (Vai demorar)

4 - Fazer o download e instalar o Appium 

	4.1 - Link para download do Appium "https://github.com/appium/appium-desktop/releases/tag/v1.15.1"
	4.2 - Instalar o appium via linha de comando executando "npm install -g appium" ou instalando a versão Desktop
	4.3 - Agora basta fazer o mesmo do Java, adicionar às variáveis de ambiente
	4.4 - Em Variáveis do sistema Clicar em Novo...
	4.5 - Adicionar o nome ANDROID_HOME em "Nome da variável"
	4.6 - Adicionar o caminha onde foi instalado o Android em "Valor da variável" (geralmente em C:\Users\SEU.USUARIO.DA.MAQUINA\AppData\Local\Android\Sdk)
	4.7 - Adicionar o Android na variavel Path. Para isso basta clicar Duas vezes em Path
	4.8 - Dentro do Path, Clique em NOVO e cole o caminho da pasta do Android
	4.9 - Adione tambem as variáveis 
		4.9.1 %ANDROID_HOME%\tools
		4.9.2 %ANDROID_HOME%\tools\bin
		4.9.3 %ANDROID_HOME%\platform-tools
		4.9.4 C:\Program Files\Android\jdk\microsoft_dist_openjdk_1.8.0.25
		4.9.4 C:\Users\andre.carvalho\AppData\Local\Android\Sdk
		4.9.5 C:\Users\andre.carvalho\AppData\Local\Android\Sdk\platform-tools
		
5 - Clicar em OK na tela do Path, Clicar em Ok na tela Variáveis de Ambiente e Clicar em OK da tela Propriedades do Sistema
		
6 - Agora abra o Visual Studio

	6.1 - Crie um projeto MSTest
	6.2 - Agora no menu superior Clique em "Tools/Ferramentas -> Android -> Android Device Manager.../Gerenciador de Dispositivos Android"
	6.3 - Crie um emulador e inicie ele
	6.4 - Após iniciar o Emulador, abra o Prompt de Comando ou PowerShell e execute o comando "adb devices"
	6.5 - Caso tudo ocorra corretamente, o emulador deve ser listado (geralmente o nome dele vai ser emulador emulator-5554)
	
7 - Agora no projeto MSTest criado

	7.1 - Clique com o botão direito do mouse em cima do Projeto 
	7.2 - Clique em Manage NuGet Package / Gerenciador de pacotes NuGet
	7.3 - Agora vamos instalar as bibliotecas necessarias
		7.3.1 - Digite Appium na barra de pesquisa e instale a versão mais nova do Appium.WebDriver
		7.3.2 - Digite Selenium na barra de pesquisa e instale a versão mais nova do Selenium.WebDriver
		7.3.3 - Digite Selenium na barra de pesquisa e instale a versão mais nova do Selenium.Support
		7.3.4 - Caso os teste sejam feitos com BDD será necessario instalar mais algumas bibliotecas
				-> NUnit e NUnit3TestAdapter na versão mais recente
				-> SpecFlow e SpecRun.SpecFlow na versão mais recente
				-> SpecFlow.Tools.MsBuild.Generation na versão mais recente
	7.4 - Clique com o botão direito do mouse em cima do Projeto novamente 
	7.5 - Clique em Build
		
8 - Caso tenha feito o download de algum projeto já exitente deverá fazer:

	8.1 - Abrir o projeto no Visual Studio
	8.2 - Clique com o botão direito do mouse em cima da Solution
	8.3 - Clique em Restore NuGet Package / Restaurar de pacotes NuGet
	8.4 - Clique com o botão direito do mouse em cima da Solution 
	8.5 - Clique em Build	
	OBS: Se a opção de restaurar o pacotes Nuget não funcionar deverá ser seguido os passos 7.1 até 7.5 para instalar os pacotes do projeto	
	
9 - Comandos que vão auxiliar na identificação, instalação e verificação do dispositivo conectado ao computador (Emulador e Fisico)

	9.1 - Abra o CMD ou PowerShell
	9.2 - Execute os comandos "adb devices" para listar todos os disposivitos conectados
	9.3 - Ir na pasta onde o apk do app está instalado e executar "adb install NomeDoApk"
	9.4 - Para verificar o nome do AppPackage executar primeiro "adb shell" e depois "dumpsys window windows | grep -E 'mCurrentFocus|mFocusedApp'"
	9.5 - Para desinstalar o app executar "adb uninstall NomeDoApk"
	
10 - Configurando o Visual Studio para exibir o Test Explorer

	10.1 - No menu superior clique em Test / Teste
	10.2 - Dentro do submenu, clicar em Test Explorer / 
	10.3 - Será aberto uma nova telva contendo todos os testes do projeto e ela pode ser fixado dentro do Visual Studio
	10.4 - Para fixa-la basta clicar e "arrasta-la" para onde deseje fixa-la

11 - Mapaer os elementos da tela do app

	11.1 - Para mapear os elementos da tela do app podemos usar varias ferramentas vou listar algumas delas. A primeira:
		11.1.0 - Dentro do Visual Studio, no menu clique em "Tools/Ferramentas -> Android -> Android Device Monitor/Monitor de Dispositivos Android"
		11.1.1 - Quando o Android Device Monitor abrir será possível ver todos os dispositos conectados ao computador
		11.1.2 - Clique no dispositivo
		11.1.3 - Após clicar no nome do dispositivo, dois ícones vão ser habilitados o "Screen Capture (icone de camera)" e "Dump view Hierarchy for UI Automator(icone de celular)"
		11.1.4 - Clicar no "Dump view Hierarchy for UI Automator(icone de celular)" para tirar um print da tela do app 
		11.1.5 - Quando a imagem carregar será possível ver todas as caracteristicas dos elementos da tela
	11.2 - A segunda:
		11.2.0 - Abrir o local onde foi instalado o Android (C:\Users\SEU.USUARIO.DA.MAQUINA\AppData\Local\Android\Sdk ou C:\Program Files (x86)\Android\android-sdk\tools\bin)
		11.2.1 - Abrir a pasta Tools
		11.2.2 - Abrir a pasta bin
		11.2.3 - Executar o bat "uiautomatorviewer.bat"
		11.2.4 - Quando a tela abrir clique em "Device Screenshot (uiautomator dump)" (icone de celular)
		11.2.5 - Quando a imagem carregar será possível ver todas as caracteristicas dos elementos da tela
	11.3 - A terceira:
		11.3.1 - Caso tenha feio o download do Appium desktop, abra o software 
		11.3.2 - Vá na aba Advanced e marque o checkbox "Allow Session Override" (MUITO IMPORTANTE FAZER ISSO)
		11.3.2 - Clique no botão "Start Server v1.VersãoInstalada" e espere o servidor startar
		11.3.3 - Clique em Start Inspector Session (icone de Lupa)
		OBS: Se o servidor demorar muito a startar va na aba Automatic Server -> Advanced Settings -> Marque e desmarque algum checkbox
		11.3.4 - No campo JSON Representation, clique em Edit (icone de lapis) e coloque as configurações do dispositivos (Desired Capabilities)
		11.3.5 - Clique em Save (icone de disket) dentro do JSON Representation
		11.3.6 - Clique no botão Start Session
		11.3.7 - Quando a tela carregar será possível ver todas as caracteristicas dos elementos da tela
		OBS: Para o Appium inspector funcionar é necessario estar com alguem dispositivo ativo no computador (Emulador ou Fisico)

