using System;
using System.Collections.Generic;
using System.Text;

namespace EstructuraDeDatos.Domain
{
    internal class Turno<T> where T: class
    {
        private static long LastId { get; set; }
        public long IdTurno { get; set; }
        public T Owner { get; set; }

        public Turno(T owner)
        {
            IdTurno = ++LastId;
            Owner = owner;
        }
    }
}
