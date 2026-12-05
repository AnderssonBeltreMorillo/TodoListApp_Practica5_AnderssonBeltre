using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Microsoft.Maui.Controls;
using Practica5_TodoList_AnderssonBeltre.Models;

namespace Practica5_TodoList_AnderssonBeltre.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        // Colección observable de tareas
        public ObservableCollection<TareaItem> Tareas { get; set; }

        // Propiedad para nueva tarea (TwoWay binding)
        private string nuevaTarea;
        public string NuevaTarea
        {
            get => nuevaTarea;
            set
            {
                nuevaTarea = value;
                OnPropertyChanged();
                ((Command)AgregarTareaCommand).ChangeCanExecute();
            }
        }

        // Comandos
        public ICommand AgregarTareaCommand { get; set; }
        public ICommand EliminarTareaCommand { get; set; }

        public MainViewModel()
        {
            Tareas = new ObservableCollection<TareaItem>();

            AgregarTareaCommand = new Command(
                execute: () =>
                {
                    if (!string.IsNullOrWhiteSpace(NuevaTarea))
                    {
                        Tareas.Add(new TareaItem
                        {
                            Titulo = NuevaTarea,
                            Completada = false
                        });
                        NuevaTarea = string.Empty;
                    }
                },
                canExecute: () => !string.IsNullOrWhiteSpace(NuevaTarea)
            );

            // BONUS: Comando para eliminar tarea
            EliminarTareaCommand = new Command<TareaItem>((tarea) =>
            {
                if (tarea != null)
                {
                    Tareas.Remove(tarea);
                }
            });
        }

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}