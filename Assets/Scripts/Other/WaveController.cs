using UnityEngine;

public class WaveController : MonoBehaviour
{
    [SerializeField] private EnemySpawner enemySpawner;
    [SerializeField] private DeckUpgrader deckUpgrader;

    private int waveNumber = 1;
    private bool waitingForWave;

    private void Start()
    {
        Upgrader.Instance.BeginNewRun();
        ShowUpgradeChoice();
    }

    private void Update()
    {
        if (waitingForWave && enemySpawner.IsWaveComplete)
        {
            waitingForWave = false;
            ShowUpgradeChoice();
        }
    }

    private void ShowUpgradeChoice()
    {
        deckUpgrader.ShowChoices(StartNextWave);
    }

    private void StartNextWave()
    {
        int enemyCount = 5 + (waveNumber - 1) * 2;

        enemySpawner.StartWave(enemyCount);

        waitingForWave = true;
        waveNumber++;
    }
}