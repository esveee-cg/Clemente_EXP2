# Sistema de Gestión de Videojuegos (Juegoteca)

Proyecto desarrollado de forma distribuida en GitHub con C# · .NET 8 · xUnit.

Sistema de consola que permite registrar jugadores, crear colecciones de videojuegos,
buscar videojuegos por título, ordenarlos por horas de juego (de menor a mayor) y exportar
las colecciones a un archivo `.txt`, todo validado con pruebas unitarias.

> Corrección individual del segundo examen parcial. El código es el del proyecto del equipo
> (`galindom1801-gif/Alquicira_Clemente_Galindo_EXP2`); en este repositorio se rehízo el flujo
> de Git: una rama por implementación con varios commits, merges reales a `main` y etiqueta
> `v1.0`, repartido en varios días.

## Integrantes

| Nombre completo | Usuario de GitHub |
|---|---|
| Osvaldo Alquicira Olalde | @Alquicira |
| Esveidy Clemente Gonzales | @esveee-cg |
| Elias Galindo Vanegas | @galindom1801-gif |

## Estructura

```
Juegoteca.sln
├── Juegoteca.Consola/        Program.cs (inicialización y menú de 8 opciones)
├── Juegoteca.Biblioteca/     Código del sistema
│   ├── Modelos/              Videojuego, Usuario
│   ├── Interfaces/           IVideojuego, IGestorVideojuegos, IExportador
│   ├── Gestores/             GestorVideojuegos (catálogo, QuickSort, MergeSort, búsqueda binaria)
│   └── Servicios/            ServicioVideojuegos, ExportadorTxt
├── Juegoteca.Tests/          Pruebas xUnit y carpeta Datos (DatosPrueba, ExportadorPrueba)
├── README.md
└── .gitignore
```

## Requisitos

- .NET 8 SDK
- Visual Studio 2022 (opcional)

## Cómo usarlo

```
dotnet build
dotnet test
dotnet run --project Juegoteca.Consola
```

## Ramas

Una rama por implementación, cada una con sus pruebas, integrada a `main` con un commit de merge:

| Rama | Contenido |
|---|---|
| `feature/solucion` | Solución `.sln`, 3 proyectos y referencias |
| `feature/interfaces` | `IVideojuego`, `IGestorVideojuegos`, `IExportador` |
| `feature/videojuego` | Clase `Videojuego` |
| `feature/usuario` | Clase `Usuario` y sus colecciones |
| `feature/gestor` | `GestorVideojuegos`: catálogo y búsqueda |
| `feature/datos-prueba` | `DatosPrueba`, `ExportadorPrueba` y pruebas de `Usuario` y `GestorVideojuegos` |
| `feature/algoritmos` | QuickSort, MergeSort y búsqueda binaria |
| `feature/exportador` | `ExportadorTxt` |
| `feature/servicio` | `ServicioVideojuegos` |
| `feature/menu` | `Program.cs`: inicialización y menú |
| `docs/readme` | README completo |

La versión final está etiquetada como `v1.0` en `main`.
