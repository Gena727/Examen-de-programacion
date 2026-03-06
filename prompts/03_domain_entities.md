Actúa como arquitecto de software experto en Clean Architecture y C# 14.

Necesito crear las entidades de dominio para el sistema FoodCampus.

Reglas obligatorias:

1. Proyecto Domain sin dependencias externas
2. Usar la nueva palabra clave "field" de C# 14 en setters
3. Aplicar reglas de negocio dentro de las entidades
4. No usar frameworks
5. No usar Entity Framework
6. Propiedades con validaciones

Entidades:

Restaurante
- Id
- Nombre
- Especialidad
- HorarioApertura
- HorarioCierre

Platillo
- Id
- RestauranteId
- Nombre
- Precio
- Disponible

Pedido
- IdPedido
- IdUsuario
- FechaHora
- CostoEnvio

DetallePedido
- IdDetalle
- IdPedido
- IdPlatillo
- Cantidad
- Subtotal

Reglas:

Cantidad > 0
Precio > 0
CostoEnvio >= 0

Además crear un Extension Method:

RestauranteExtensions
Método:
EstaAbierto(Restaurante restaurante)

Debe verificar si el restaurante está abierto según su horario.

Devuelve código C# completo.