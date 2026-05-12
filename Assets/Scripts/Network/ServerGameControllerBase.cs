using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GameCore;
using Mirror;
using UnityEngine;

public abstract class ServerGameControllerBase : NetworkBehaviour
{
    protected bool _gameCoreInitialized = false;

    protected int _expectedDevices = 0;
    protected int _devicesReported = 0;

    protected abstract System.Type ClientControllerType { get; }

    public override void OnStartServer()
    {
        base.OnStartServer();

        _expectedDevices = NetworkServer.connections.Count;
        _devicesReported = 0;

        PlayersConfigHolder.Players ??= new List<PlayerCreationData>();
        StartCoroutine(InitWhenClientsReady());
    }

    public override void OnStopServer()
    {
        ClearGameCoreOnStopServer();

        base.OnStopServer();
    }

    protected abstract void ClearGameCoreOnStopServer();

    #region Waiting for clients / devices

    [Server]
    private IEnumerator InitWhenClientsReady()
    {
        while (true)
        {
            var allControllers = FindObjectsOfType(ClientControllerType);
            if (allControllers.Length >= _expectedDevices)
                break;

            yield return null;
        }

        TryInitGameCoreWhenReady();
    }

    [Server]
    protected void TryInitGameCoreWhenReady()
    {
        if (_gameCoreInitialized)
            return;

        if (_devicesReported < _expectedDevices)
        {
            return;
        }

        InitGameCoreWithPlayers();
    }

    protected abstract void InitGameCoreWithPlayers();

    #endregion

    #region Players registration

    [Server]
    protected void RegisterPlayersInternal(NetworkConnectionToClient conn, PlayerCreationData[] players)
    {
        int deviceId = CarcassonneNetworkManager.Instance.GetDeviceIdForConnection(conn);

        if (PlayersConfigHolder.Players == null)
            PlayersConfigHolder.Players = new List<PlayerCreationData>();

        var occupiedColors = new HashSet<ChipColor>(PlayersConfigHolder.Players.Select(p => p.Color));

        ChipColor[] allColors =
        {
            ChipColor.Blue,
            ChipColor.Green,
            ChipColor.Cyan,
            ChipColor.Purple,
            ChipColor.Yellow
        };

        var rnd = new System.Random();
        var freeColors = allColors.Where(c => !occupiedColors.Contains(c)).ToList();

        foreach (var p in players)
        {
            var data = p;
            data.DeviceId = deviceId;

            if (occupiedColors.Contains(data.Color) && freeColors.Count > 0)
            {
                int idx = rnd.Next(freeColors.Count);
                data.Color = freeColors[idx];
                freeColors.RemoveAt(idx);
                occupiedColors.Add(data.Color);
            }

            PlayersConfigHolder.Players.Add(data);
        }

        _devicesReported++;

        TryInitGameCoreWhenReady();
    }

    [Server]
    protected void RegisterEmptyDeviceInternal(NetworkConnectionToClient conn)
    {
        int deviceId = CarcassonneNetworkManager.Instance.GetDeviceIdForConnection(conn);
        _devicesReported++;

        TryInitGameCoreWhenReady();
    }

    [Server]
    protected void RenumberPlayerIds()
    {
        if (PlayersConfigHolder.Players == null || PlayersConfigHolder.Players.Count == 0)
        {
            return;
        }

        for (int i = 0; i < PlayersConfigHolder.Players.Count; i++)
        {
            var p = PlayersConfigHolder.Players[i];
            p.Id = i;
            PlayersConfigHolder.Players[i] = p;
        }
    }

    #endregion

    #region Remove players by device

    [Server]
    public void RemoveAllPlayersOfDevice(int deviceId)
    {
        if (PlayersConfigHolder.Players == null || PlayersConfigHolder.Players.Count == 0)
            return;

        var toRemove = PlayersConfigHolder.Players
            .Where(p => p.DeviceId == deviceId)
            .Select(p => p.Id)
            .ToList();

        if (toRemove.Count == 0)
        {
            return;
        }

        foreach (var playerId in toRemove)
        {
            RemovePlayerFromGameCore(playerId);
        }
    }

    protected abstract void RemovePlayerFromGameCore(int playerId);

    #endregion

    #region Device disconnect adjustment (for Nine)

    [Server]
    public virtual void HandleDeviceDisconnect(int deviceId)
    {
    }

    #endregion
}
