using System;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using Task_2.Models;
namespace Task_2.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly UserProfile _userProfile = new();
    private string _errorText = "";
    private string _statusText = "";
    
    public ICommand SaveCommand { get; }
    public ICommand CheckCommand { get; }
    public ICommand CancelCommand { get; }

    public MainWindowViewModel()
    {
        SaveCommand = new RelayCommand(Save);
        CheckCommand = new RelayCommand(Check);
        CancelCommand = new RelayCommand(Cancel);
    }

    public string Name
    {
        get => _userProfile.Name;
        set
        {
            if (_userProfile.Name == value)
            {
                return;
            }

            _userProfile.Name = value;
            OnPropertyChanged();
        }
    }
    
    public string Age
    {
        get => _userProfile.Age;
        set
        {
            if (_userProfile.Age == value)
            {
                return;
            }

            _userProfile.Age = value;
            OnPropertyChanged();
        }
    }
    
    public string City
    {
        get => _userProfile.City;
        set
        {
            if (_userProfile.City == value)
            {
                return;
            }

            _userProfile.City = value;
            OnPropertyChanged();
        }
    }

    public string ErrorText
    {
        get => _errorText;
        set => SetProperty(ref _errorText, value);
    }

    public string StatusText
    {
        get => _statusText;
        set => SetProperty(ref _statusText, value);
    }

    public bool Error()
    {
        if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(Age) || string.IsNullOrWhiteSpace(City))
        {
            ErrorText = "Errors:";
            ErrorText += string.IsNullOrWhiteSpace(Name) ? "\nName is null" : "";
            ErrorText += string.IsNullOrWhiteSpace(Age) ? "\nAge is null" : "";
            ErrorText += string.IsNullOrWhiteSpace(City) ? "\nCity is null" : "";
            return true;
        }
        else
        {
            ErrorText = "Errors aren't searched";
            return false;
        }
    }
    
    public void Save()
    {
        if (Error())
        {
            StatusText = "Error!";
        }
        else
        {
            StatusText = "Saved!";
        }
    }
    public void Check()
    {
        if (Error())
        {
            StatusText = "Error!";
        }
        else
        {
            StatusText = $"Your data:\n Name: {Name}\nAge: {Age}\nCity: {City}";
        }
    }

    public void Cancel()
    {
        Name = "";
        Age = "";
        City = "";
        StatusText = "";
        ErrorText = "";
    }
}