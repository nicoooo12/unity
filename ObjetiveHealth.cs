using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ObjectiveHealth : MonoBehaviour
{
    [Header("Vida Inicial del Objetivo")]
    public int vidaTotal = 3;
    private int vidaActual;
    public TextMeshProUGUI countLives;

    // Propiedad de solo lectura para la accesibilidad
    public int VidaActual
    {
        get { return vidaActual; }
    }

    void Start()
    {
        vidaActual = vidaTotal;
        countLives.text = vidaActual.ToString();
    }

    public void TakeDamage(int damage)
    {
        vidaActual -= damage;

        countLives.text = vidaActual.ToString();

        if (vidaActual <= 0)
        {
            Die();
        } else
        {
            RoundManager rm = FindFirstObjectByType<RoundManager>();
            rm.EndRoundCombat();
            // rm.GoToNextRound();
            
        }
    }

    private void Die()
    {
        RoundManager rm = FindFirstObjectByType<RoundManager>();

        if (rm != null)
        {
            rm.ObjectiveDestroyed(gameObject.tag);
        }

        // Destruye el objetivo.
        Destroy(gameObject);
    }
}