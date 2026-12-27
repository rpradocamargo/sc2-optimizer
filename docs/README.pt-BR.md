<p align="center"><img src="logo.png" width="96" alt=""></p>

<h1 align="center">SC2 Optimizer</h1>

<p align="center">Mantém o StarCraft II nos seus núcleos de desempenho. Um botão, nada mais para aprender.</p>

<p align="center"><a href="../README.md">English</a> · <a href="README.es.md">Español</a> · <b>Português (Brasil)</b> · <a href="README.de.md">Deutsch</a> · <a href="README.fr.md">Français</a> · <a href="README.it.md">Italiano</a> · <a href="README.ru.md">Русский</a> · <a href="README.ja.md">日本語</a> · <a href="README.ko.md">한국어</a> · <a href="README.zh-Hans.md">简体中文</a></p>

<p align="center">
  <img src="screenshots/pt-BR/2-optimized-dark.png" width="420" alt="SC2 Optimizer com o StarCraft II nos núcleos P, tema escuro">
  <img src="screenshots/pt-BR/3-optimized-light.png" width="420" alt="A mesma tela no tema claro">
</p>

<p align="center">
  <a href="https://apps.microsoft.com/detail/9PCBL6F3K6W6?mode=direct"><img src="https://get.microsoft.com/images/pt-br%20dark.svg" width="200" alt="Baixe na Microsoft"></a>
</p>

## O que ele faz

Processadores Intel de 12ª geração em diante misturam **núcleos P** rápidos com **núcleos E** menores. O StarCraft II depende muito de uma ou duas threads, e quando o Windows coloca essas threads num núcleo E, as lutas grandes engasgam.

O SC2 Optimizer espera pelo `SC2_x64.exe` e mantém o jogo nos núcleos P. É a mesma coisa que este comando que muita gente roda na mão antes de cada partida:

```powershell
(Get-Process SC2_x64).ProcessorAffinity = 0x0FFF   # i5-13400F: os núcleos P são os processadores lógicos 0-11
```

A diferença é que o app descobre os núcleos P do **seu** processador pelo próprio Windows (`GetSystemCpuSetInformation`), faz isso toda vez que o jogo abre e devolve a afinidade original quando você desliga.

Num processador sem núcleos E (a maioria dos AMD Ryzen e Intel mais antigos) não há nada para mover, e o app avisa em vez de fingir.

## A interface inteira

| Opção | O que faz |
|---|---|
| **Otimizador** ligado / desligado | Ligado: o StarCraft II vai para os núcleos P assim que abre. Desligado: o jogo volta na hora para a afinidade original. |
| **Iniciar com o Windows** | Abre discretamente na bandeja quando você entra no Windows, pronto antes de você abrir o jogo. Desligado por padrão. |
| **Fechar quando o StarCraft II fechar** | Ligado: o app fecha junto com o jogo. Desligado: fica na bandeja, pronto para a próxima partida. Desligado por padrão. |
| **Atualizar automaticamente** (versão do GitHub) | Instala as novas versões do GitHub e só reinicia com a janela fechada e o jogo fechado. Ligado por padrão. A versão da Store é atualizada pela Store. |
| **Idioma** (barra superior) | English, Español, Português (Brasil), Deutsch, Français, Italiano, Русский, 日本語, 한국어 e 简体中文. Segue o idioma do Windows até você escolher um. |
| **Tema** (barra superior) | Lua para escuro, sol para claro. Enquanto você não mexer, segue o Windows. |
| **Doar** (barra superior) | Abre o PayPal, se quiser apoiar o projeto. |

Fechar a janela deixa o app de olho pela bandeja. Clique com o botão direito no ícone para sair.

## Instalação

- **Microsoft Store (recomendado)**: [Baixe na Microsoft](https://apps.microsoft.com/detail/9PCBL6F3K6W6?mode=direct). A versão da Store é assinada pela Microsoft, então o SmartScreen não reclama, e ela se atualiza sozinha.
- **GitHub**: baixe o `SC2Optimizer.exe` em [Releases](https://github.com/rpradocamargo/sc2-optimizer/releases) e execute. Sem instalador, sem runtime para instalar (o .NET Framework 4.8 já vem no Windows 10 e 11). Confira o download com o arquivo `.sha256` ao lado.

> **Aviso do Windows SmartScreen.** O download do GitHub ainda não tem assinatura digital, então na primeira vez o Windows pode mostrar *"O Windows protegeu o computador"*. Clique em **Mais informações** e depois em **Executar assim mesmo**. Isso acontece com qualquer app novo sem assinatura, e só uma vez por download. A versão da Microsoft Store é assinada pela Microsoft e não mostra o aviso.

Se o StarCraft II estiver rodando como administrador, o Windows não deixa um app comum mexer nele. O app avisa e oferece reiniciar como administrador.

## O que ele nunca faz

Sem injeção, sem hooks, sem overlay, nada que mexa na memória ou nos arquivos do jogo. Ele altera uma propriedade padrão do Windows (`ProcessorAffinity`) em um único processo, a mesma que o *Definir afinidade* do Gerenciador de Tarefas altera. Sem serviços, sem mudar o plano de energia. O único acesso à rede é a busca de atualizações da versão do GitHub, que você pode desligar. A única coisa que ele adiciona ao Windows é a entrada de inicialização, e só se você ligar *Iniciar com o Windows*.

As configurações ficam em `%APPDATA%\SC2Optimizer\settings.ini`.

## Apoie

O SC2 Optimizer é gratuito, sem anúncios e sem rastreamento. Se ele deixou suas partidas mais lisas, você pode
[**doar pelo PayPal**](https://www.paypal.com/donate/?hosted_button_id=7V8NP5HAPYMB6). O botão *Doar* também fica no topo do app e no menu da bandeja.

## Licença

MIT. StarCraft é uma marca registrada da Blizzard Entertainment, Inc. Este projeto não é afiliado nem endossado pela Blizzard.
