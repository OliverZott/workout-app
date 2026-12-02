using System.Windows.Input;

namespace workout_app.Pages.Controls;

public partial class DateRangeSelector : ContentView
{
    public static readonly BindableProperty SelectedRangeProperty =
       BindableProperty.Create(nameof(SelectedRange), typeof(RangeType), typeof(DateRangeSelector), RangeType.Week, BindingMode.TwoWay, propertyChanged: OnSelectionChanged);

    public static readonly BindableProperty RangeSelectedCommandProperty =
        BindableProperty.Create(nameof(RangeSelectedCommand), typeof(ICommand), typeof(DateRangeSelector));

    public static readonly BindableProperty FirstRangeTextProperty =
        BindableProperty.Create(nameof(FirstRangeText), typeof(string), typeof(DateRangeSelector), "Woche");

    public static readonly BindableProperty SecondRangeTextProperty =
        BindableProperty.Create(nameof(SecondRangeText), typeof(string), typeof(DateRangeSelector), "Monat");

    public static readonly BindableProperty ThirdRangeTextProperty =
        BindableProperty.Create(nameof(ThirdRangeText), typeof(string), typeof(DateRangeSelector), "Max");

    public static readonly BindableProperty FirstRangeValueProperty =
        BindableProperty.Create(nameof(FirstRangeValue), typeof(string), typeof(DateRangeSelector), "Week", propertyChanged: OnSelectionChanged);

    public static readonly BindableProperty SecondRangeValueProperty =
        BindableProperty.Create(nameof(SecondRangeValue), typeof(string), typeof(DateRangeSelector), "Month", propertyChanged: OnSelectionChanged);

    public static readonly BindableProperty ThirdRangeValueProperty =
        BindableProperty.Create(nameof(ThirdRangeValue), typeof(string), typeof(DateRangeSelector), "Max", propertyChanged: OnSelectionChanged);

    public RangeType SelectedRange
    {
        get => (RangeType)GetValue(SelectedRangeProperty);
        set => SetValue(SelectedRangeProperty, value);
    }

    public ICommand RangeSelectedCommand
    {
        get => (ICommand)GetValue(RangeSelectedCommandProperty);
        set => SetValue(RangeSelectedCommandProperty, value);
    }

    public string FirstRangeText
    {
        get => (string)GetValue(FirstRangeTextProperty);
        set => SetValue(FirstRangeTextProperty, value);
    }

    public string SecondRangeText
    {
        get => (string)GetValue(SecondRangeTextProperty);
        set => SetValue(SecondRangeTextProperty, value);
    }

    public string ThirdRangeText
    {
        get => (string)GetValue(ThirdRangeTextProperty);
        set => SetValue(ThirdRangeTextProperty, value);
    }

    public string FirstRangeValue
    {
        get => (string)GetValue(FirstRangeValueProperty);
        set => SetValue(FirstRangeValueProperty, value);
    }

    public string SecondRangeValue
    {
        get => (string)GetValue(SecondRangeValueProperty);
        set => SetValue(SecondRangeValueProperty, value);
    }

    public string ThirdRangeValue
    {
        get => (string)GetValue(ThirdRangeValueProperty);
        set => SetValue(ThirdRangeValueProperty, value);
    }

    // Highlight the button whose value matches the selected range, so any range can sit in any slot
    public bool IsFirstSelected => SelectedRange.ToString() == FirstRangeValue;
    public bool IsSecondSelected => SelectedRange.ToString() == SecondRangeValue;
    public bool IsThirdSelected => SelectedRange.ToString() == ThirdRangeValue;

    private static void OnSelectionChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var selector = (DateRangeSelector)bindable;
        selector.OnPropertyChanged(nameof(IsFirstSelected));
        selector.OnPropertyChanged(nameof(IsSecondSelected));
        selector.OnPropertyChanged(nameof(IsThirdSelected));
    }

    public DateRangeSelector()
    {
        InitializeComponent();
        // Scope to the inner content only; setting it on the control itself would hide the page's view model from the consumer's bindings
        Content.BindingContext = this;
    }
}