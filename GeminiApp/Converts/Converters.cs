using System.Globalization;

namespace GeminiApp.Converters;

public class BoolToAlignmentConverter : IValueConverter
{
    public object Convert(object? value, Type t, object? p, CultureInfo c)
        => value is true ? LayoutOptions.End : LayoutOptions.Start;
    public object ConvertBack(object? value, Type t, object? p, CultureInfo c)
        => throw new NotImplementedException();
}

public class BoolToColorConverter : IValueConverter
{
    public Color UserColor { get; set; } = Color.FromArgb("#6200EE");
    public Color BotColor { get; set; } = Color.FromArgb("#2D2D2D");

    public object Convert(object? value, Type t, object? p, CultureInfo c)
        => value is true ? UserColor : BotColor;
    public object ConvertBack(object? value, Type t, object? p, CultureInfo c)
        => throw new NotImplementedException();
}

public class BoolToTextColorConverter : IValueConverter
{
    public object Convert(object? value, Type t, object? p, CultureInfo c)
        => value is true ? Colors.White : Color.FromArgb("#E0E0E0");
    public object ConvertBack(object? value, Type t, object? p, CultureInfo c)
        => throw new NotImplementedException();
}

public class NullToBoolConverter : IValueConverter
{
    public object Convert(object? value, Type t, object? p, CultureInfo c)
        => value is not null;
    public object ConvertBack(object? value, Type t, object? p, CultureInfo c)
        => throw new NotImplementedException();
}