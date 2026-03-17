using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace segundo_examen_parcial.clases
{
    /// <summary>
    /// ARD 17032026
    /// Se creó la clase Empleado para almacenar Id, Nombre, Departamento y Sueldo, con un método para mostrar la información del empleado.
    /// </summary>
    internal class Empleado
    {
        public int Id;
        public string Nombre;
        public string Departamento;
        public double Sueldo;

        public Empleado(int id, string nombre, string departamento, double sueldo)
        {
            Id = id;
            Nombre = nombre;
            Departamento = departamento;
            Sueldo = sueldo;
        }

        public void MostrarInfo()
        {
            Console.WriteLine("ID: " + Id + "  Nombre: " + Nombre + "  Departamento: " + Departamento + "  Sueldo: $" + Sueldo);
        }
    }
}
