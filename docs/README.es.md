<p align="center"><img src="logo.png" width="96" alt=""></p>

<h1 align="center">SC2 Optimizer</h1>

<p align="center">Mantiene StarCraft II en tus núcleos de rendimiento. Un interruptor y nada más que aprender.</p>

<p align="center"><a href="../README.md">English</a> · <b>Español</b> · <a href="README.pt-BR.md">Português (Brasil)</a> · <a href="README.de.md">Deutsch</a> · <a href="README.fr.md">Français</a> · <a href="README.it.md">Italiano</a> · <a href="README.ru.md">Русский</a> · <a href="README.ja.md">日本語</a> · <a href="README.ko.md">한국어</a> · <a href="README.zh-Hans.md">简体中文</a></p>

<p align="center">
  <img src="screenshots/es/2-optimized-dark.png" width="420" alt="SC2 Optimizer con StarCraft II en los núcleos P, tema oscuro">
  <img src="screenshots/es/3-optimized-light.png" width="420" alt="La misma pantalla con el tema claro">
</p>

<p align="center">
  <a href="https://apps.microsoft.com/detail/9PCBL6F3K6W6?mode=direct"><img src="https://get.microsoft.com/images/es%20dark.svg" width="200" alt="Consíguelo en Microsoft"></a>
</p>

## Qué hace

Las CPU Intel de 12.ª generación y posteriores combinan **núcleos P** rápidos con **núcleos E** más pequeños. StarCraft II depende mucho de uno o dos hilos, y cuando Windows los coloca en un núcleo E, las batallas grandes van a tirones.

SC2 Optimizer espera a `SC2_x64.exe` y lo mantiene en los núcleos P. Es lo mismo que este comando que mucha gente ejecuta a mano antes de cada partida:

```powershell
(Get-Process SC2_x64).ProcessorAffinity = 0x0FFF   # i5-13400F: los núcleos P son los procesadores lógicos 0-11
```

La diferencia es que la aplicación calcula los núcleos P de **tu** CPU a partir del propio Windows (`GetSystemCpuSetInformation`), lo hace cada vez que arranca el juego y devuelve la afinidad original cuando lo desactivas.

En una CPU sin núcleos E (la mayoría de AMD Ryzen e Intel antiguos) no hay nada que mover, y la aplicación lo dice en lugar de fingir.

## Toda la interfaz

| Opción | Qué hace |
|---|---|
| **Optimizador** activado / desactivado | Activado: StarCraft II pasa a los núcleos P en cuanto arranca. Desactivado: el juego recupera su afinidad original al instante. |
| **Iniciar con Windows** | Se abre en silencio en la bandeja al iniciar sesión, para estar listo antes de abrir el juego. Desactivado por defecto. |
| **Cerrar cuando se cierre StarCraft II** | Activado: la aplicación se cierra con el juego. Desactivado: sigue en la bandeja, lista para la próxima partida. Desactivado por defecto. |
| **Actualizar automáticamente** (versión de GitHub) | Instala las nuevas versiones desde GitHub y solo se reinicia con la ventana cerrada y sin el juego abierto. Activado por defecto. La versión de la Store la actualiza la Store. |
| **Idioma** (barra superior) | English, Español, Português (Brasil), Deutsch, Français, Italiano, Русский, 日本語, 한국어 y 简体中文. Sigue el idioma de Windows hasta que elijas uno. |
| **Tema** (barra superior) | Luna para oscuro, sol para claro. Mientras no lo toques, sigue a Windows. |
| **Donar** (barra superior) | Abre PayPal, por si quieres apoyar el proyecto. |

Cerrar la ventana deja la aplicación vigilando desde la bandeja. Haz clic derecho en el icono para salir.

## Instalación

- **Microsoft Store (recomendado)**: [Consíguelo en Microsoft](https://apps.microsoft.com/detail/9PCBL6F3K6W6?mode=direct). La versión de la Store está firmada por Microsoft, así que SmartScreen no avisa, y se actualiza sola.
- **GitHub**: descarga `SC2Optimizer.exe` desde [Releases](https://github.com/rpradocamargo/sc2-optimizer/releases) y ejecútalo. Sin instalador ni runtime que instalar (.NET Framework 4.8 viene con Windows 10 y 11). Comprueba la descarga con el archivo `.sha256` que la acompaña.

> **Aviso de Windows SmartScreen.** La descarga de GitHub aún no está firmada, así que la primera vez Windows puede mostrar *"Windows protegió tu PC"*. Haz clic en **Más información** y luego en **Ejecutar de todas formas**. Pasa con cualquier aplicación nueva sin firmar y solo una vez por descarga. La versión de la Microsoft Store está firmada por Microsoft y no muestra el aviso.

Si StarCraft II se ejecuta como administrador, Windows no deja que una aplicación normal lo toque. La aplicación te lo dirá y ofrecerá reiniciarse como administrador.

## Lo que nunca hace

Sin inyección, sin hooks, sin overlay, nada que toque la memoria o los archivos del juego. Cambia una propiedad estándar de Windows (`ProcessorAffinity`) en un solo proceso, la misma que cambia *Establecer afinidad* en el Administrador de tareas. Sin servicios, sin cambios en el plan de energía. El único acceso a la red es la búsqueda de actualizaciones de la versión de GitHub, que puedes desactivar. Lo único que añade a Windows es su entrada de inicio, y solo si activas *Iniciar con Windows*.

La configuración se guarda en `%APPDATA%\SC2Optimizer\settings.ini`.

## Apoyo

SC2 Optimizer es gratis, sin anuncios ni rastreo. Si te dio partidas más fluidas, puedes
[**donar con PayPal**](https://www.paypal.com/donate/?hosted_button_id=7V8NP5HAPYMB6). El botón *Donar* también está arriba en la aplicación y en el menú de la bandeja.

## Licencia

MIT. StarCraft es una marca comercial de Blizzard Entertainment, Inc. Este proyecto no está afiliado ni respaldado por Blizzard.
