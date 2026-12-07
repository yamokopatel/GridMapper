using Avalonia.Controls;
using GridMapper.ViewModels.Components;

namespace GridMapper.Views.Components;

public partial class NoticeWindow : Window
{
    public NoticeWindow(string notificationText)
    {
        NoticeWindowViewModel nwvm = new NoticeWindowViewModel(notificationText);
        this.DataContext = nwvm;
        InitializeComponent();
        this.Show();
    }
}