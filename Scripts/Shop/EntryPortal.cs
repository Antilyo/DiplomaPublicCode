using System.Collections;
using UnityEngine;

public class EntryPortal : MonoBehaviour
{
    private PortalGate_Controller portalController;

    private void Start()
    {
        portalController = GetComponent<PortalGate_Controller>();

        if (portalController != null)
        {
            portalController.F_TogglePortalGate(true); // увімкнення при появі на рівні
            StartCoroutine(TurnOffSequence()); // для вимикання
        }
    }

    private IEnumerator TurnOffSequence()
    {
        yield return new WaitForSeconds(6f);
        portalController.F_TogglePortalGate(false); // вимикаємо після 6 с
    }
}
