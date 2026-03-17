using segundo_examen_parcial.clases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace segundo_examen_parcial
{
    internal class Program
    {
        /// <summary>
        /// ARD 17062026
        /// Se creó la clase principal para manejar el arreglo de empleados predefinidos, una lista dinámica y un menú para agregar, buscar y mostrar empleados.
        /// </summary>
        static void Main(string[] args)
        {
            Empleado[] empleadospredef = new Empleado[3];

            empleadospredef[0] = new Empleado(1, "Josua Garcia", "Ventas", 12000);
            empleadospredef[1] = new Empleado(2, "Luis Ramirez", "Sistemas", 15000);
            empleadospredef[2] = new Empleado(3, "Karla Suarez", "Recursos Humanos", 11000);

            List<Empleado> empleados = new List<Empleado>();

            int opcion;

            do
            {
                Console.WriteLine("=== SISTEMA DE EMPLEADOS ===");
                Console.WriteLine("1. Mostrar empleados predefinidos");
                Console.WriteLine("2. Agregar nuevo empleado");
                Console.WriteLine("3. Buscar empleado por ID");
                Console.WriteLine("4. Buscar empleados por departamento");
                Console.WriteLine("5. Mostrar todos los empleados de la lista");
                Console.WriteLine("6. Salir");

                try
                {
                    opcion = int.Parse(Console.ReadLine());
                }
                catch
                {
                    Console.WriteLine("Ingrese un numero valido.");
                    opcion = 0;
                }

                switch (opcion)
                {
                    case 1:
                        MostrarPredefinidos(empleadospredef);
                        break;

                    case 2:
                        AgregarEmpleado(empleados);
                        break;

                    case 3:
                        BuscarPorId(empleados);
                        break;

                    case 4:
                        BuscarPorDepartamento(empleados);
                        break;

                    case 5:
                        MostrarLista(empleados);
                        break;
                }

            } while (opcion != 6);
        }

        static void MostrarPredefinidos(Empleado[] arreglo)
        {
            Console.WriteLine("=== EMPLEADOS PREDEFINIDOS ===");

            foreach (Empleado e in arreglo)
            {
                e.MostrarInfo();
            }
        }

        static void AgregarEmpleado(List<Empleado> lista)
        {
            try
            {
                int id = lista.Count + 1;

                Console.Write("Nombre: ");
                string nombre = Console.ReadLine();

                Console.Write("Departamento: ");
                string depto = Console.ReadLine();

                Console.Write("Sueldo: ");
                double sueldo = double.Parse(Console.ReadLine());

                Empleado nuevo = new Empleado(id, nombre, depto, sueldo);

                lista.Add(nuevo);

                Console.WriteLine("Empleado agregado correctamente.");
            }
            catch
            {
                Console.WriteLine("Error al agregar empleado.");
            }
        }

        static void BuscarPorId(List<Empleado> lista)
        {
            try
            {
                Console.Write("Ingrese ID: ");
                int id = int.Parse(Console.ReadLine());

                bool encontrado = false;

                foreach (Empleado e in lista)
                {
                    if (e.Id == id)
                    {
                        e.MostrarInfo();
                        encontrado = true;
                    }
                }

                if (!encontrado)
                {
                    Console.WriteLine("Empleado no encontrado.");
                }
            }
            catch
            {
                Console.WriteLine("Dato invalido.");
            }
        }

        static void BuscarPorDepartamento(List<Empleado> lista)
        {
            Console.Write("Departamento: ");
            string depto = Console.ReadLine();

            bool encontrado = false;

            foreach (Empleado e in lista)
            {
                if (e.Departamento == depto)
                {
                    e.MostrarInfo();
                    encontrado = true;
                }
            }

            if (!encontrado)
            {
                Console.WriteLine("No hay empleados en ese departamento.");
            }
        }

        static void MostrarLista(List<Empleado> lista)
        {
            Console.WriteLine("=== EMPLEADOS REGISTRADOS ===");

            if (lista.Count == 0)
            {
                Console.WriteLine("No hay empleados registrados.");
            }

            foreach (Empleado e in lista)
            {
                e.MostrarInfo();
            }
        }
    }
}

