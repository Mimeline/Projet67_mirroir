// Synchronisation de la sauvegarde avec le serveur, qui fait foi : au démarrage et à chaque écriture.
using System;
using Project.Network;
using UnityEngine;

namespace Project.Save
{
    public enum SendResult
    {
        Saved,
        Conflict,
        Offline,
    }

    public static class SaveSync
    {
        public static async Awaitable SyncAtStartup()
        {
            SaveReply server;
            try
            {
                server = await Api.Get<SaveReply>("/save");
            }
            catch (ApiException error) when (error.Status == 0)
            {
                return;
            }
            var local = LocalSave.Read();
            if (local != null && local.pending && local.version == server.version)
            {
                var result = await Send(local.data, local.version);
                if (result == SendResult.Saved || result == SendResult.Offline) return;
                await SyncAtStartup();
                return;
            }
            if (local == null || local.version != server.version || local.hash != server.hash)
            {
                LocalSave.Write(Stored(server.version, server.hash, server.data));
            }
        }

        public static async Awaitable Push(SaveData data)
        {
            if (LocalSave.Read() == null) await SyncAtStartup();
            var local = LocalSave.Read();
            if (local == null) return;
            LocalSave.Write(new SaveFile
            {
                version = local.version,
                hash = local.hash,
                pending = true,
                data = data,
            });
            if (await Send(data, local.version) == SendResult.Conflict) await SyncAtStartup();
        }

        static async Awaitable<SendResult> Send(SaveData data, int baseVersion)
        {
            try
            {
                var reply = await Api.Post<SaveReply>(
                    "/save",
                    new SaveRequest
                    {
                        base_version = baseVersion,
                        data = data,
                    });
                LocalSave.Write(Stored(reply.version, reply.hash, reply.data));
                return SendResult.Saved;
            }
            catch (ApiException error) when (error.Status == 409)
            {
                return SendResult.Conflict;
            }
            catch (ApiException error) when (error.Status == 0)
            {
                Debug.LogWarning("Serveur injoignable : la sauvegarde reste en local, en attente.");
                return SendResult.Offline;
            }
        }

        static SaveFile Stored(int version, string hash, SaveData data) => new SaveFile
        {
            version = version,
            hash = hash,
            pending = false,
            data = data,
        };
    }
}
