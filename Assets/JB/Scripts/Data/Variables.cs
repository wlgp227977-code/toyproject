using System;

public enum Languages
{
    Korean,
    English,
    Japanese
}

public static class Variables
{
    private static Languages language = Languages.Korean;

    public static event Action OnLanguageChanged;

    public static Languages Language
    {
        get => language;

        set
        {
            if(language == value)
            {
                return;
            }

            language = value;
            OnLanguageChanged?.Invoke();
        }
    }
}
