using UnityEngine;

public class ToggleObjects : MonoBehaviour
{
    public GameObject objectToActivate;
    public GameObject objectToDeactivate1;
    public GameObject objectToDeactivate2;

    public void Toggle()
    {
        if (objectToActivate != null)
            objectToActivate.SetActive(true);

        if (objectToDeactivate1 != null)
            objectToDeactivate1.SetActive(false);

        if (objectToDeactivate2 != null)
            objectToDeactivate2.SetActive(false);
    }
}
