using System;

namespace sacracaps.Models;

public class Carrito
{
    public Gorra Producto {get; set;} = new Gorra();
    public int Cantidad {get; set;}
}
