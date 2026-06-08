using UnityEngine;
using TMPro;
using UnityEngine.InputSystem; // This fixes the error

public class SimpleDialogue : MonoBehaviour
{
    public TextMeshProUGUI dialogueText;
    public string[] lines;
    private int current;
    private bool nearPlayer;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            nearPlayer = true;
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
            nearPlayer = false;
    }

    void Update()
    {
        // New Input System way to check Space key
        if (nearPlayer && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            if (!dialogueText.gameObject.activeSelf)
            {
                dialogueText.gameObject.SetActive(true);
                current = 0;
                dialogueText.text = lines[current];
            }
            else
            {
                current++;
                if (current < lines.Length)
                    dialogueText.text = lines[current];
                else
                    dialogueText.gameObject.SetActive(false);
            }
        }
    }
}