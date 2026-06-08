using UnityEngine;
using UnityEngine.Events;

public class SelectionArrow : MonoBehaviour
{
    [SerializeField] private RectTransform[] options;
    [SerializeField] private UnityEvent[] actions;

    [SerializeField] private AudioClip changeSound;
    [SerializeField] private AudioClip interactSound;

    private RectTransform rect;
    private int currentPosition;

    private void Awake()
    {
        rect = GetComponent<RectTransform>();
    }

    private void OnEnable()
    {
        currentPosition = 0;

        if (options.Length > 0)
            AssignPosition();
    }

    private void Update()
    {
        if (options.Length == 0) return;

        if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W))
            ChangePosition(-1);

        if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))
            ChangePosition(1);

        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter) || Input.GetKeyDown(KeyCode.E))
            Interact();
    }

    private void ChangePosition(int change)
    {
        currentPosition += change;

        if (SoundManager.instance != null && changeSound != null)
            SoundManager.instance.PlaySound(changeSound);

        if (currentPosition < 0)
            currentPosition = options.Length - 1;
        else if (currentPosition >= options.Length)
            currentPosition = 0;

        AssignPosition();
    }

    private void AssignPosition()
    {
        rect.position = new Vector3(
            rect.position.x,
            options[currentPosition].position.y,
            rect.position.z
        );
    }

    private void Interact()
    {
        if (SoundManager.instance != null && interactSound != null)
            SoundManager.instance.PlaySound(interactSound);

        if (actions.Length > currentPosition)
            actions[currentPosition].Invoke();
    }
}