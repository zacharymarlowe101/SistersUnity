using UnityEngine;

public class CharacterSelector : MonoBehaviour
{
    [SerializeField] private CharacterClass character = CharacterClass.Warrior;

    // Hook this to the Button's OnClick event in the Inspector
    public void SelectCharacter()
    {
        CharacterSelection.Set(character);
        Debug.Log($"Selected: {character}");
    }

    // Optional convenience wrappers for UnityEvents
    public void SelectWarrior() => CharacterSelection.Set(CharacterClass.Warrior);
    public void SelectMage()    => CharacterSelection.Set(CharacterClass.Mage);
    public void SelectRogue()   => CharacterSelection.Set(CharacterClass.Rogue);
}