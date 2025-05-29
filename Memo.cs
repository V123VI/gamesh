using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;


namespace games
{
    public class Memo
    {


        //HANDLE DO PROCESSO
        public static IntPtr handle_process;

        [DllImport("kernel32.dll")]
        public static extern bool WriteProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, byte[] lpBuffer, uint nSize, out int lpNumberOfBytesWritten);
        //intpr hprocess (handle do processo), intptr lpbaseaddress (endereço base(que eu quero editar)), byte[] lpbuffer (buffer de bytes)valor que vai ser escrito, uint nsize (tamanho do buffer que vai ser escrito transfomado em bits ex: BitConverter.GetBytes(1000), transformar em bits), out int lpnumberofbyteswritten (número de bytes escritos)

        [DllImport("kernel32.dll")]
        public static extern IntPtr OpenProcess(uint dwDesiredAccess, bool bInheritHandle, int dwProcessId);
        //uint dwDesiredAccess (acesso desejado), bool binherithandle (herdar o handle), int dwprocessid (id do processo

        [DllImport("kernel32.dll")]
        public static extern bool ReadProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, byte[] lpBuffer, uint nSize, out int lpNumberOfBytesRead);

        public static void FindGame()
        {
            const int PROCESS_ALL_ACCESS = 0x1F0FFF; //flag para acesso total

            Process[] processos = Process.GetProcessesByName("ac_client"); //pega todos os processos com o nome "ac_client"

            if (processos.Length == 0)
            {
                Console.WriteLine("Jogo não encontrado.");
                return;
            }

            Process processo = processos[0]; //pega o primeiro processo que encontrar com o nome "AssaultCube"
            handle_process = OpenProcess(PROCESS_ALL_ACCESS, false, processo.Id);//abre o processo com o id do processo encontrado

            Console.WriteLine(" Handle do jogo: " + handle_process);
        }
        
        public static IntPtr getModuleAddress(string process_name,string moduleName) //pegar o nome do processo e o nome do módulo especifico
        {
            
            var processo = Process.GetProcessesByName(process_name).FirstOrDefault(); // pegar o nome do processo passado
            

           foreach (ProcessModule i in processo.Modules) // pra cada módulo do processo encontrado, verifica se o nome do módulo é igual ao nome passado
            { 
                if (i.ModuleName == moduleName) 
                {
                    return i.BaseAddress; //se encontrar o módulo, retorna o endereço base do módulo
                }
            
            }
            return IntPtr.Zero; //se não encontrar o módulo, retorna zero
        }


    }
}
