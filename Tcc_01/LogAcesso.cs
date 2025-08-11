using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tcc_01
{
    public static class LogAcesso
    {
            public static void RegistrarLog(int idUsuario, string tipoUsuario)
            {
                try
                {
                    using (var conn = ConexaoBD.ObterConexao())
                    {
                        conn.Open();

                        string query = @"INSERT INTO acessos_sistema (id_usuario, tipo_usuario, data_hora) 
                                     VALUES (@idUsuario, @tipoUsuario, NOW())";

                        using (var cmd = new MySqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@idUsuario", idUsuario);
                            cmd.Parameters.AddWithValue("@tipoUsuario", tipoUsuario);

                            cmd.ExecuteNonQuery();
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Aqui você pode tratar o erro como preferir:
                    // Exibir uma mensagem, gravar em arquivo, etc.
                    Console.WriteLine("Erro ao registrar log de acesso: " + ex.Message);
                }
            }
        }
    }
