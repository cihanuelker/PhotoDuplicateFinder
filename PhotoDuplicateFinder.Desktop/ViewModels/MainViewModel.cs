using Microsoft.Win32;
using PhotoDuplicateFinder.Core.Interfaces;
using PhotoDuplicateFinder.Core.Models;
using System.Collections.ObjectModel;
using System.IO;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace PhotoDuplicateFinder.Desktop.ViewModels;

public class MainViewModel : BaseViewModel
{
    private readonly IFileScanner _scanner;
    private readonly IImageHasher _hasher;
    private readonly IDuplicateFinder _finder;

    private string _selectedFolder = string.Empty;
    public string SelectedFolder
    {
        get => _selectedFolder;
        set => Set(ref _selectedFolder, value);
    }

    private bool _isScanning;
    public bool IsScanning
    {
        get => _isScanning;
        set
        {
            Set(ref _isScanning, value);
            StartScanCommand_RaiseCanExecuteChanged();
        }
    }

    private int _progress;
    public int Progress
    {
        get => _progress;
        set => Set(ref _progress, value);
    }

    public ObservableCollection<DuplicateGroupViewModel> ExactGroups { get; } = [];
    public ObservableCollection<DuplicateGroupViewModel> SimilarGroups { get; } = [];

    public ICommand BrowseFolderCommand { get; }
    public ICommand StartScanCommand { get; }
    public ICommand CancelCommand { get; }

    private CancellationTokenSource? _cts;

    public MainViewModel(IFileScanner scanner, IImageHasher hasher, IDuplicateFinder finder)
    {
        _scanner = scanner;
        _hasher = hasher;
        _finder = finder;

        BrowseFolderCommand = new RelayCommand(_ => BrowseFolder());
        StartScanCommand = new RelayCommand(async _ => await StartScanAsync(), _ => !IsScanning && !string.IsNullOrWhiteSpace(SelectedFolder));
        CancelCommand = new RelayCommand(_ => _cts?.Cancel(), _ => IsScanning);
    }

    private void StartScanCommand_RaiseCanExecuteChanged()
    {
        (StartScanCommand as RelayCommand)?.RaiseCanExecuteChanged();
        (CancelCommand as RelayCommand)?.RaiseCanExecuteChanged();
    }

    private void BrowseFolder()
    {
        var dlg = new OpenFolderDialog
        {
            Title = "Ordner wählen",
            Multiselect = false
        };

        bool? result = dlg.ShowDialog();

        if (result == true)
        {
            SelectedFolder = dlg.FolderName;
            StartScanCommand_RaiseCanExecuteChanged();
        }
    }

    public async Task StartScanAsync()
    {
        if (string.IsNullOrWhiteSpace(SelectedFolder)) return;

        IsScanning = true;
        Progress = 0;
        ExactGroups.Clear();
        SimilarGroups.Clear();
        _cts = new CancellationTokenSource();
        var token = _cts.Token;

        try
        {
            var images = await Task.Run(() => _scanner.Scan(SelectedFolder), token);

            int total = images.Count;
            int done = 0;

            IProgress<int> progress = new Progress<int>(p => Progress = p);

            await Task.Run(() =>
            {
                foreach (var img in images)
                {
                    token.ThrowIfCancellationRequested();

                    img.FileHash = _hasher.ComputeFileHash(img.Path);

                    try { img.PerceptualHash = _hasher.ComputePerceptualHash(img.Path); }
                    catch { }

                    done++;
                    int p = (int)(done * 100.0 / Math.Max(1, total));
                    progress.Report(p);
                }
            }, token);

            var exact = await Task.Run(() => _finder.FindExactDuplicates(images), token);
            var similar = await Task.Run(() => _finder.FindSimilarDuplicates(images, tolerance: 6), token);

            FillGroups(exact, ExactGroups);
            FillGroups(similar, SimilarGroups);
        }
        catch (OperationCanceledException) { }
        finally
        {
            IsScanning = false;
            _cts?.Dispose();
            _cts = null;
            StartScanCommand_RaiseCanExecuteChanged();
        }
    }

    private static void FillGroups(IList<DuplicateGroup> groups, ObservableCollection<DuplicateGroupViewModel> target)
    {
        foreach (var g in groups)
        {
            var gvm = new DuplicateGroupViewModel();
            foreach (var img in g.Images)
                gvm.Images.Add(new ImageItemViewModel(img.Path, img.FileSize, LoadThumbnail(img.Path, 160)));
            target.Add(gvm);
        }
    }

    private static BitmapImage? LoadThumbnail(string path, int decodeWidth)
    {
        try
        {
            using var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            var bmp = new BitmapImage();
            bmp.BeginInit();
            bmp.CacheOption = BitmapCacheOption.OnLoad;
            bmp.DecodePixelWidth = decodeWidth;
            bmp.StreamSource = fs;
            bmp.EndInit();
            bmp.Freeze();
            return bmp;
        }
        catch { return null; }
    }

}
