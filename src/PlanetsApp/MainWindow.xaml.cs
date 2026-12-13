using System.Windows;
using System.Windows.Controls;

namespace PlanetsApp;

public partial class MainWindow : Window
{
    private readonly Dictionary<string, string> _information = new()
    {
        ["Меркурий"] = "Меркурий — ближайшая к Солнцу и наименьшая планета системы. Он почти не имеет атмосферы, а его поверхность покрыта кратерами.",
        ["Венера"] = "Венера — вторая планета от Солнца. Плотная атмосфера из углекислого газа создаёт сильный парниковый эффект.",
        ["Земля"] = "Земля — третья планета от Солнца. На ней существует жидкая вода и известная нам жизнь. Естественный спутник — Луна.",
        ["Марс"] = "Марс — четвёртая планета от Солнца. Красноватый цвет поверхности связан с оксидами железа. У Марса два небольших спутника.",
        ["Юпитер"] = "Юпитер — крупнейшая планета Солнечной системы. Это газовый гигант с мощной атмосферой и Большим красным пятном.",
        ["Сатурн"] = "Сатурн — газовый гигант, известный системой колец, состоящих главным образом из частиц льда и камня.",
        ["Уран"] = "Уран — ледяной гигант с голубоватым оттенком. Его ось вращения сильно наклонена, поэтому он как бы вращается «на боку».",
        ["Нептун"] = "Нептун — восьмая и наиболее удалённая от Солнца планета. В его атмосфере наблюдаются чрезвычайно сильные ветры."
    };

    public MainWindow()
    {
        InitializeComponent();
        foreach (string planet in _information.Keys)
            PlanetsList.Items.Add(planet);
        PlanetsList.SelectedItem = "Марс";
    }

    private void PlanetsList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (PlanetsList.SelectedItem is string planet && _information.TryGetValue(planet, out string? text))
            InfoText.Text = $"{planet}\n\n{text}";
    }
}
