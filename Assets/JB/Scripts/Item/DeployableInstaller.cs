
using UnityEngine;

public class DeployableInstaller : MonoBehaviour
{
    public GameObject barricadePrefab;
    [SerializeField] private float installDistance = 2f;

    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.Alpha1))
        {
            Install();
        }
    }

    private void Install()
    {
        Vector3 installPosition =
            transform.position + transform.forward * installDistance;

        installPosition.y += 0.5f;

        Instantiate(barricadePrefab, installPosition, transform.rotation);
    }
}
