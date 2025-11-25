using System.Globalization;

namespace ToDoList_EkremLadikli;

// 1. TARİH KONTROLÜ: Tarih geçmişse KIRMIZI, değilse SİYAH renk döner.
public class DateToColorConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is DateTime date)
        {
            
            if (date.Date < DateTime.Now.Date)
            {
                return Colors.Red; 
            }
        }
        return Colors.Black; 
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

public class CompletedToStrikethroughConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is bool isCompleted && isCompleted)
        {
            return TextDecorations.Strikethrough; 
        }
        return TextDecorations.None; 
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}