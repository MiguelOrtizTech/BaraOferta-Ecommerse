using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaraOferta.Shared.Models.DTO.Enums
{
    public enum OrderStatusEnum
    {
        PendienteProceso, //Ordenes que se encontraban en carrito, si el carrito queda vacio, la orden se queda en pendiente hasta que el usuario vuelve a ejecutar agregar a carrito o comprar directamente
        Carrito,       // Aún en carrito, editable por el usuario
        PendientePago, // Orden confirmada, esperando pago
        Pagada,        // Pagada correctamente
        EnPreparacion, // Se está preparando para envío
        Enviada,       // Ya salió a reparto
        Entregada,     // Confirmado por el usuario o sistema
        Cancelada
    }
}
