namespace aula.Shared;

/// <summary>
/// Animações fluidas (stagger em cascata e micro-interações elásticas).
/// </summary>
public static class MotionEffects
{
    public static async Task AnimatePageAsync(VisualElement? root, int staggerMs = 60)
    {
        if (root is null)
            return;

        var container = root is ScrollView sv ? sv.Content : root;
        if (container is not Layout layout)
            return;

        var targets = layout.Children.OfType<VisualElement>().Where(v => v.IsVisible).ToList();
        if (targets.Count == 0)
            return;

        foreach (var item in targets)
        {
            item.CancelAnimations();
            item.Opacity = 0;
            item.TranslationY = 24;
            item.Scale = 0.97;
        }

        var tasks = targets.Select((el, i) => AnimateItemAsync(el, i * staggerMs)).ToList();
        await Task.WhenAll(tasks);
    }

    public static async Task AnimateListStaggerAsync(Layout? listContainer, int staggerMs = 65)
    {
        if (listContainer is null)
            return;

        var items = listContainer.Children.OfType<VisualElement>().Where(v => v.IsVisible).ToList();
        if (items.Count == 0)
            return;

        foreach (var item in items)
        {
            item.CancelAnimations();
            item.Opacity = 0;
            item.TranslationY = 24;
            item.Scale = 0.97;
        }

        var tasks = items.Select((el, i) => AnimateItemAsync(el, i * staggerMs)).ToList();
        await Task.WhenAll(tasks);
    }

    public static async Task AnimateItemAsync(VisualElement? element, int delayMs)
    {
        if (element is null)
            return;

        element.CancelAnimations();
        element.Opacity = 0;
        element.TranslationY = 24;
        element.Scale = 0.97;

        try
        {
            if (delayMs > 0)
                await Task.Delay(delayMs);

            await Task.WhenAll(
                element.FadeToAsync(1, 260, Easing.CubicOut),
                element.TranslateToAsync(0, 0, 340, Easing.SpringOut),
                element.ScaleToAsync(1.0, 340, Easing.SpringOut));
        }
        finally
        {
            element.Opacity = 1;
            element.TranslationY = 0;
            element.Scale = 1.0;
        }
    }

    public static async Task AnimateTapAsync(VisualElement? view)
    {
        if (view is null)
            return;

        view.CancelAnimations();
        try
        {
            await view.ScaleToAsync(0.95, 65, Easing.CubicOut);
            await view.ScaleToAsync(1.0, 100, Easing.SpringOut);
        }
        finally
        {
            view.Scale = 1.0;
        }
    }
}
