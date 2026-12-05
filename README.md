<div align="center">

# ✅ Práctica 5 — TodoList con MVVM y Data Binding (.NET MAUI)

**Gestor de tareas multiplataforma con arquitectura MVVM, `ObservableCollection<TareaItem>`, comandos para agregar/eliminar y code-behind limpio**

[![.NET](https://img.shields.io/badge/.NET-9.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![.NET MAUI](https://img.shields.io/badge/.NET%20MAUI-Multiplatform-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://learn.microsoft.com/dotnet/maui/)
[![C#](https://img.shields.io/badge/C%23-13-239120?style=for-the-badge&logo=csharp&logoColor=white)](https://learn.microsoft.com/dotnet/csharp/)
[![Android](https://img.shields.io/badge/Android-API%2033-3DDC84?style=for-the-badge&logo=android&logoColor=black)](https://developer.android.com/)
[![ITLA](https://img.shields.io/badge/ITLA-Desarrollo%20de%20Software-0A2E6E?style=for-the-badge)](https://itla.edu.do/)

[Arquitectura](#-arquitectura-mvvm) • [Flujo de Tareas](#-flujo-de-gestión-de-tareas) • [Componentes](#-componentes-implementados) • [Estructura](#-estructura-del-proyecto) • [Ejecución](#-instalación-y-ejecución)

</div>

---

## 📋 Descripción

Aplicación móvil desarrollada en **.NET MAUI (.NET 9.0)** para la asignatura **Introducción al Desarrollo de Aplicaciones Móviles (ITLA)**.

Implementa una **Lista de Tareas (TodoList)** bajo el patrón **MVVM** y **Data Binding**, permitiendo agregar nuevas tareas, marcarlas como completadas y eliminarlas de forma reactiva manteniendo `MainPage.xaml.cs` limpio (solo `InitializeComponent()`).

---

## 🧭 Arquitectura MVVM

```mermaid
flowchart TD
    UI[MainPage.xaml<br/>Entry + Botón Agregar + CollectionView] -->|DataBinding & ICommand| VM[ViewModels/MainViewModel.cs<br/>INotifyPropertyChanged]
    UI -.->|Solo InitializeComponent| CB[MainPage.xaml.cs<br/>Code-Behind limpio]
    VM -->|Agrega / Elimina| OC[ObservableCollection&lt;TareaItem&gt;<br/>Lista Reactiva]
    OC -->|Renderiza ítems| M[Models/TareaItem.cs<br/>Titulo, Completada]
```

---

## ⚡ Flujo de Gestión de Tareas

Ciclo de eventos al agregar o eliminar una tarea:

```mermaid
sequenceDiagram
    actor Usuario
    participant UI as MainPage (XAML)
    participant VM as MainViewModel
    participant OC as ObservableCollection&lt;TareaItem&gt;

    Usuario->>UI: Escribe tarea y presiona Agregar
    UI->>VM: Ejecuta Command de agregar
    VM->>OC: Agrega nuevo TareaItem y limpia el campo de texto
    OC-->>UI: Notifica cambio y renderiza ítem en la lista

    Usuario->>UI: Presiona botón Eliminar en una tarea
    UI->>VM: Ejecuta Command de eliminar (TareaItem)
    VM->>OC: Remueve la tarea de la colección
    OC-->>UI: Actualiza la lista (o muestra estado vacío)
```

---

## 🧩 Componentes Implementados

| Capa | Archivo | Responsabilidad |
| :--- | :--- | :--- |
| **Modelo** | `Models/TareaItem.cs` | Define la entidad de tarea con las propiedades `Titulo` (`string`) y `Completada` (`bool`). |
| **ViewModel** | `ViewModels/MainViewModel.cs` | Implementa `INotifyPropertyChanged`, gestiona `ObservableCollection<TareaItem>` y expone los comandos para agregar y eliminar tareas. |
| **Vista** | `MainPage.xaml` | Interfaz con campo de entrada (`Entry`), botón para agregar, `CollectionView` con `DataTemplate`, botón de eliminación por elemento y estado vacío. |
| **Code-Behind** | `MainPage.xaml.cs` | Limpio, contiene únicamente `InitializeComponent()`. |

---

## 📁 Estructura del Proyecto

```text
TodoListApp_Practica5_AnderssonBeltre/
├── Models/
│   └── TareaItem.cs            # Modelo de tarea (Titulo, Completada)
├── ViewModels/
│   └── MainViewModel.cs        # Lógica MVVM, ObservableCollection y comandos
├── Views/                      # Carpeta de vistas
├── Platforms/                  # Configuración nativa (Android, iOS, MacCatalyst, Windows)
├── Properties/
│   └── launchSettings.json     # Configuración de perfiles de ejecución
├── Resources/                  # Estilos, fuentes, colores e íconos
├── App.xaml                    # Recursos globales
├── AppShell.xaml(.cs)          # Estructura de navegación
├── GlobalXmlns.cs              # Espacios de nombres XAML globales
├── MainPage.xaml(.cs)          # Vista TodoList + Code-Behind limpio
└── MauiProgram.cs              # Configuración de la aplicación MAUI
```

---

## 🚀 Instalación y Ejecución

### Requisitos
* **Visual Studio 2022** con la carga de trabajo **.NET Multi-platform App UI (.NET MAUI)**.
* **.NET 9.0 SDK**.
* Emulador Android (probado en **Pixel 5 — Android 13.0 / API 33**) o dispositivo físico.

### Pasos
1. Clonar el repositorio:
   ```bash
   git clone (https://github.com/AnderssonBeltreMorillo/TodoListApp_Practica5_AnderssonBeltre.git)
   cd TodoListApp_Practica5_AnderssonBeltre
   ```
2. Abrir `Practica5_TodoList_AnderssonBeltre.sln` en **Visual Studio 2022**.
3. Limpiar y recompilar la solución (`Ctrl + Shift + B`).
4. Seleccionar el emulador **Pixel 5 - API 33** y ejecutar con **`F5`**.

---

## 👨‍💻 Autor

**Andersson Hipólito Beltre Morillo** — Matrícula `2021-0853`  
*Instituto Tecnológico de Las Américas (ITLA) • Profesor: Michael Grullon*

[![GitHub](https://img.shields.io/badge/GitHub-AnderssonBeltreMorillo-181717?style=flat-square&logo=github)](https://github.com/AnderssonBeltreMorillo)
[![LinkedIn](https://img.shields.io/badge/LinkedIn-Andersson%20Beltre-0A66C2?style=flat-square&logo=linkedin)](https://www.linkedin.com/in/andersson-hipolito-beltre-morillo-b55212285)
````[cite: 27]