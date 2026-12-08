using System;
using System.Collections.Generic;
using System.Text;

namespace DungeonGame.Models;

public class Bestiary
{
    private HashSet<string> seenKinds = new HashSet<string>();

    public int TotalKinds { get; }

    public Bestiary(int totalKinds)
    {
        TotalKinds = totalKinds;
    }

    public int SeenCount => seenKinds.Count;

    // true - этот вид встречен впервые
    public bool Register(Enemy enemy)
    {
        return seenKinds.Add(enemy.Kind);
    }
}
