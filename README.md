# StudentApi

REST API desarrollada con **.NET 8 / ASP.NET Core** para la gestión académica de estudiantes, materias y profesores. Diseñada para ser consumida por un frontend Angular.

---

## Stack tecnológico

| Tecnología                       | Versión | Uso                                 |
| -------------------------------- | ------- | ----------------------------------- |
| .NET / ASP.NET Core              | 8.0     | Framework base de la Web API        |
| Entity Framework Core            | 9.0     | ORM para acceso a datos             |
| Pomelo.EntityFrameworkCore.MySql | 9.0     | Driver MySQL para EF Core           |
| Swashbuckle (Swagger)            | 6.6.2   | Documentación interactiva de la API |
| MySQL                            | 8.x     | Base de datos relacional            |

---

## Arquitectura

El proyecto sigue una arquitectura en capas con separación clara de responsabilidades:

```
Controller → Service → Repository → EF Core → MySQL
```

```
StudentApi/
├── Configuration/       # Clases de configuración tipada (IOptions)
├── Controllers/         # Reciben peticiones HTTP y devuelven respuestas
├── Data/                # AppDbContext (sesión con la base de datos)
├── DTOs/                # Objetos de entrada/salida de la API
├── Exceptions/          # Excepciones de dominio personalizadas
├── Middlewares/         # Manejo global de excepciones
├── Models/              # Entidades que EF Core mapea a tablas
├── Repositories/        # Queries de EF Core (acceso a datos)
├── Services/            # Lógica de negocio
├── Program.cs           # Punto de entrada y configuración de la app
└── appsettings.json     # Configuración general
```

---

## Modelo de datos

```
Professor (1) ──── (N) Subject (N) ──── (N) Student
                              └── StudentSubject (tabla pivot)
```

| Tabla             | Campos principales                  |
| ----------------- | ----------------------------------- |
| `Students`        | Id, Name, Surname                   |
| `Professors`      | Id, Name                            |
| `Subjects`        | Id, Name, Credits, ProfessorId (FK) |
| `StudentSubjects` | Id, StudentId (FK), SubjectId (FK)  |

---

## Reglas de negocio

1. Un estudiante debe inscribirse en **exactamente 3 materias** al registrarse o actualizarse.
2. No pueden existir **dos estudiantes con el mismo nombre y apellido**.
3. Todas las materias seleccionadas deben **existir en la base de datos**.
4. Las 3 materias seleccionadas deben ser dictadas por **3 profesores distintos** (no puede repetirse el profesor).

---

## Endpoints

### Students — `/api/students`

| Método | Ruta                            | Descripción                          | Códigos HTTP       |
| ------ | ------------------------------- | ------------------------------------ | ------------------ |
| GET    | `/api/students`                 | Lista paginada con búsqueda opcional | 200                |
| GET    | `/api/students/{id}`            | Detalle de un estudiante             | 200, 404           |
| GET    | `/api/students/{id}/classmates` | Compañeros agrupados por materia     | 200, 404           |
| POST   | `/api/students`                 | Crear nuevo estudiante               | 201, 400, 404, 409 |
| PUT    | `/api/students/{id}`            | Actualizar estudiante                | 200, 400, 404, 409 |
| DELETE | `/api/students/{id}`            | Eliminar estudiante                  | 204, 404           |

#### Parámetros de paginación y búsqueda (GET /api/students)

| Parámetro    | Tipo   | Por defecto | Descripción                    |
| ------------ | ------ | ----------- | ------------------------------ |
| `pageNumber` | int    | 1           | Número de página               |
| `pageSize`   | int    | 10          | Resultados por página          |
| `query`      | string | null        | Búsqueda por nombre o apellido |

### Subjects — `/api/subjects`

| Método | Ruta            | Descripción              | Códigos HTTP |
| ------ | --------------- | ------------------------ | ------------ |
| GET    | `/api/subjects` | Lista todas las materias | 200          |

---

## Configuración y ejecución local

### Prerrequisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- MySQL 8.x corriendo localmente

### 1. Clonar el repositorio

```bash
git clone https://github.com/tu-usuario/StudentApi.git
cd StudentApi
```

### 2. Configurar la base de datos

Edita `appsettings.Development.json` con tus credenciales locales de MySQL:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "server=localhost;database=studentsdb;user=TU_USUARIO;password=TU_PASSWORD;"
  }
}
```

> El archivo `appsettings.Development.json` está en `.gitignore` para proteger las credenciales.

### 3. Restaurar dependencias

```bash
dotnet restore
```

### 4. Ejecutar la API

```bash
dotnet run
```

La API estará disponible en:

- HTTP: `http://localhost:5160`
- HTTPS: `https://localhost:7022`

### 5. Swagger UI

Abre en el navegador mientras la app corre en modo Development:

```
https://localhost:7022/swagger
```

---

## Variables de configuración

| Sección             | Clave               | Descripción                                                   |
| ------------------- | ------------------- | ------------------------------------------------------------- |
| `ConnectionStrings` | `DefaultConnection` | Cadena de conexión a MySQL                                    |
| `BusinessRules`     | `RequiredSubjects`  | Número de materias requeridas por estudiante (por defecto: 3) |

---

## Ejemplos de uso

### Crear un estudiante

**POST** `/api/students`

```json
{
  "name": "Juan",
  "surname": "Pérez",
  "subjectIds": [1, 2, 3]
}
```

**Respuesta 201:**

```json
{
  "id": 5,
  "name": "Juan",
  "surname": "Pérez",
  "subjects": [
    { "id": 1, "name": "Matemáticas", "credits": 3 },
    { "id": 2, "name": "Física", "credits": 3 },
    { "id": 3, "name": "Historia", "credits": 3 }
  ]
}
```

### Obtener compañeros de clase

**GET** `/api/students/5/classmates`

```json
[
  {
    "subjectId": 1,
    "subjectName": "Matemáticas",
    "classmateNames": ["Ana García", "Carlos López"]
  },
  {
    "subjectId": 2,
    "subjectName": "Física",
    "classmateNames": ["Ana García"]
  }
]
```

### Respuesta de error

Todos los errores siguen el mismo formato:

```json
{
  "statusCode": 409,
  "message": "El estudiante 'Juan Pérez' ya se encuentra registrado en el sistema."
}
```

---

## Manejo de errores

El `ExceptionMiddleware` intercepta todas las excepciones no controladas y las mapea a códigos HTTP:

| Excepción                       | HTTP | Cuándo ocurre                              |
| ------------------------------- | ---- | ------------------------------------------ |
| `InvalidSubjectCountException`  | 400  | No se seleccionaron exactamente 3 materias |
| `SubjectNotFoundException`      | 404  | Una materia no existe en la BD             |
| `StudentAlreadyExistsException` | 409  | Nombre y apellido ya registrados           |
| `DuplicateProfessorException`   | 409  | Dos materias del mismo profesor            |
| `DbUpdateException`             | 500  | Error al guardar en la base de datos       |
