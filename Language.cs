using System.Windows.Controls;

namespace GlyphScan {
sealed partial class Studio {
    bool ru;
    string T(string russian,string english){return ru?russian:english;}
    string DisplayName(){return filename??T("Ицуки  ·  Демо","Itsuki  ·  Demo");}
    internal void SetLanguage(bool russian){
        ru=russian;
        Btn("Language").Content=T("RU / EN","EN / RU");
        Btn("Language").ToolTip=T("Switch to English","Переключить на русский");
        Btn("Open").ToolTip=T("Открыть изображение","Open image")+" (Ctrl+O)";
        Btn("Full").ToolTip=T("На весь экран","Full screen")+" (F11)";
        Btn("Play").ToolTip=T("Пауза / продолжить (Пробел)","Pause / resume (Space)");
        Btn("Replay").ToolTip=T("Сначала","Replay")+" (R)";
        Btn("Reset").ToolTip=T("Сбросить настройки","Reset settings");
        Btn("SaveTxt").ToolTip=T("Текст без цвета, с сохранением пробелов","Plain text with spacing preserved")+" (Ctrl+T)";
        Btn("Save").ToolTip=T("PNG, анимированный HTML или TXT","PNG, animated HTML or TXT")+" (Ctrl+S)";
        Label("OpenText").Text=T("Открыть фото","Open image");
        Label("SettingsText").Text=T("Настройки","Settings");
        Label("PaletteText").Text=T("Палитра","Palette");
        Get<RadioButton>("ColorMode").Content=T("Цвет","Color");
        Get<RadioButton>("Mono").Content=T("Ч/Б","Mono");
        Get<RadioButton>("Matrix").Content=T("Матрица","Matrix");
        Label("ColsText").Text=T("Символов в строке","Characters per line");
        Label("BrightnessText").Text=T("Яркость","Brightness");
        Label("DurationText").Text=T("Время отрисовки","Reveal duration");
        Label("LoopText").Text=T("Автоповтор","Loop playback");
        Label("Busy").Text=T("Собираю символы…","Rendering ASCII…");
        Label("DropText").Text=T("Отпустите, чтобы начать отрисовку","Drop to render");
        Label("Hint").Text=T("Перетащите фото в окно или нажмите Ctrl+V для вставки","Drop an image here or press Ctrl+V to paste from the clipboard.");
        Label("TxtText").Text=T("Сохранить в TXT","Save as TXT");
        Label("SaveText").Text=T("Сохранить как…","Save as…");
        if(result!=null)Label("FileLabel").Text=DisplayName();
        Labels();
    }
}
}
