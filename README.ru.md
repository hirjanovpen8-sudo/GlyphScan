<p align="center"><img src="docs/reveal.gif" alt="Портрет из цветных символов постепенно появляется сверху вниз" width="100%"></p>

<p align="center"><a href="README.md">English</a> · <b>Русский</b></p>

<h1 align="center">GlyphScan</h1>
<p align="center">Перетащите картинку в окно и смотрите, как из символов строка за строкой складывается портрет.</p>
<p align="center"><a href="https://github.com/hirjanovpen8-sudo/GlyphScan/releases/latest/download/GlyphScan-Portable.zip"><img alt="Скачать ZIP" src="https://img.shields.io/badge/Скачать-Portable_ZIP-70f6cb?style=for-the-badge&labelColor=20262e"></a> <a href="https://github.com/hirjanovpen8-sudo/GlyphScan/releases/latest/download/GlyphScan.exe"><img alt="Скачать EXE" src="https://img.shields.io/badge/Windows-EXE-91caff?style=for-the-badge&labelColor=20262e"></a></p>

### Быстрый старт

1. [Скачайте ZIP](https://github.com/hirjanovpen8-sudo/GlyphScan/releases/latest/download/GlyphScan-Portable.zip), распакуйте и запустите **GlyphScan.exe**. Установка, регистрация и Python не нужны. Программа работает без интернета на встроенном в Windows компоненте .NET Framework.
2. Перетащите в окно PNG, JPEG, BMP, TIFF или GIF (первый кадр), вставьте картинку через **Ctrl+V** или попробуйте встроенный пример.
3. Выберите палитру: **Цвет**, **Ч/Б** или **Матрица**. Начните с 90 символов в строке для крупных знаков или с 216 для детального портрета. Задайте длительность от 1 до 30 секунд и нажмите **R** для повтора.

<img src="docs/russian.png" alt="Русский интерфейс GlyphScan с готовым портретом" width="100%">

### Как поделиться результатом

| Что хотите отправить | Формат | Как открыть |
| --- | --- | --- |
| Символы для копирования | **TXT** · Ctrl+T | В Блокноте выберите шрифт Consolas и отключите перенос строк. В тексте нет цвета. |
| Готовую картинку | **PNG** | В любом просмотрщике. Даже на паузе сохранится весь портрет. |
| Цветную анимацию | **HTML** | В браузере, без установки программы. Щелчок повторяет анимацию. |

Чтобы передать саму программу, отправьте **GlyphScan-Portable.zip** из [раздела релизов](https://github.com/hirjanovpen8-sudo/GlyphScan/releases/latest). Внутри один EXE. Архив «Source code» содержит исходники, а не готовую программу.

### Управление

| Действие | Клавиши |
| --- | --- |
| Открыть / вставить | `Ctrl+O` / `Ctrl+V` |
| Пауза или продолжение / повтор | `Пробел` / `R` |
| Полный экран / выход | `F11` / `Esc` |
| Сохранить TXT / выбрать формат | `Ctrl+T` / `Ctrl+S` |

Кнопка **RU / EN** в верхней панели меняет язык без перезапуска анимации. На русской Windows программа открывается на русском, на остальных — на английском.

### Сборка под Windows

В корне проекта запустите `build.cmd`. Результат — `bin\GlyphScan.exe`. Команда `build.cmd test` дополнительно проверит отрисовку WPF, локализацию и экспорт. Используется компилятор C# из .NET Framework в составе Windows 10/11, без NuGet. Скрипты Python нужны только для обновления значка и картинок в документации.

В демонстрации использован кадр с Ицуки Накано из «Пяти невест». Права на изображение принадлежат правообладателям.
