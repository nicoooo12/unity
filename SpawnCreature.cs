using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class SpawnCreature : MonoBehaviour
{
    // [Header] para prefabJugador ha sido eliminado, ya que el prefab viene del botón.

    [Header("Prefabs posibles para enemigos (elige 3 en el inspector)")]
    public GameObject[] prefabsEnemigos;

    [Header("Distancia fija entre personaje y enemigo en X")]
    public float distanciaX = 10.81f;

    private Transform creatureSeguidor;  // personaje temporal que sigue al mouse
    private bool instanciando = false;

    // Control de rondas
    [HideInInspector] public int limiteRonda = 2;
    [HideInInspector] public int personajesInstanciados = 0;

    // === LLAMADO DESDE EL BOTÓN UI (MODIFICADO para recibir el prefab) ===
    public void SpawnCreatureWithMouse(GameObject prefabJugadorElegido)
    {
        if (instanciando) return; // si ya hay uno en pantalla, no hacer nada

        // Instancia el prefab del jugador que el botón le pasó
        creatureSeguidor = Instantiate(prefabJugadorElegido).transform;
        instanciando = true;

        StartCoroutine(FollowMouse());
    }

    IEnumerator FollowMouse()
    {
        while (instanciando && creatureSeguidor != null)
        {
            // Evita seguir si el puntero está sobre UI
            if (!EventSystem.current || !EventSystem.current.IsPointerOverGameObject())
            {
                Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                mousePos.z = 0;
                creatureSeguidor.position = mousePos;
            }
            yield return null;
        }
    }

    private void Update()
    {
        if (!instanciando || creatureSeguidor == null) return;

        // Detectar clic izquierdo para colocar
        if (Input.GetMouseButtonDown(0))
        {
            // Ignorar clic sobre UI
            if (EventSystem.current && EventSystem.current.IsPointerOverGameObject())
                return;

            // Comprobar límite de ronda
            if (limiteRonda > 0 && personajesInstanciados >= limiteRonda)
            {
                Debug.Log("Límite de personajes alcanzado para esta ronda.");
                DestruirYCancelarInstancia(); // Destruye el seguidor si se alcanzó el límite
                return;
            }

            // Fijar la posición final
            Vector3 placedPos = creatureSeguidor.position;

            // Instanciar enemigo aleatorio a la derecha
            int index = Random.Range(0, prefabsEnemigos.Length);
            GameObject enemyPrefab = prefabsEnemigos[index];
            GameObject enemy = Instantiate(enemyPrefab);
            enemy.transform.position = new Vector3(
                placedPos.x + distanciaX,
                placedPos.y,
                placedPos.z
            );

            personajesInstanciados++;

            // Corrección: Detiene el seguimiento y PERMITE que el objeto permanezca.
            DetenerSeguimientoYColocar();
        }

        // Opcional: Clic derecho para cancelar la colocación
        if (Input.GetMouseButtonDown(1))
        {
            Debug.Log("Colocación cancelada por el usuario.");
            DestruirYCancelarInstancia();
        }
    }

    /// <summary>
    /// Llamada al colocar con éxito. El objeto permanece en la escena.
    /// </summary>
    private void DetenerSeguimientoYColocar()
    {
        StopAllCoroutines();
        instanciando = false;
        // La variable creatureSeguidor se pone a null, pero el GameObject sigue existiendo.
        creatureSeguidor = null;
    }

    /// <summary>
    /// Llamada al cancelar o alcanzar el límite. Destruye el objeto flotante.
    /// </summary>
    private void DestruirYCancelarInstancia()
    {
        StopAllCoroutines();
        instanciando = false;
        if (creatureSeguidor != null)
        {
            Destroy(creatureSeguidor.gameObject); // Destruye el objeto que flotaba
            creatureSeguidor = null;
        }
    }

    // Llamado por RoundManager
    public void PrepararRonda(int limite)
    {
        limiteRonda = limite;
        personajesInstanciados = 0;
        Debug.Log($"Ronda preparada: se pueden colocar {limite} personajes.");
    }
}