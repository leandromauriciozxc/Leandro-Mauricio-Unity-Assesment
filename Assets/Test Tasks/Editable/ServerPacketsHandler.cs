using System.Collections.Generic;
using TestTask.NonEditable;
using UnityEditor.Sprites;
using UnityEngine;

namespace TestTask.Editable
{
    public static class ServerPacketsHandler
    {
        #region Packet Handlers
        public static void LoginRequest(Packet packet)
        {
            var clientLogInResponse = ServerMock.Instance.TryConnectClient(out var clientId);
            SendLoginResponse(clientLogInResponse, clientId);

            if (clientLogInResponse == LoginResponse.Success)
            {
                var monster = ServerMock.Instance.ServerMobsManager.SpawnMonster();
                SendMonsterSpawn(monster);
            }
        }
        //sends monster data 
        public static void SendMonsterSpawn(MonsterData monster)
        {
            using (Packet packet = new Packet(2))
            {
                packet.Write(monster.MonsterId);
                packet.Write((byte)monster.MonsterType);
                packet.Write(monster.MonsterMaxHealth);
                packet.Write(monster.MonsterCurrentHealth);

                ServerMock.Instance.PacketSenderServer.SendToClient(packet);
            }
        }

        public static void ColorRequestReceived(Packet packet)
        {
            // Create ServerColors object
            ServerColors serverColors = new ServerColors();

            // Get generated colors
            var colors = serverColors.GetServerColors();

            //Create response packet (ID 4 = ColorResponse)
            Packet response = new Packet(4);

            // Convert IEnumerable to List so we can count
            List<Color> colorList = new List<Color>(colors);

            response.Write(colorList.Count);

            foreach (Color color in colorList)
            {
                response.Write(color.r);
                response.Write(color.g);
                response.Write(color.b);
            }

            ServerMock.Instance.PacketSenderServer.SendToClient(response);
        }
        //receiving monster damage 
        public static void MonsterDamageReceived(Packet packet)
        {
            int monsterId = packet.ReadInt();
            float damage = packet.ReadFloat();

            var monster = ServerMock.Instance.ServerMobsManager.MonsterData;

            if (monster.MonsterId != monsterId)
                return;

            monster.TakeDamage(damage);

            //to update the monster
            var updatedMonster = ServerMock.Instance.ServerMobsManager.MonsterData;

            SendMonsterSpawn(updatedMonster);
        }
        #endregion

        #region Packet Senders
        public static void SendLoginResponse(LoginResponse response, int clientId)
        {
            using (Packet packet = new Packet(1))
            {
                packet.Write((int)response);
                packet.Write(clientId);

                ServerMock.Instance.PacketSenderServer.SendToClient(packet);
            }
        }

        #endregion
    }
}

public enum LoginResponse
{
    Success = 0,
    Failure = 1,
}