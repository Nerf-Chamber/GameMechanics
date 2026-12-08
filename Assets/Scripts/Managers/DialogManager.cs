using Ink.Runtime;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DialogManager : MonoBehaviour
{
    private static DialogManager instance;

    [Header("UI")]
    [SerializeField] private GameObject dialogPanel;
    [SerializeField] private TextMeshProUGUI dialogText;

    [Header("Choices")]
    [SerializeField] private ChoiceButton choicePrefab;
    [SerializeField] private Transform choicesContainer;

    [Header("Typing")]
    [SerializeField] private float typingSpeed = 0.03f;

    public bool dialogIsPlaying { get; private set; }
    private bool isTyping;
    private string currentLine;

    private Story currentStory;
    private Coroutine typingCoroutine;

    // Pool d'opcions: es creen sota demanda i es reutilitzen
    private readonly List<ChoiceButton> choicePool = new();

    private void Awake() 
    {
        if (instance != null) Debug.LogWarning("Més d'un DialogManager! Compte!");
        instance = this;
    }
    public static DialogManager GetInstance() { return instance; }

    private void Start()
    {
        dialogIsPlaying = false;
        dialogPanel.SetActive(dialogIsPlaying);
        HideChoices();
    }

    public void EnterDialogMode(TextAsset inkJSON)
    {
        currentStory = new Story(inkJSON.text);
        BindExternalFunctions();

        dialogIsPlaying = true;
        dialogPanel.SetActive(dialogIsPlaying);

        ContinueDialog();
    }

    private void ExitDialogMode()
    {
        dialogIsPlaying = false;
        dialogPanel.SetActive(dialogIsPlaying);
        dialogText.text = "";

        if (typingCoroutine != null) StopCoroutine(typingCoroutine);

        isTyping = false;
        HideChoices();
    }

    public void ContinueDialog()
    {
        if (!dialogIsPlaying) return;

        if (isTyping)
        {
            StopCoroutine(typingCoroutine);
            dialogText.text = currentLine;
            FinishLine();

            return;
        }

        // Si hi ha opcions a pantalla, esperem que el jugador esculli
        if (!currentStory.canContinue && currentStory.currentChoices.Count > 0) return;

        if (currentStory.canContinue)
        {
            currentLine = currentStory.Continue();
            Debug.Log(currentLine);
            typingCoroutine = StartCoroutine(TypeLine(currentLine));
        }
        else ExitDialogMode();
    }
    private IEnumerator TypeLine(string line)
    {
        isTyping = true;
        dialogText.text = "";

        foreach (char letter in line)
        {
            dialogText.text += letter;
            yield return new WaitForSeconds(typingSpeed);
        }

        typingCoroutine = null;
        FinishLine();
    }

    private void DisplayChoices()
    {
        if (currentStory.canContinue) return;

        List<Choice> currentChoices = currentStory.currentChoices;
        if (currentChoices.Count == 0) return;

        // Sobrecàrrega: Instantiate(Object original, Transform parent)
        while (choicePool.Count < currentChoices.Count)
            choicePool.Add(Instantiate(choicePrefab, choicesContainer));

        for (int i = 0; i < choicePool.Count; i++)
        {
            bool used = i < currentChoices.Count;
            choicePool[i].gameObject.SetActive(used);

            if (used)
            {
                int index = i;
                choicePool[i].Setup(currentChoices[i].text, () => SelectChoice(index));
            }
        }
    }
    private void SelectChoice(int index)
    {
        currentStory.ChooseChoiceIndex(index);
        HideChoices();
        ContinueDialog();
    }
    private void HideChoices()
    {
        foreach (ChoiceButton choice in choicePool)
            choice.gameObject.SetActive(false);
    }
    private void FinishLine()
    {
        isTyping = false;
        DisplayChoices();
    }
    private void BindExternalFunctions()
    {
        currentStory.BindExternalFunction("set_flag", (string flag) => GameState.Instance.SetFlag(flag));
        currentStory.BindExternalFunction("has_flag", (string flag) => GameState.Instance.HasFlag(flag));
    }
}
