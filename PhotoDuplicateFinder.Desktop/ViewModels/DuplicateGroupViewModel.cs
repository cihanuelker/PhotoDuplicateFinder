using System.Collections.ObjectModel;

namespace PhotoDuplicateFinder.Desktop.ViewModels;

public class DuplicateGroupViewModel
{
    public ObservableCollection<ImageItemViewModel> Images { get; } = [];
    public int Count => Images.Count;
}
