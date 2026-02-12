using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BesibolistaCLases
{
    internal class Beisbolistas
    {
        //Atributos - caracteristas del objeto
        public string nombreBeisbolista;
        public string posicion;
        public int numeroJersey;
        public int vecesBat;
        public int numeroHits;
       
        //Metodos o Funciones - Comportamientos del objeto

        public double PorcentajeBateo()
        {
            return (numeroHits / vecesBat) * 100;
        }




    }
}
