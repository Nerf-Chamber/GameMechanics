using UnityEngine;

public class DialogTrigger : MonoBehaviour
{
    [SerializeField] private GameObject visualCue;
    [SerializeField] private TextAsset inkJSON;
    [SerializeField] private LayerMask playerMask;

    private bool playerInRange;

    private void Awake()
    {
        playerInRange = false;
        visualCue.SetActive(playerInRange);

        Player.OnInteractPressed += EnterDialogMode;
    }
    private void OnDestroy() { Player.OnInteractPressed -= EnterDialogMode; }

    private void FixedUpdate() { visualCue.SetActive(playerInRange && !DialogManager.GetInstance().dialogIsPlaying); }

    private void OnTriggerEnter2D(Collider2D collider) { if (collider.gameObject.layer == LayerMask.NameToLayer(playerMask.ToString())) playerInRange = true; }
    private void OnTriggerExit2D(Collider2D collider) { if (collider.gameObject.layer == LayerMask.NameToLayer(playerMask.ToString())) playerInRange = false; }

    private void EnterDialogMode()
    {
        if (!playerInRange) return;

        if (!DialogManager.GetInstance().dialogIsPlaying) { DialogManager.GetInstance().EnterDialogMode(inkJSON); }
        else { DialogManager.GetInstance().ContinueDialog(); }
    }
}
