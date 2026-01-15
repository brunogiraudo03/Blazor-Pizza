using BlazorPizza.Models;

namespace BlazorPizza.Services
{
    public class OrderState
    {
        public List<Pizza> Menu { get; private set; } = new List<Pizza>();
        public List<Pizza> Carrito { get; private set; } = new List<Pizza>();
        public decimal Total => Carrito.Sum(p => p.Precio);

        public event Action? OnChange;

        public OrderState()
        {
            // Cargar menú inicial
            Menu = new List<Pizza>
            {
                new Pizza { Id = 1, Nombre = "Pepperoni", Descripcion = "La clásica y favorita de todos. Mucho pepperoni.", Precio = 1200, ImagenUrl = "https://placehold.co/300x200?text=Pepperoni" },
                new Pizza { Id = 2, Nombre = "Margarita", Descripcion = "Tomate, mozzarella fresca y albahaca.", Precio = 1000, ImagenUrl = "https://placehold.co/300x200?text=Margarita" },
                new Pizza { Id = 3, Nombre = "Hawaiana", Descripcion = "Jamón, queso y piña. Odiada por unos, amada por otros.", Precio = 1150, ImagenUrl = "https://placehold.co/300x200?text=Hawaiana" },
                new Pizza { Id = 4, Nombre = "Cuatro Quesos", Descripcion = "Mozzarella, gorgonzola, parmesano y provolone.", Precio = 1300, ImagenUrl = "https://placehold.co/300x200?text=4+Quesos" },
                new Pizza { Id = 5, Nombre = "Vegetariana", Descripcion = "Pimientos, champiñones, cebolla y aceitunas.", Precio = 1100, ImagenUrl = "https://placehold.co/300x200?text=Vegetariana" },
                new Pizza { Id = 6, Nombre = "BBQ Pollo", Descripcion = "Pollo a la parrilla, salsa BBQ y cebolla morada.", Precio = 1350, ImagenUrl = "https://placehold.co/300x200?text=BBQ+Pollo" }
            };
        }

        public void Agregar(Pizza pizza)
        {
            Carrito.Add(pizza);
            NotifyStateChanged();
        }

        public void Eliminar(Pizza pizza)
        {
            Carrito.Remove(pizza);
            NotifyStateChanged();
        }

        public void LimpiarCarrito()
        {
            Carrito.Clear();
            NotifyStateChanged();
        }

        private void NotifyStateChanged() => OnChange?.Invoke();
    }
}
