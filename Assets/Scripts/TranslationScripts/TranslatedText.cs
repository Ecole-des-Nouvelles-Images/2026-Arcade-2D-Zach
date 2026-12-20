using TMPro;
using UnityEngine;
using UnityEngine.PlayerLoop;

public class TranslatedText : MonoBehaviour
{
    [SerializeField] private int translationIndex;
    private TMP_Text text;

    private void Start()
    {
        UpdateText();
    }

    public void UpdateText()
    {
        text = GetComponent<TMP_Text>();
        text.text = TranslationManager.instance.GetTranslation(translationIndex);
    }
}