using TMPro;
using UnityEngine;

public class CharacterTextMimicScript : MonoBehaviour
{
    TMP_Text thisText;
    TMP_Text grandparentText;
    Transform grandparent;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        grandparent = transform.parent?.parent;
        thisText = GetComponent<TMP_Text>();
        grandparentText = grandparent.GetComponent<TMP_Text>();
    }

    // Update is called once per frame
    void Update()
    {
        if (grandparentText == null)
        {
            grandparent = transform.parent?.parent;
            grandparentText = GetComponentInParent<TMP_Text>();
            return;
        }
        thisText.text = grandparentText.text;
    }
}
