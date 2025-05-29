using ImGuiNET;
using ClickableTransparentOverlay;
using games;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System;
using games;

namespace Ui
{
    public class RenderClass : Overlay
    {
        bool check_infammo = false;
        bool check_infhp = false;

        protected override void Render()
        {
            

            
            ImGui.Begin("ZZZZZZZZZZZZZZZZZZZZZZZZZ");
            
            ImGui.SetWindowSize(new System.Numerics.Vector2(450, 250));

            

            var toggle_ammo = ImGui.Checkbox("Munição infinita", ref check_infammo);
            if (check_infammo)
            {
                // 1. Pega endereço base do módulo que vai ser inptr
                IntPtr baseAddress = Memo.getModuleAddress("ac_client", "ac_client.exe");

                // 2. Endereço do ponteiro para o jogador local (apontando para o jogador local)
                IntPtr localplayerPTRADDres = baseAddress + 0x0017E0A8;

                // 3. Buffer para armazenar o ponteiro lido da memória
                byte[] buffer = new byte[4]; // ponteiro de 4 bytes (32-bit)

                int bytesRead;
                // 4. Lê o endereço real do jogador local (ponteiro armazenado em localplayerPTRADDres)
                Memo.ReadProcessMemory(Memo.handle_process, localplayerPTRADDres, buffer, (uint)buffer.Length, out bytesRead);
               
                // 5. Converte o ponteiro para IntPtr
                IntPtr localplayer = (IntPtr)BitConverter.ToInt32(buffer, 0);

                // 6. Soma o offset da munição
                IntPtr municao = localplayer + 0x140;

                // 7. Prepara valor novo
                var valornovo = BitConverter.GetBytes(1000);
                int bytesw;

                // 8. Escreve novo valor no endereço da munição
                Memo.WriteProcessMemory(Memo.handle_process, municao, valornovo, (uint)valornovo.Length, out bytesw);

            }

            var toggle_hp = ImGui.Checkbox("Vida infinita", ref check_infhp);
            if (check_infhp)
            {
                //endereço vida: 
                var vida = (IntPtr)0x0089149C;
                //valor que vai substuir a munição
                var valornovo = BitConverter.GetBytes(9999);
                int bytesw;
                //função para escrever
                Memo.WriteProcessMemory(Memo.handle_process, vida, valornovo, (uint)valornovo.Length, out bytesw);
            }

            ImGui.Text("AAAAAAAAAAA");
            ImGui.End();
        }
    }
}

