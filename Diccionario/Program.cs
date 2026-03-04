Dictionary<double, string> producto = new Dictionary<double, string>();
int opcion;
do
{
    Console.WriteLine("--MENÚ DE PRODUCTO--");
    Console.WriteLine("2 Modificar");
    Console.WriteLine("3 Eliminar");
    Console.WriteLine("4 Mostrar");
    Console.WriteLine("0 Salir");
    Console.Write("Opcion: ");
    opcion = int.Parse(Console.ReadLine());
    switch (opcion)
    {
        case 1:
            Console.Write("ID: ");
            int id = int.Parse(Console.ReadLine());
            Console.Write("Nombre: ");
            string nombre = Console.ReadLine();
            Console.Write("Marca: ");
            string marca = Console.ReadLine();
            Console.Write("Precio: ");
            string precio = Console.ReadLine();

            producto.Add(id, nombre);
          
            break;
        case 2:
            Console.Write("ID a modificar: ");
            id = int.Parse(Console.ReadLine());
            Console.Write("Nuevo nombre: ");
            nombre = Console.ReadLine();
            producto[id] = nombre;
            break;
        case 3:
            Console.Write("ID a eliminar: ");
            id = int.Parse(Console.ReadLine());
            producto.Remove(id);
            break;
        case 4:
            foreach (var item in producto)
            {
                Console.WriteLine("ID: " + item.Key + " Nombre: " + item.Value);
            }
            break;
    }
} while (opcion != 0);