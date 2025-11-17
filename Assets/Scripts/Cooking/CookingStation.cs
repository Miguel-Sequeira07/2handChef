using UnityEngine;

public class CookingStation : MonoBehaviour
{
    [Header("Heat Level")]
    [Range(0f, 3f)]
    public float heat = 1f;

    [Tooltip("Som de fritar opcional")]
    public AudioSource sizzleSound;

    private void OnTriggerEnter(Collider other)
    {
        if (sizzleSound && other.GetComponent<CookableItem>())
            sizzleSound.Play();
    }

    private void OnTriggerStay(Collider other)
    {
        CookableItem item = other.GetComponent<CookableItem>();
        if (item)
            item.ApplyHeat(Time.deltaTime * heat);
    }

    private void OnTriggerExit(Collider other)
    {
        if (sizzleSound && other.GetComponent<CookableItem>())
            sizzleSound.Stop();
    }
}
