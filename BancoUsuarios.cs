using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcoQuestLogin
{


    public static class BancoUsuarios
    {
        public static string[] usuarios = new string[100]; // tamanho inicial
        public static string[] senhas = new string[100];
        public static int qtdCadastros = 0;

        public static string nomelogado=""; 
       
        public static string UsuarioLogado { get; set;} 
        public static string UltimoUsuario
        {
            get

            {

                if (qtdCadastros > 0)
                    return usuarios[qtdCadastros - 1];
                return UsuarioLogado; // sempre retorna o que fez login
                

            }

        }
    }
}