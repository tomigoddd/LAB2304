using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Forms;

namespace LAB2304
{
    internal class clsArchivoClientes
    {
        public string NombreArchivo = "Clientes.csv";

        public void Grabar(string cod, string nom, string deu, string lin)
        {
            //Abrir
            StreamWriter AD = new StreamWriter(NombreArchivo);
            //Cargar o Leer
            AD.Write(cod);
            AD.Write(",");
            AD.Write(nom);
            AD.Write(",");
            AD.Write(deu);
            AD.Write(",");
            AD.WriteLine(lin);
            //Cerrar
            AD.Close();
            AD.Dispose();


        }

        public void Listar(DataGridView Grilla) 
        {
            string DatosLeidos;
            string[] VecDatos = new string[4];
            //Abir
            StreamReader AD = new StreamReader(NombreArchivo);
            //Leer
            DatosLeidos = AD.ReadLine();
            while (DatosLeidos != null)
            {
                Grilla.Rows.Add(VecDatos[0], VecDatos[1], VecDatos[2], VecDatos[3]);
                DatosLeidos = AD.ReadLine() ;
            
            }
            //Cerrar
            AD.Close();
            AD.Dispose();
        }
    }
}
