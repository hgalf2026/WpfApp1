using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using WpfApp1.Commands;

namespace WpfApp1
{
    public class PersonViewModel : INotifyPropertyChanged
    {
        private string _name = "张三";
        private int _age = 18;
        private bool _isAdult = false;
        public string Name
        {
            get => _name;
            set
            {
                _name = value;
                OnPropertyChanged();
            }
        }
        public int Age
        {
            get => _age;
            set
            {
                _age = value;
                if(_age>18)
                    _isAdult=true;
                else
                    _isAdult=false;
                OnPropertyChanged();
                OnPropertyChanged("IsAdult");
                AddAgeCommand.RaiseCanExecuteChanged();
            }
        }
        public bool IsAdult
        {
            get => _isAdult;
            set
            {
                _isAdult = value;
                OnPropertyChanged() ;
            }
        }

        public RelayCommand AddAgeCommand { get; }

        public PersonViewModel()
        {
            AddAgeCommand = new RelayCommand(
                param =>
                {
                    Age++;
                },
                param =>
                {
                    return Age < 120;
                });
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(
            [System.Runtime.CompilerServices.CallerMemberName] string propertyName="")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
