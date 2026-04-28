using System;
using UnityEngine;

[Serializable]
public class Player
{
    public int Health;
    public int Ammo;
    public Vector3 ProjectileSpawnPoint;

    public Player (int health, int ammo)
    {
        Health = health;
        Ammo = ammo;
        ProjectileSpawnPoint = new Vector3(0.5f, 0, 0);
    }
}

public class Projectile
{
    public int Speed;
    public int Damage;
}

public class Figure
{
    public int SpeedRotation;
    public Vector3 DirectionRotation;
}
