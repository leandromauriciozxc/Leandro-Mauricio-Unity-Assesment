using System;
using System.Collections.Generic;
using TestTask.NonEditable;
using UnityEngine;

namespace TestTask.Editable
{
    public static class ClientPacketsHandler
    {
        #region Packet Handlers
        public static void LoginDataReceived(Packet packet)
        {
            int responseCode = packet.ReadInt();
            int clientId = packet.ReadInt();

            ClientManager.Instance.SetClientLogInStatus(responseCode, clientId);
        }
        // STEP 6: Client receives colors from server
        public static void ColorResponseReceived(Packet packet)
        {
            int count = packet.ReadInt();

            List<Color> colors = new List<Color>();

            for (int i = 0; i < count; i++)
            {
                float r = packet.ReadFloat();
                float g = packet.ReadFloat();
                float b = packet.ReadFloat();

                colors.Add(new Color(r, g, b));
            }

            ClientColors.Instance.SetColors(colors);
        }
        #endregion

        #region Packet Senders
        public static void SendLoginRequest()
        {
            Packet packet = new Packet(1);
            ClientManager.Instance.PacketSenderClient.SendToServer(packet);
        }

        public static void MonsterSpawnReceived(Packet packet)
        {
            int id = packet.ReadInt();
            MonsterNames type = (MonsterNames)packet.ReadByte();
            float max = packet.ReadFloat();
            float current = packet.ReadFloat();

            ClientMobsManager.Instance.CreateOrUpdateMonster(id, type, max, current);
        }
        public static void SendColorRequest()
        {
            Packet packet = new Packet(3); // 3 = RequestColor packet ID
            ClientManager.Instance.PacketSenderClient.SendToServer(packet);
        }
        #endregion
    }
}
