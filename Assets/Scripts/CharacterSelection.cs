using UnityEngine;

public static class CharacterSelection
{
    public static CharacterClass Selected = CharacterClass.Warrior;
    public static bool HasSelection = false;

    public static void Set(CharacterClass c)
    {
        Selected = c;
        HasSelection = true;
    }
}