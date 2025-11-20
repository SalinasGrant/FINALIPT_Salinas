using System.Collections.ObjectModel;
using System.Windows;
using Carwash.Domain;
using Carwash.Framework.Repositories;
using Carwash.WPF.Commands;

namespace Carwash.WPF.ViewModels;

public sealed class MainViewModel : ViewModelBase
{
    private readonly IWashRecordRepository _repo;

    public ObservableCollection<WashRecord> Records { get; } = new();

    private WashRecord? _selected;
    public WashRecord? Selected
    {
        get => _selected;
        set
        {
            if (_selected != value)
            {
                _selected = value;
                OnPropertyChanged();
                UpdateCommand.RaiseCanExecuteChanged();
                DeleteCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public WashRecord NewRecord { get; } = new() { WashedAt = DateTime.Now };

    public RelayCommand LoadCommand { get; }
    public RelayCommand AddCommand { get; }
    public RelayCommand UpdateCommand { get; }
    public RelayCommand DeleteCommand { get; }

    public MainViewModel(IWashRecordRepository repo)
    {
        _repo = repo;

        LoadCommand = new RelayCommand(LoadAsync);
        AddCommand = new RelayCommand(AddAsync, CanAdd);
        UpdateCommand = new RelayCommand(UpdateAsync, () => Selected is not null);
        DeleteCommand = new RelayCommand(DeleteAsync, () => Selected is not null);
    }

    private async Task LoadAsync()
    {
        Records.Clear();
        var items = await _repo.GetAllAsync();
        foreach (var item in items) Records.Add(item);
    }

    private bool CanAdd()
    {
        return !string.IsNullOrWhiteSpace(NewRecord.CustomerName)
            && !string.IsNullOrWhiteSpace(NewRecord.VehiclePlate)
            && !string.IsNullOrWhiteSpace(NewRecord.ServiceType)
            && NewRecord.Price > 0m;
    }

    private async Task AddAsync()
    {
        try
        {
            var toAdd = new WashRecord
            {
                CustomerName = NewRecord.CustomerName.Trim(),
                VehiclePlate = NewRecord.VehiclePlate.Trim().ToUpperInvariant(),
                ServiceType = NewRecord.ServiceType.Trim(),
                Price = NewRecord.Price,
                WashedAt = NewRecord.WashedAt
            };

            await _repo.AddAsync(toAdd);
            await _repo.SaveChangesAsync();

            Records.Insert(0, toAdd);

            NewRecord.CustomerName = string.Empty;
            NewRecord.VehiclePlate = string.Empty;
            NewRecord.ServiceType = string.Empty;
            NewRecord.Price = 0m;
            NewRecord.WashedAt = DateTime.Now;
            OnPropertyChanged(nameof(NewRecord));
            AddCommand.RaiseCanExecuteChanged();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to add: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async Task UpdateAsync()
    {
        if (Selected is null) return;
        try
        {
            await _repo.UpdateAsync(Selected);
            await _repo.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to update: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async Task DeleteAsync()
    {
        if (Selected is null) return;

        var confirm = MessageBox.Show($"Delete record #{Selected.Id}?", "Confirm",
            MessageBoxButton.YesNo, MessageBoxImage.Question);
        if (confirm != MessageBoxResult.Yes) return;

        try
        {
            await _repo.DeleteAsync(Selected.Id);
            await _repo.SaveChangesAsync();
            Records.Remove(Selected);
            Selected = null;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to delete: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}