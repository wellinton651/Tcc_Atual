using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tcc_01
{
    public abstract class UsuarioBase
    {
        public int Id { get; set; }
        public string Nome { get; set; }

        protected UsuarioBase(int id, string nome)
        {
            Id = id;
            Nome = nome;
        }
    }
}
