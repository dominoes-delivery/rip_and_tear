using UnityEngine;
using UnityEngine.SceneManagement;
public class SceneTrigger : MonoBehaviour
{

    [Tooltip("Exact name of the scene to load")]
    [SerializeField] private string sceneName;
    [Tooltip("Name of tag that triggers the loading")]
    [SerializeField] private string triggerTag;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(triggerTag))
        {
            SceneManager.LoadScene(sceneName, LoadSceneMode.Single);
        }
    }
}


//🗣️🔥🔥🔥🔥✌️😭🙏😭