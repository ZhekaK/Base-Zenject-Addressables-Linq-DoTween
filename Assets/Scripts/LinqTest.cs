using UnityEngine;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;

public static class LinqTest
{
    //Расширение
    public static (List<Player>, List<Player>) SortPlayersTanks(this List<Player> players)
    {
        var result1 = players.Where(a => a.Health > a.Ammo)
        .OrderByDescending(a => a.Health)
        .ThenByDescending(a => a.Ammo)
        .Select(a =>
        {
            a.Ammo /= 2;
            return a;
        })
        .ToList();

        var result2 = players.Where(a => a.Health <= a.Ammo)
        .OrderByDescending(a => a.Ammo)
        .ThenByDescending(a => a.Health)
        .Select(a =>
        {
            a.Health /= 2;
            return a;
        })
        .ToList();

        return (result1, result2);
    }
}
