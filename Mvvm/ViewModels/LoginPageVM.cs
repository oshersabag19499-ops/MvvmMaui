using Firebase.Database;
using Mvvm.Models;
using Mvvm.Services;
using System;
using System.Collections.Generic;
using System.Runtime.Intrinsics.Arm;
using System.Text;
using System.Windows.Input;

namespace Mvvm.ViewModels
{
    public class LoginPageVM: VMbase
    {

            FireBaseServices data;
            private Task loadUserName;

            private bool isInternet;
            private User userFound;

            private string name;
            private string password;
            public User UserFound
            {
                get { return userFound; }
                set
                {
                    if (userFound != value)
                    {
                        userFound = value;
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

            private bool messangevisible;

            public bool MessagesVisible
            {
                get { return messangevisible; }
                set
                {
                    if (messangevisible != value)
                    {
                        messangevisible = value;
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

            private Color messagesColor;

            public Color MessagesColor
            {
                get { return messagesColor; }
                set
                {
                    if (messagesColor != value)
                    {
                        messagesColor = value;
                        OnPropertyChanged();
                    }
                }
            }
            public ICommand LoginCommand
            {
                get;
            }
            public LoginPageVM(FireBaseServices db)
            {
                data = db;
                LoginCommand = new Command(async () => await Login());
                loadUserName = LoadUserasync();

            }
            private async Task? LoadUserasync()
            {
                Name = await SecureStorage.Default.GetAsync("userName");
                Password = await SecureStorage.Default.GetAsync("password");
            }


            private async Task Login()
            {
                MessagesVisible = true;
                await Task.Delay(1000);
                isInternet = false;
                if (Connectivity.Current.NetworkAccess == NetworkAccess.Internet)
                {
                    isInternet = true;
                    if (UserFound != null)
                    {

                        await SecureStorage.Default.SetAsync("userName", Name);
                        await SecureStorage.Default.SetAsync("password", Password);
                        MessageError = "you are in";
                        MessagesColor = Colors.Green;
                        bool supportsUri = await Launcher.Default.CanOpenAsync("google.navigation:");

                        if (supportsUri)
                        {

                            string destination = Uri.EscapeDataString("דרך מנחם בגין 132, תל אביב");
                            await Launcher.Default.OpenAsync($"google.navigation:q={destination}");
                        }


                    }
                    else
                    {
                        MessageError = "login fail";
                        MessagesColor = Colors.Red;
                    }

                }
                else
                {
                    isInternet = false;
                    MessageError = "No Internet";
                    MessagesColor = Colors.Red;
                }


            }
        }
    }