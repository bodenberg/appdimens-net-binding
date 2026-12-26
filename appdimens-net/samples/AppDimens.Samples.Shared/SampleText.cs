namespace AppDimens.Samples;

/// <summary>A text of the samples in English and in Portuguese.</summary>
public readonly record struct SampleText(string En, string Pt)
{
    public string Get(bool portuguese) => portuguese ? Pt : En;

    public static implicit operator SampleText((string En, string Pt) text) => new(text.En, text.Pt);
}

/// <summary>Labels shared by the sample apps.</summary>
public static class SampleLabels
{
    public static readonly SampleText Subtitle = (
        "One catalog, the same numbers on every platform. Resize the window or pick a screen: everything is recalculated.",
        "Um catálogo, os mesmos números em todas as plataformas. Mude o tamanho da janela ou escolha uma tela: tudo é recalculado.");
    public static readonly SampleText Strategy = ("Strategy", "Estratégia");
    public static readonly SampleText Screen = ("Screen", "Tela");
    public static readonly SampleText FontScale = ("Font scale", "Escala de fonte");
    public static readonly SampleText Portuguese = ("Português", "Português");
    public static readonly SampleText Preview = ("Card with the chosen strategy", "Cartão com a estratégia escolhida");
    public static readonly SampleText CardTitle = ("Weekend trip", "Viagem de fim de semana");
    public static readonly SampleText CardBody = (
        "Padding, icon, corners, text and button come from the strategy above.",
        "Espaços, ícone, cantos, texto e botão vêm da estratégia acima.");
    public static readonly SampleText CardButton = ("Book now", "Reservar");
    public static readonly SampleText Resize = ("Auto-resize: the box chooses the size", "Auto-resize: a caixa escolhe o tamanho");
    public static readonly SampleText ResizeHint = ("Drag to change the width of the box", "Arraste para mudar a largura da caixa");
    public static readonly SampleText ResizeSentence = ("This sentence always fits", "Esta frase sempre cabe");
    public static readonly SampleText Xaml = ("Live XAML: no code, follows the window", "XAML vivo: sem código, acompanha a janela");
    public static readonly SampleText Portrait = ("portrait", "retrato");
    public static readonly SampleText Landscape = ("landscape", "paisagem");
}
