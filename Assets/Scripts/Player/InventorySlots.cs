using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class InventorySlots : MonoBehaviour
{
    [Header("Slots (Transforms onde os itens ficam guardados)")]
    public Transform leftSlot;
    public Transform rightSlot;

    [Header("Slot Settings")]
    [Tooltip("Quais objetos podem ser guardados. Use tags para filtrar.")]
    public string allowedTag = "Pickup";

    [Tooltip("Distância em que o objeto é automaticamente puxado para o slot.")]
    public float snapDistance = 0.20f;

    [Tooltip("Desabilitar física ao guardar o item.")]
    public bool disablePhysicsInSlot = true;

    [Header("Feedback (Opcional)")]
    public AudioSource storeSound;
    public AudioSource retrieveSound;

    private XRGrabInteractable leftStoredItem;
    private XRGrabInteractable rightStoredItem;

    private void Update()
    {
        CheckSlot(leftSlot, ref leftStoredItem);
        CheckSlot(rightSlot, ref rightStoredItem);
    }

    private void CheckSlot(Transform slot, ref XRGrabInteractable storedItem)
    {
        if (storedItem != null)
        {
            // item stored — check retrieval
            if (!storedItem.isSelected && Vector3.Distance(storedItem.transform.position, slot.position) > snapDistance * 2f)
            {
                // item was manually taken out
                ReleaseItem(storedItem);
                storedItem = null;
            }
            return;
        }

        // No item stored - check if item is near
        Collider[] hits = Physics.OverlapSphere(slot.position, snapDistance);
        foreach (Collider col in hits)
        {
            if (!col.CompareTag(allowedTag)) continue;

            XRGrabInteractable item = col.GetComponent<XRGrabInteractable>();
            if (item == null) continue;
            if (item.isSelected) continue; // being held by hand

            // store the item
            StoreItem(item, slot);
            storedItem = item;
            break;
        }
    }

    private void StoreItem(XRGrabInteractable item, Transform slot)
    {
        // feedback
        if (storeSound) storeSound.Play();

        // disable physics
        Rigidbody rb = item.GetComponent<Rigidbody>();
        if (rb && disablePhysicsInSlot)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }

        // anchor item in slot
        item.transform.SetParent(slot);
        item.transform.localPosition = Vector3.zero;
        item.transform.localRotation = Quaternion.identity;

        // prevent grabbing via distance interaction
        item.trackPosition = false;
        item.trackRotation = false;
    }

    private void ReleaseItem(XRGrabInteractable item)
    {
        if (retrieveSound) retrieveSound.Play();

        // re-enable physics
        Rigidbody rb = item.GetComponent<Rigidbody>();
        if (rb && disablePhysicsInSlot)
        {
            rb.isKinematic = false;
            rb.useGravity = true;
        }

        // detach item
        item.transform.SetParent(null);

        item.trackPosition = true;
        item.trackRotation = true;
    }

    private void OnDrawGizmosSelected()
    {
        if (leftSlot)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(leftSlot.position, snapDistance);
        }
        if (rightSlot)
        {
            Gizmos.color = Color.magenta;
            Gizmos.DrawWireSphere(rightSlot.position, snapDistance);
        }
    }
}
