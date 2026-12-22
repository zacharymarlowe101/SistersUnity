using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SpriteCycler : MonoBehaviour
{
    public Image targetImage;                 // the UI Image to swap
    public TMP_Text storyText;      // the TextMeshProText to display story lines

    public List<Sprite> sprites = new List<Sprite>(); // 11 sprites
    public List<string> storyLines = new List<string>();
    public int startIndex = 0;

    int index;

    void Start()
    {
        if (targetImage == null)
        {
            Debug.LogWarning("SpriteCycler: no target Image assigned on " + name);
            return;
        }
        if (sprites.Count == 0)
        {
            Debug.LogWarning("SpriteCycler: sprite list is empty on " + name);
            return;
        }

        index = Mathf.Clamp(startIndex, 0, sprites.Count - 1);
        Apply();
    }

    public void Next()
    {
        if (sprites.Count == 0) return;
        if (index >= sprites.Count - 1) return; // no wrap
        index++;
        Apply();
    }

    public void Previous()
    {
        if (sprites.Count == 0) return;
        if (index <= 0) return; // no wrap
        index--;
        Apply();
    }

    void Apply()
    {
        if (targetImage != null && sprites.Count > 0){
            targetImage.sprite = sprites[index];
            storyText.text = storyLines[index];
        }
    }
}