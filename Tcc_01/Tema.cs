using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tcc_01
{
    public static class Tema
    {
   
            public static bool ModoEscuro = false;

            public static void Aplicar(Control controle)
            {
                if (ModoEscuro)
                {
                    controle.BackColor = Color.FromArgb(30, 30, 30);
                    controle.ForeColor = Color.White;
                }
                else
                {
                    controle.BackColor = SystemColors.Control;
                    controle.ForeColor = SystemColors.ControlText;
                }

                foreach (Control c in controle.Controls)
                {
                    Aplicar(c); // recursivo para aplicar em todos os elementos
                }

            }
        }

    }
