using UnityEngine;
using UnityEngine.UI;

public class CreatureButtonHandler : MonoBehaviour
{
    [Header("Prefab del personaje que este botón invoca")]
    // Arrastra el prefab específico de este botón aquí en el Inspector.
    public GameObject playerPrefabToSpawn;

    // Referencia al script principal.
    private SpawnCreature spawner;

    //[System.Obsolete]
    void Start()
    {
        // Encuentra el GameManager y su script SpawnCreature.
        spawner = FindFirstObjectByType<SpawnCreature>();

        if (spawner == null)
        {
            Debug.LogError("ERROR: No se encontró el script SpawnCreature en la escena. Asegúrate de que está en el GameManager.");
            return;
        }

        // Aseguramos que el botón llame a la función correcta.
        Button btn = GetComponent<Button>();
        if (btn != null)
        {
            btn.onClick.RemoveAllListeners(); // Limpia listeners antiguos por seguridad
            btn.onClick.AddListener(OnButtonClick);
        }
    }

    public void OnButtonClick()
    {
        if (spawner != null && playerPrefabToSpawn != null)
        {
            // Llama a la función central, pasándole el prefab específico de ESTE botón.
            spawner.SpawnCreatureWithMouse(playerPrefabToSpawn);
        }
        else
        {
            Debug.LogWarning("No se puede invocar. Verifica que el 'playerPrefabToSpawn' esté asignado en el Inspector de este botón.");
        }
    }
}