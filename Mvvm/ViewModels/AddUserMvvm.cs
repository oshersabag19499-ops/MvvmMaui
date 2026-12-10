using Firebase.Database;
using Mvvm.Models;
using Mvvm.Services;
using System;
using System.Collections.Generic;
using System.Runtime.Intrinsics.Arm;
using System.Text;
using System.Windows.Input;
using Mvvm.Helpers;

namespace Mvvm.ViewModels
{
    public class AddUserMvvm : VMbase
    { 
            FireBaseServices data;
            // DBdemo db;
            private string name;
            private string password;
            private string imageS;

            public string ImageS
            {
                get { return imageS; }
                set
                {
                    if (imageS != value)
                    {
                        imageS = value;
                        OnPropertyChanged();
                    }
                }
            }

            public string Name
            {
                get { return name; }
                set
                {
                    if (name != value)
                    {
                        name = value;
                        OnPropertyChanged();
                    }
                }
            }

            public string Password
            {
                get { return password; }
                set
                {
                    if (password != value)
                    {
                        password = value;
                        OnPropertyChanged();
                    }
                }
            }

            private bool messageVisible;

            public bool MessageVisible
            {
                get { return messageVisible; }
                set
                {
                    if (messageVisible != value)
                    {
                        messageVisible = value;
                        OnPropertyChanged();
                    }
                }
            }

            private string messageError;
            public string MessageError
            {
                get { return messageError; }
                set
                {
                    if (messageError != value)
                    {
                        messageError = value;
                        OnPropertyChanged();
                    }
                }
            }
            private Color messageColor;

            public Color MessageColor
            {
                get { return messageColor; }
                set
                {
                    if (messageColor != value)
                    {
                        messageColor = value;
                        OnPropertyChanged();
                    }
                }
            }
            public ICommand AddUserCommand
            {
                get;
            }
            //public ICommand ShowListCommand
            //{
            //    get;
            //}
            public ICommand SaveImageCommand
            {
                get;
            }
            public AddUserMvvm(FireBaseServices db)
            {
                data = db;
                AddUserCommand = new Command(AddUser);
                //  Users = new ObservableCollection<User>(userslist);
                SaveImageCommand = new Command(async => ChangePhoto());

            }
            private async void ChangePhoto()
            {
                string action = await Shell.Current.DisplayActionSheet("Choose Action", "Cancel", null, "Take photo", "Choose photo");

                switch (action)
                {
                    case "Take photo":
                        await TakePhotoAsync();
                        break;
                    case "choose photo":
                        await PickPhotoAsync();
                        break;
                }
            }
            private async Task TakePhotoAsync()
            {
                if (!MediaPicker.Default.IsCaptureSupported) return;

                FileResult photo = await MediaPicker.Default.CapturePhotoAsync();

                if (photo != null)
                {
                    // שמירת הקובץ
                    string localFilePath = Path.Combine(FileSystem.CacheDirectory, photo.FileName);

                    using Stream sourceStream = await photo.OpenReadAsync();
                    using FileStream localFileStream = File.OpenWrite(localFilePath);

                    await sourceStream.CopyToAsync(localFileStream);

                    // עדכון התצוגה

                    ImageS = localFilePath;
                }
            }
            private async Task PickPhotoAsync()
            {

                FileResult photo = await MediaPicker.Default.PickPhotoAsync();
                if (photo != null)
                {

                    ImageS = photo.FullPath;
                }
            }

            private async void AddUser()
            {
                MessageVisible = true;
                User user = new User
                {
                    Name = Name,
                    Password = Password,
                    ImageS = ImageS
                };
                await data.SaveAsync(General.Collections, user);
                MessageError = "you are in";
                MessageColor = Colors.Green;

            }
        }


    }

