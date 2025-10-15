# Prueba técnica desarrollador Full Stack Middle

 

## Objetivo: implementar un mini CRUD en .NET y React

 

#### Tareas iniciales:

1. Cree un proyecto en blanco en .NET Core y cárguelo a GitHub

2. Cree un proyecto en blanco con React y cárguelo a GitHub

3. Sincronice ambos proyectos en su máquina local para realizar las diferentes acciones de GIT (commit, pull, push, etc.)

 

#### Notas importantes

- No sé permite el uso de chats con IA (Copilot, Chat GPT, Claude, Gemini, etc).

- No sé permite el uso de autocompletar en editores de código (Github Copilot)

- Tenga libertad de consultar en Internet a través del buscador de su preferencia (preferiblemente documentación oficial)

- El tiempo total de la prueba es de dos (2) horas, faltando diez minutos se le recordará para que recopile y envíe lo que tenga realizado.

 

#### 1. Backend:

##### Crear una entidad llamada "Product"

    - Id (UUID)

    - Name (String)

    - Price (Decimal > 0)

    - Stock (Int >= 0)

 

##### Endpoints requeridos

    - GET /api/products -> Lista todos los productos

    - GET /api/products/{id} -> Devuelve un producto por ID

    - POST /api/products -> Crea un nuevo producto

    - PUT /api/products/{id} -> Actualiza un producto (Opcional)

    - DELETE /api/products/{id} -> Elimina un producto (Opcional)

 

##### Docker y SQL Server

Diríjase al repositorio oficial de Docker para descargar la imagen de SQL Server y ejecútela en un contenedor local  [Docker Hub](https://hub.docker.com/r/microsoft/mssql-server "Ver Docker SQL Server Image"), posterior use la herramienta visual de su preferencia o una de estas (DBeaver Community, SQL Server Management Studio, Azure Data Studio) para visualizar la base de datos.

 

##### Base de datos

    - Diseñe la base de datos con las llaves primarias e indices que considere necesarios

    - Use Entity Framework Core para consultas

    - Use Migrations (Opcional)

 

##### Validaciones (Opcional)

Implemente validaciones en los controladores que le permitan controlar los errores y devolver mensajes acordes a cada situación (duplicidad de datos, datos nulos, desbordamiento, etc.)

 

#### 2. FrontEnd:

 

##### Interfaz gráfica que consuma la API

    - Cree una pantalla principal con una tabla de productos (listado desde el backend)

    - Formulario de crear producto

    - Opción para editar o eliminar producto existente (Opcional)

    - Puede apoyarse en herramientas como Bootstrap, Material UI o usar simple HTML

 

#### 3. Pasos finales

    - Cree las ramas que considere necesarias en cada proyecto

    - Realice los commits correspondientes a cada proyecto

    - Sincronice los cambios con GitHub

 

#### 4. Entrega [GitHub](https://github.com/JersonJr "JersonJr")

    - Agregue un Readme que indique como ejecutar cada proyecto (Opcional)

    - Comparta ambos repositorios con la cuenta de GitHub JersonJr (jerson_316_@hotmail.com)