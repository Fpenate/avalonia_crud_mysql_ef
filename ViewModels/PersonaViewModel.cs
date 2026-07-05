using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using crud_persona.Helpers;
using crud_persona.Models;
using crud_persona.Service;

namespace crud_persona.ViewModels;

public class PersonaViewModel:INotifyPropertyChanged
{
    private readonly PersonaService _service = new PersonaService();

    public ObservableCollection<Persona> Personas { get; } = new();
    
    public ICommand AgregarCommand {get;}
    public ICommand ActualizarCommand {get;}
    public ICommand EliminarCommand {get;}
    public ICommand LimpiarCommand {get;}

    public PersonaViewModel()
    {
        AgregarCommand = new RelayCommand(Agregar);
        ActualizarCommand = new RelayCommand(Actualizar);
        EliminarCommand = new RelayCommand(Eliminar);
        LimpiarCommand = new RelayCommand(LimpiarCampos);

        CargarPersonas();
        LimpiarCampos();

    }

    private Persona _personaSeleccionada;

    public Persona PersonaSeleccionada
    {
        get => _personaSeleccionada;
        set{
            if (_personaSeleccionada != value)
            {
                _personaSeleccionada = value;
                OnPropertyChange();
                if(value != null)
                {
                    Nombre = value.Nombre;
                    FechaNacimiento = value.FechaNacimiento;
                    Genero = value.Genero;
                    AceptaTerminos = value.AceptaTerminos;
                }
                else
                {
                    LimpiarCampos();
                }
            }
        }
    }
    private string _nombre;
    public string Nombre {get => _nombre; set {_nombre=value; OnPropertyChanged();}}
    
    private DateTimeOffset? _fechaNacimiento;

    public DateTimeOffset? FechaNacimiento
    {
        get => _fechaNacimiento;
        set
        {
            _fechaNacimiento = value;
            OnPropertyChanged();
        }
    }
    
    private string _genero;

    public string Genero
    {
        get => _genero;
        set
        {
            _genero = value;
            OnPropertyChanged();
        }
    }
    
    private bool _aceptaTerminos;

    private bool AceptaTerminos
    {
        get => _aceptaTerminos;
        set
        {
            _aceptaTerminos = value;
            OnPropertyChanged();
        }
       
    }

// minuto 43
}