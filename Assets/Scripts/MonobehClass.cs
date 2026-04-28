using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Zenject;

public class MonobehClass : MonoBehaviour
{
    [Header("Players")]
    public List<Player> AllPlayers = new();
    public List<Player> Tanks = new();
    public List<Player> Damagers = new();
    [Space]
    [Header("Debug")]
    [Range(1, 50)] public int SpawnPlayerCount;
    [Space]
    [Header("Addressables")]
    public List<GameObject> Objects;
    [SerializeField] private Transform[] _spawnPoints;
    [SerializeField] private AssetReferenceGameObject _objReference;
    [SerializeField] private string _objAddress;
    [Inject] private AdressablesTest AddresablessMethod;


    [ContextMenu("Set Random Players")]
    private void SetRandomPlayers()
    {
        for(int i = 0; i < SpawnPlayerCount; i++)
            AllPlayers.Add(new Player(Random.Range(1, 100), Random.Range(0, 100)));
    }

    [ContextMenu("Sorting Players")]
    private void SortPlayers()
    {
        Tanks = AllPlayers.SortPlayersTanks().Item1; //Расширение
        Damagers = AllPlayers.SortPlayersTanks().Item2; //Расширение
    }

    [ContextMenu("Clear Players")]
    private void ClearAllPlayers()
    {
        AllPlayers.Clear();
        Tanks.Clear();
        Damagers.Clear();
    }

    [ContextMenu("Spawn Player")]
    private async void SpawnPlayer()
    {
        var playerObj = await AddresablessMethod.RequestObject(_objAddress);
        Objects.Add(Instantiate(playerObj, _spawnPoints[0].position, Quaternion.identity, _spawnPoints[0]));
    }

    [ContextMenu("Spawn Figure")]
    private async void SpawnOther()
    {
        var otherObj = await AddresablessMethod.RequestSpawnObject(_objReference, _spawnPoints[1].position);
        Objects.Add(otherObj);
    }

    [ContextMenu("Clear Objects")]
    private void ClearObjects()
    {
        if(Objects.Count == 0) return;

        var allPlayers = Objects.Where(a => a.tag == "Player");
        var otherFigure = Objects.Where(a => a.tag != "Player");

        foreach (var player in allPlayers)
            Destroy(player);

        AddresablessMethod.Dispose();

        foreach (var other in otherFigure)
            AddresablessMethod.DestroyObject(other);

        Objects.Clear();
    }

    private void OnDestroy()
    {
        ClearObjects();
    }
}
