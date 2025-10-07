using UnityEngine;

public class Barriers : MonoBehaviour
{

    public enum BarriersType { Castillo, Portal };
    [Header("Tipo de Barrera")]
    public BarriersType currentBarrier;

    void OnTriggerEnter2D(Collider2D other)
    {
        character collisionCharacter = other.GetComponentInParent<character>();

        if (collisionCharacter == null) return;

        bool isPlayerUnit = !collisionCharacter.IsEnemy();

        if (currentBarrier == BarriersType.Portal && isPlayerUnit)
        {
            Destroy(collisionCharacter.gameObject);
            RoundManager rm = FindFirstObjectByType<RoundManager>();
            rm.GameOver(isPlayerUnit);
        }

        if (currentBarrier == BarriersType.Castillo && !isPlayerUnit)
        {
            Destroy(collisionCharacter.gameObject);
            RoundManager rm = FindFirstObjectByType<RoundManager>();
            rm.GameOver(isPlayerUnit);
        }
    }
}
