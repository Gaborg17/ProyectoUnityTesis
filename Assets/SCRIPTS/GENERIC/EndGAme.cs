using UnityEngine;

public class EndGAme : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.Instance.FinishGame();
            GameManager.Instance.ToggleCursor();
        }
    }
}
