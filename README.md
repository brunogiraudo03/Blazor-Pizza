# Blazor Pizza 🍕

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![Blazor](https://img.shields.io/badge/Blazor-WebAssembly-512BD4?style=for-the-badge&logo=blazor&logoColor=white)
![Bootstrap](https://img.shields.io/badge/Bootstrap-5-7952B3?style=for-the-badge&logo=bootstrap&logoColor=white)

**Blazor Pizza** es una aplicación moderna de pedido de pizzas construida con **Blazor WebAssembly** y **.NET 8**. Este proyecto demuestra cómo crear una experiencia de usuario interactiva y fluida utilizando el poder de C# en el navegador.

## 🚀 Características Principales

*   **Menú Interactivo**: Visualiza nuestra deliciosa selección de pizzas con imágenes y descripciones detalladas.
*   **Carrito de Compras en Tiempo Real**: Agrega pizzas a tu pedido y ve cómo se actualiza el total instantáneamente.
*   **Gestión de Estado**: Utiliza un servicio `OrderState` para mantener el estado del carrito a través de la aplicación.
*   **Checkout Completo**: Formulario de finalización de pedido con validación de datos (Data Annotations) para asegurar que la información del cliente sea correcta.
*   **Diseño Responsivo**: Interfaz bonita y adaptable construida con **Bootstrap 5**, perfecta para móviles y escritorio.

## 🛠️ Tecnologías

*   **[Blazor WebAssembly](https://dotnet.microsoft.com/apps/aspnet/web-apps/blazor)**: Framework para construir interfaces web interactivas con C#.
*   **[.NET 8](https://dotnet.microsoft.com/download/dotnet/8.0)**: La última versión de la plataforma de desarrollo de Microsoft.
*   **Bootstrap 5**: Framework CSS para el diseño y componentes de la UI.

## 📋 Pre-requisitos

Para ejecutar este proyecto localmente, necesitas tener instalado:

*   [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

## 🏃‍♂️ Cómo Ejecutar

1.  **Clonar el repositorio**:
    ```bash
    git clone https://github.com/tu-usuario/blazor-pizza.git
    cd BlazorPizza
    ```

2.  **Ejecutar la aplicación**:
    Puedes iniciar la aplicación usando el comando `dotnet watch` para habilitar la recarga en caliente durante el desarrollo:
    ```bash
    dotnet watch
    ```
    O simplemente ejecutarla:
    ```bash
    dotnet run
    ```

3.  **Abrir en el navegador**:
    La aplicación generalmente se iniciará en `http://localhost:5000` o `https://localhost:5001`. Revisa la salida de tu consola para ver la URL exacta.

## 📂 Estructura del Proyecto

*   **`Pages/`**: Contiene los componentes de página Razor (`Home.razor`, `Checkout.razor`, etc.).
*   **`Models/`**: Definiciones de clases de datos como `Pizza`.
*   **`Services/`**: Lógica de negocio y gestión de estado (`OrderState`).
*   **`wwwroot/`**: Archivos estáticos (imágenes, CSS, `index.html`).

## 🤝 Contribución

¡Las contribuciones son bienvenidas! Si tienes ideas para mejorar la tienda de pizzas, siéntete libre de abrir un issue o enviar un pull request.

## 📄 Licencia

Este proyecto está bajo la Licencia [MIT](LICENSE).
