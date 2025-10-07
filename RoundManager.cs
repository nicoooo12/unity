using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using System.Linq;

public class RoundManager : MonoBehaviour
{
    [HideInInspector] public bool isCombatPhase = false;

    [Header("Referencias de Scripts")]
    public SpawnCreature spawnCreatureScript;

    [Header("Controles de Ronda")]
    public int currentRound = 1;
    public int maxRounds = 3;

    // L�mites de personaje FIJOS por ronda (como en la versi�n estable anterior)
    private readonly int[] characterLimits = { 2, 3, 4 };

    [Header("Referencias UI (Asignar en Inspector)")]
    public Button startRoundButton;
    public Button nextRoundButton;
    public TMPro.TextMeshProUGUI roundText;

    [Header("Corazones de Vida")]
    public List<Image> playerHearts;
    public List<Image> enemyHearts;

    void Awake()
    {
        InitializeHearts();

        isCombatPhase = false;

        if (startRoundButton != null)
            startRoundButton.onClick.AddListener(StartRoundCombat);

        if (nextRoundButton != null)
            nextRoundButton.onClick.AddListener(GoToNextRound);

        Time.timeScale = 1;
        PrepareNextRound();
    }

    void FixedUpdate()
    {
        CheckForTotalElimination();
    }

    private void InitializeHearts()
    {
        foreach (var heart in playerHearts)
        {
            if (heart != null) heart.gameObject.SetActive(true);
        }
        foreach (var heart in enemyHearts)
        {
            if (heart != null) heart.gameObject.SetActive(true);
        }
    }

    // FUNCI�N AUXILIAR INCLUIDA
    private void UpdateUI()
    {
        if (roundText != null) roundText.text = $"Ronda: {currentRound}";
    }

    // FUNCI�N AUXILIAR INCLUIDA
    private void ClearSceneUnits()
    {
        character[] characters = FindObjectsByType<character>(FindObjectsSortMode.None);
        foreach (character unit in characters)
        {
            if (unit != null) Destroy(unit.gameObject);
        }
    }

    // ==========================================================
    // L�GICA DE VIDA Y REINICIO
    // ==========================================================

    public void ObjectiveDestroyed(string objectiveTag)
    {
        if (objectiveTag == "Castillo")
        {
            DeductLife(playerHearts);
        }
        else if (objectiveTag == "Portal")
        {
            DeductLife(enemyHearts);
        }

        if (Time.timeScale > 0)
        {
            EndRoundCombat();
        }
    }

    // FUNCI�N AUXILIAR INCLUIDA
    private void DeductLife(List<Image> heartList)
    {
        if (heartList.Count > 0)
        {
            int lastIndex = heartList.Count - 1;
            if (heartList[lastIndex] != null) heartList[lastIndex].gameObject.SetActive(false);
            heartList.RemoveAt(lastIndex);
        }

        if (playerHearts.Count == 0 || enemyHearts.Count == 0)
        {
            // GameOver();
        }
    }

    public void GameOver(bool isPlayerUnit)
    {
        Time.timeScale = 0;
        if (nextRoundButton != null) nextRoundButton.gameObject.SetActive(false);
        if (startRoundButton != null) startRoundButton.gameObject.SetActive(false);
        Debug.Log(!isPlayerUnit ? "�GAME OVER!" : "�VICTORIA!");
    }

    public void CheckForTotalElimination()
    {   
        int characterInScene = FindObjectsByType<character>(FindObjectsSortMode.None).Length;
        // int playerCount = FindObjectsByType<PlayerMovement>(FindObjectsSortMode.None).Length;
        // int enemyCount = FindObjectsByType<Enemymovement>(FindObjectsSortMode.None).Length;

        // if (playerCount == 0 && enemyCount > 0 && playerHearts.Count > 0)
        // {
        //     Debug.Log("Todas las unidades del jugador han sido eliminadas. Reiniciando la misma ronda.");

        //     currentRound--;

        //     EndRoundCombat();
        //     GoToNextRound();
        //     return;
        // }

        if (characterInScene == 0 && isCombatPhase)
        {   
            EndRoundCombat();
            return;
        }

    }

    // ==========================================================
    // FLUJO DE RONDAS
    // ==========================================================

    public void PrepareNextRound()
    {
        isCombatPhase = false;

        if (currentRound > maxRounds)
        {
            Debug.Log("�Fin de Rondas!");
            return;
        }

        if (nextRoundButton != null) nextRoundButton.gameObject.SetActive(false);
        if (startRoundButton != null) startRoundButton.gameObject.SetActive(true);

        
        ClearSceneUnits();
        UpdateUI();
    }

    public void EndRoundCombat()
    {
        isCombatPhase = false;
        if (startRoundButton != null) startRoundButton.gameObject.SetActive(false);

        if (Time.timeScale > 0)
        {
            if (nextRoundButton != null)
            {
                nextRoundButton.gameObject.SetActive(true);
            }
        }
    }

    public void StartRoundCombat()
    {
        isCombatPhase = true;
        if (startRoundButton != null) startRoundButton.gameObject.SetActive(false);
    }

    public void GoToNextRound()
    {
        currentRound++;
        // chage limit 
        FindFirstObjectByType<SpawnCreature>().limiteRonda = FindFirstObjectByType<SpawnCreature>().limiteRonda +1 ;
        FindFirstObjectByType<SpawnCreature>().personajesInstanciados = 0;
        PrepareNextRound();
    }

    // public void LoadNewScene(string sceneName)
    // {
    //     SceneManager.LoadScene(sceneName);
    //     Time.timeScale = 1;
    // }
}