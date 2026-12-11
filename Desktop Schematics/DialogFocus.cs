using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;

namespace MonitorPresets
{
    // Возврат клавиатурного фокуса элементу, который открыл диалог.
    // Диалоги вызываются модально, но WPF не гарантирует, что после закрытия
    // фокус вернётся именно на кнопку/пункт меню, а не «потеряется» в окне.
    public static class DialogFocus
    {
        public static void Remember(Window window)
        {
            if (window == null) return;
            IInputElement before = Keyboard.FocusedElement;
            window.Closed += delegate
            {
                window.Dispatcher.BeginInvoke(new Action(delegate
                {
                    FrameworkElement element = before as FrameworkElement;
                    if (element != null && element.IsVisible && element.IsEnabled)
                        element.Focus();
                }), DispatcherPriority.Input);
            };
        }

        // Начальный фокус диалога: первое поле или основной список.
        public static void Init(Window window, FrameworkElement initial)
        {
            if (window == null || initial == null) return;
            window.Loaded += delegate
            {
                window.Dispatcher.BeginInvoke(new Action(delegate
                {
                    if (initial.IsVisible && initial.IsEnabled)
                        initial.Focus();
                }), DispatcherPriority.Input);
            };
        }
    }
}
