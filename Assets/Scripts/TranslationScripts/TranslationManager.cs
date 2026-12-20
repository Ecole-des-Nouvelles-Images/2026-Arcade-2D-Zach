using TMPro;
using UnityEngine;

public class TranslationManager : MonoBehaviour
{
    public static TranslationManager instance;
    public int currentLanguage;
    [SerializeField] private TMP_Dropdown languageDropdown;
    
    private string[,] translations =
    {
        // french
        {
            "Commencer", // 0
            "Parametres", // 1
            "Credits", // 2
            "Quitter", // 3
            "Affichage", // 4
            "Commandes", // 5
            "Audio et Langue", // 6
            "Retour", // 7 67
            "Plein ecran", // 8
            "Resolution", // 9
            "Deplacements\n(Stick gauche)\n\nSaut \n(Xbox: a\nnintendo: b)\n\nCoup de langue \n(Xbox: x\nnintendo: y)", // 10
            "Sons", // 11
            "Musique", // 12
            "Langue", // 13
            "Choisissez votre personnage", // 14
            "Choisissez un personnage", // 15
            "Joueur 1", // 16
            "Joueur 2", // 17
            "Votre tour!", // 18
            "En attente du J1", // 19
            "En attente du J2", // 20
            "Confirmer?", // 21
            "Oui", // 22
            "Non", // 23
            "Pret ?", // 24
            "Presse la touche action pour annuler", // 25
        },

        // english
        {
            "Start", // 0
            "Settings", // 1
            "Credits", // 2
            "Quit", // 3
            "Display", // 4
            "Commands", // 5
            "Audio and Language", // 6
            "Return", // 7 67
            "Full screen", // 8
            "Resolution", // 9
            "Movements\n(Left stick)\n\nJump \n(Xbox: a\nnintendo: b)\n\nTongue hit \n(Xbox: x\nnintendo: y)", // 10
            "Sound", // 11
            "Music", // 12
            "Language", // 13
            "Choose your character", // 14
            "Choose a character", // 15
            "Player 1", // 16
            "Player 2", // 17
            "Your turn!", // 18
            "Waiting for P1", // 19
            "Waiting for P2", // 20
            "Confirm?", // 21
            "Yes", // 22
            "No", // 23
            "Ready ?", // 24
            "Press the action key to cancel", // 25
        },

        // spanish
        {
            "Commencer", // 0
            "Parametres", // 1
            "Credits", // 2
            "Quitter", // 3
            "Affichage", // 4
            "Commandes", // 5
            "Audio et Langue", // 6
            "Retour", // 7 67
            "Plein ecran", // 8
            "Resolution", // 9
            "Deplacements\n(Stick gauche)\n\nSaut \n(Xbox: a\nnintendo: b)\n\nCoup de langue \n(Xbox: x\nnintendo: y)", // 10
            "Sons", // 11
            "Musique", // 12
            "Langue", // 13
            "Choisissez votre personnage", // 14
            "Choisissez un personnage", // 15
            "Joueur 1", // 16
            "Joueur 2", // 17
            "Votre tour!", // 18
            "En attente du J1", // 19
            "En attente du J2", // 20
            "Confirmer?", // 21
            "Oui", // 22
            "Non", // 23
            "Pret ?", // 24
            "Presse la touche action pour annuler", // 25
        }
    };
    
    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
    }

    private void Start()
    {
        languageDropdown.onValueChanged.AddListener(SetLanguage);
        SetLanguage(languageDropdown.value);
    }
    
    public string GetTranslation(int index)
    {
        return translations[currentLanguage, index];
    }
    
    public void SetLanguage(int language)
    {
        currentLanguage = language;
        Debug.Log("Language changed to: " + language);

        TranslatedText[] texts = FindObjectsByType<TranslatedText>(FindObjectsInactive.Include, FindObjectsSortMode.None);

        foreach (TranslatedText text in texts)
            text.UpdateText();
    }
}
