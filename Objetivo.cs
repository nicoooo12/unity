using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class Objective : MonoBehaviour
{
    private const int DAMAGE_AMOUNT = 1;

    private RoundManager roundManager;

    void Awake()
    {
        roundManager = FindFirstObjectByType<RoundManager>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (roundManager == null || !roundManager.isCombatPhase) return;

        character collisionCharacter = other.GetComponentInParent<character>();
        // PlayerMovement pMove = other.GetComponentInParent<PlayerMovement>();
        // Enemymovement eMove = other.GetComponentInParent<Enemymovement>();

        GameObject unitToDestroy = collisionCharacter.gameObject;
        // if (pMove != null) unitToDestroy = pMove.gameObject;
        // else if (eMove != null) unitToDestroy = eMove.gameObject;   

        if (unitToDestroy == null) return;

        ObjectiveHealth health = GetComponent<ObjectiveHealth>();
        if (health == null) return;

        bool isPlayerUnit = !collisionCharacter.IsEnemy();

        // Objetivo: El PORTAL (Atacado por JUGADOR)
        if (gameObject.CompareTag("Portal") && isPlayerUnit)
        {
            health.TakeDamage(DAMAGE_AMOUNT);
            Destroy(unitToDestroy);
        }

        // Objetivo: El CASTILLO (Atacado por ENEMIGO)
        else if (gameObject.CompareTag("Castillo") && !isPlayerUnit)
        {
            health.TakeDamage(DAMAGE_AMOUNT);
            Destroy(unitToDestroy);
        }
    }
}