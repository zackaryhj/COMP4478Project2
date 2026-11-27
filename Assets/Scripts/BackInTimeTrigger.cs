using UnityEngine;

public class BackInTimeTrigger : MonoBehaviour
{

    [SerializeField] GameObject cutscene;
    private CutsceneTrigger cutscenetrigger;
    void Awake()
    {
        cutscenetrigger = cutscene.GetComponent<CutsceneTrigger>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            cutscenetrigger.PlayCutscene();
        }
    }

    
}
