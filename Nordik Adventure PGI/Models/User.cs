using System;
using System.ComponentModel;

namespace Nordik_Adventure_PGI.Models
{
    public class User : INotifyPropertyChanged
    {
        private string _userId = string.Empty;
        private string _username = string.Empty;
        private string _email = string.Empty;
        private string _passwordHash = string.Empty;
        private string _firstName = string.Empty;
        private string _lastName = string.Empty;
        private string _role = "Employé";
        private string _department = string.Empty;
        private string _phone = string.Empty;
        private bool _isActive = true;
        private DateTime _createdDate = DateTime.Now;
        private DateTime? _lastLoginDate;

        public string UserId
        {
            get => _userId;
            set { _userId = value; OnPropertyChanged(nameof(UserId)); }
        }

        public string Username
        {
            get => _username;
            set { _username = value; OnPropertyChanged(nameof(Username)); }
        }

        public string Email
        {
            get => _email;
            set { _email = value; OnPropertyChanged(nameof(Email)); }
        }

        public string PasswordHash
        {
            get => _passwordHash;
            set { _passwordHash = value; OnPropertyChanged(nameof(PasswordHash)); }
        }

        public string FirstName
        {
            get => _firstName;
            set { _firstName = value; OnPropertyChanged(nameof(FirstName)); }
        }

        public string LastName
        {
            get => _lastName;
            set { _lastName = value; OnPropertyChanged(nameof(LastName)); }
        }

        public string FullName => $"{FirstName} {LastName}".Trim();

        public string Role
        {
            get => _role;
            set { _role = value; OnPropertyChanged(nameof(Role)); }
        }

        public string Department
        {
            get => _department;
            set { _department = value; OnPropertyChanged(nameof(Department)); }
        }

        public string Phone
        {
            get => _phone;
            set { _phone = value; OnPropertyChanged(nameof(Phone)); }
        }

        public bool IsActive
        {
            get => _isActive;
            set { _isActive = value; OnPropertyChanged(nameof(IsActive)); }
        }

        public DateTime CreatedDate
        {
            get => _createdDate;
            set { _createdDate = value; OnPropertyChanged(nameof(CreatedDate)); }
        }

        public DateTime? LastLoginDate
        {
            get => _lastLoginDate;
            set { _lastLoginDate = value; OnPropertyChanged(nameof(LastLoginDate)); }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
