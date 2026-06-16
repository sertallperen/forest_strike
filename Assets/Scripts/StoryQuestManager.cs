using UnityEngine;

public class StoryQuestManager : MonoBehaviour
{
    public GameObject repairedOutpostObjects;
    public GameObject enemyWaveObjects;
    public GameObject evacCar;
    public InjuredSoldierFollower injuredSoldierFollower;
    public Transform player;
    public Material enemyMaterial;
    public Material scoutEnemyMaterial;
    public Material bruteEnemyMaterial;
    public GameObject enemyVisualPrefab;
    public AnimationClip soldierIdleClip;
    public AnimationClip soldierRunClip;
    public AnimationClip soldierShootClip;
    public Transform[] enemySpawnPoints;
    public int enemiesToDefeat = 30;
    public int enemiesPerWave = 6;
    public Vector3 outpostCenter = new Vector3(0f, 0f, 65f);
    public float minimumSpawnDistanceFromOutpost = 18f;
    public float timeBetweenWaves = 10f;
    public float mediumSpawnMinDistance = 24f;
    public float mediumSpawnMaxDistance = 34f;
    public float soldierEvacLineX = 76f;
    public float soldierEvacLineZ = -42f;

    private int questStage;
    private int currentWave;
    private int aliveEnemies;
    private int defeatedInWave;
    private int nextStageAfterWave;
    private bool waveActive;
    private bool missionComplete;

    private void Update()
    {
        if (missionComplete || questStage < 10)
        {
            return;
        }

        if (IsPlayerAtEvacArea() && IsSoldierAtEvacCar())
        {
            CompleteMission();
        }
    }

    private void Start()
    {
        FindPlayer();

        if (repairedOutpostObjects != null)
        {
            repairedOutpostObjects.SetActive(false);
        }

        if (enemyWaveObjects != null)
        {
            enemyWaveObjects.SetActive(false);
        }

        if (evacCar != null)
        {
            evacCar.SetActive(false);
        }

        questStage = 0;
        ShowMission("Mission: Move through the forest road. Reach checkpoint 1.");
    }

    public void HandleTrigger(string triggerId, PlayerInventory inventory)
    {
        if (missionComplete || waveActive)
        {
            return;
        }

        if (triggerId == "ForestCheckpoint1" && questStage == 0)
        {
            StartWave(1, 2, "Mission: Forest checkpoint 1 cleared. Continue to checkpoint 2.");
            return;
        }

        if (triggerId == "ForestCheckpoint2" && questStage == 2)
        {
            StartWave(2, 4, "Mission: Forest route secured. Reach the outpost and check the injured soldier.");
            return;
        }

        if (triggerId == "InjuredSoldier")
        {
            HandleInjuredSoldier(inventory);
            return;
        }

        if (triggerId == "SupplyBox")
        {
            HandleSupplyBox(inventory);
            return;
        }

        if (triggerId == "EscortCheckpoint1" && questStage == 7)
        {
            StartWave(3, 8, "Mission: Escort route checkpoint 1 cleared. Keep moving toward the vehicle.");
            return;
        }

        if (triggerId == "EscortCheckpoint2" && questStage == 8)
        {
            StartWave(4, 9, "Mission: Escort route checkpoint 2 cleared. The evacuation vehicle is closer now.");
            return;
        }

        if (triggerId == "EscortCheckpoint3" && questStage == 9)
        {
            StartWave(5, 10, "Mission: Final enemy group defeated. Bring the soldier to the evacuation vehicle.");
            return;
        }

        if (triggerId == "EvacCar")
        {
            HandleEvacCar();
        }
    }

    public void EnemyDefeated()
    {
        if (!waveActive || missionComplete)
        {
            return;
        }

        defeatedInWave++;
        aliveEnemies--;
        ShowMission("Wave " + currentWave + "/5 | Enemies alive: " + aliveEnemies + " | Defeated: " + defeatedInWave + "/" + enemiesPerWave);

        if (aliveEnemies <= 0)
        {
            CompleteWave();
        }
    }

    private void HandleInjuredSoldier(PlayerInventory inventory)
    {
        if (questStage < 4)
        {
            ShowMission("Mission: Secure the forest checkpoints before reaching the injured soldier.");
            return;
        }

        if (questStage == 4)
        {
            questStage = 5;
            ShowMission("Mission: The soldier is injured. Find 1 Bandage and bring it back.");
            return;
        }

        if (questStage != 5)
        {
            return;
        }

        if (!inventory.HasItem("Bandage", 1))
        {
            ShowMission("Mission: You still need 1 Bandage for the injured soldier.");
            return;
        }

        inventory.RemoveItem("Bandage", 1);
        questStage = 6;
        ShowMission("Mission: Soldier stabilized. Collect 3 Wood and repair the outpost at the supply box.");
    }

    private void HandleSupplyBox(PlayerInventory inventory)
    {
        if (questStage < 6)
        {
            ShowMission("Mission: Help the injured soldier first.");
            return;
        }

        if (questStage != 6)
        {
            return;
        }

        if (!inventory.HasItem("Wood", 3))
        {
            ShowMission("Mission: You still need 3 Wood to repair the outpost.");
            return;
        }

        inventory.RemoveItem("Wood", 3);
        questStage = 7;

        if (repairedOutpostObjects != null)
        {
            repairedOutpostObjects.SetActive(true);
        }

        if (evacCar != null)
        {
            evacCar.SetActive(true);
        }

        EnableSoldierCommands(inventory.transform);
        ShowMission("Mission: Outpost repaired. Press E near the soldier to follow/wait. Press F near him for ammo.");
    }

    private void HandleEvacCar()
    {
        if (questStage < 10)
        {
            ShowMission("Mission: You cannot leave yet. Complete the route and protect the injured soldier.");
            return;
        }

        if (!IsSoldierAtEvacCar())
        {
            ShowMission("Mission: Bring the injured soldier to the evacuation vehicle.");
            return;
        }

        CompleteMission();
    }

    private bool IsSoldierAtEvacCar()
    {
        if (injuredSoldierFollower == null)
        {
            injuredSoldierFollower = FindFirstObjectByType<InjuredSoldierFollower>();
        }

        if (injuredSoldierFollower == null)
        {
            return false;
        }

        Vector3 soldierPosition = injuredSoldierFollower.transform.position;
        return soldierPosition.x >= soldierEvacLineX && soldierPosition.z <= soldierEvacLineZ;
    }

    private bool IsPlayerAtEvacArea()
    {
        FindPlayer();

        if (player == null)
        {
            return false;
        }

        Vector3 playerPosition = player.position;
        return playerPosition.x >= soldierEvacLineX && playerPosition.z <= soldierEvacLineZ;
    }

    private void CompleteMission()
    {
        if (missionComplete)
        {
            return;
        }

        missionComplete = true;
        questStage = 11;
        ShowMission("MISSION COMPLETE: The soldier is safe and the outpost route has been secured.");
        GameHUD.Instance.ShowMissionComplete();
    }

    private void StartWave(int waveNumber, int nextStage, string waveCompleteMessage)
    {
        FindPlayer();

        if (player == null)
        {
            ShowMission("Mission warning: Player was not found.");
            return;
        }

        currentWave = waveNumber;
        nextStageAfterWave = nextStage;
        int enemiesThisWave = GetEnemiesPerWaveForDifficulty();
        aliveEnemies = enemiesThisWave;
        defeatedInWave = 0;
        waveActive = true;

        if (enemyWaveObjects != null)
        {
            enemyWaveObjects.SetActive(true);
        }

        for (int i = 0; i < enemiesThisWave; i++)
        {
            Vector3 spawnPosition = GetMediumSpawnPosition(i, enemiesThisWave);
            CreateEnemy("Enemy_Wave_" + waveNumber + "_" + (i + 1), spawnPosition, waveNumber, i);
        }

        ShowMission("Mission: Enemy wave " + waveNumber + "/5 incoming. Defeat " + enemiesThisWave + " soldiers.");
        savedWaveCompleteMessage = waveCompleteMessage;
    }

    private string savedWaveCompleteMessage;

    private void CompleteWave()
    {
        waveActive = false;
        questStage = nextStageAfterWave;
        ShowMission(savedWaveCompleteMessage);
    }

    private Vector3 GetMediumSpawnPosition(int enemyIndex, int enemiesThisWave)
    {
        float angle = ((360f / enemiesThisWave) * enemyIndex) + Random.Range(-25f, 25f);
        float distance = Random.Range(GetSpawnMinDistanceForDifficulty(), GetSpawnMaxDistanceForDifficulty());
        Vector3 direction = Quaternion.Euler(0f, angle, 0f) * Vector3.forward;
        Vector3 spawnPosition = player.position + direction * distance;
        spawnPosition.y = 1f;
        return spawnPosition;
    }

    private void CreateEnemy(string enemyName, Vector3 position, int waveNumber, int enemyIndex)
    {
        GameObject enemy = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        enemy.name = enemyName;
        enemy.transform.position = position;
        enemy.transform.localScale = Vector3.one;

        EnemyType enemyType = GetEnemyType(waveNumber, enemyIndex);
        Material selectedMaterial = GetEnemyMaterial(enemyType);
        Renderer enemyRenderer = enemy.GetComponent<Renderer>();
        Transform enemyVisualRoot = null;

        if (selectedMaterial != null && enemyRenderer != null)
        {
            enemyRenderer.material = selectedMaterial;
        }

        if (enemyVisualPrefab != null)
        {
            if (enemyRenderer != null)
            {
                enemyRenderer.enabled = false;
            }

            GameObject visual = Instantiate(enemyVisualPrefab, enemy.transform);
            visual.name = "EnemyVisual";
            visual.transform.localPosition = new Vector3(0f, -1f, 0f);
            visual.transform.localRotation = Quaternion.identity;
            visual.transform.localScale = Vector3.one;
            enemyVisualRoot = visual.transform;
            DisableVisualColliders(visual);
        }

        EnemyHealth health = enemy.AddComponent<EnemyHealth>();
        health.maxHealth = GetEnemyHealth(enemyType, waveNumber);
        health.questManager = this;

        CapsuleCollider capsuleCollider = enemy.GetComponent<CapsuleCollider>();

        if (capsuleCollider != null)
        {
            Destroy(capsuleCollider);
        }

        UnityEngine.CharacterController enemyController = enemy.AddComponent<UnityEngine.CharacterController>();
        enemyController.height = 2f;
        enemyController.radius = 0.5f;
        enemyController.center = Vector3.zero;

        EnemyAI ai = enemy.AddComponent<EnemyAI>();
        ai.wanderRadius = 2f;
        ai.wanderSpeed = 1f;
        ai.chaseSpeed = GetEnemySpeed(enemyType, waveNumber);
        ai.detectionRange = GetEnemyDetectionRange();
        ai.attackRange = 2f;
        ai.rangedAttackRange = GetEnemyRangedAttackRange();
        ai.attackDamage = GetEnemyDamage(enemyType, waveNumber);
        ai.attackCooldown = GetEnemyAttackCooldown();
        ai.useOutpostGate = false;

        if (player != null)
        {
            ai.player = player;
        }

        if (waveNumber >= 3 && injuredSoldierFollower != null)
        {
            ai.soldier = injuredSoldierFollower.transform;
            ai.canTargetSoldier = true;
        }

        SoldierAnimationDriver animationDriver = enemy.AddComponent<SoldierAnimationDriver>();
        animationDriver.visualRoot = enemyVisualRoot;
        animationDriver.idleClip = soldierIdleClip;
        animationDriver.runClip = soldierRunClip;
        animationDriver.shootClip = soldierShootClip;
    }

    private void EnableSoldierCommands(Transform playerTransform)
    {
        if (injuredSoldierFollower == null)
        {
            injuredSoldierFollower = FindFirstObjectByType<InjuredSoldierFollower>();
        }

        if (injuredSoldierFollower != null)
        {
            injuredSoldierFollower.EnableCommands(playerTransform);
        }
    }

    private void FindPlayer()
    {
        if (player != null)
        {
            return;
        }

        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;
        }
    }

    private void ShowMission(string message)
    {
        Debug.Log(message);
        GameHUD.Instance.SetMissionText(message);
    }

    private EnemyType GetEnemyType(int waveNumber, int enemyIndex)
    {
        if (waveNumber >= 4 && enemyIndex == 0)
        {
            return EnemyType.Brute;
        }

        if (enemyIndex % 2 == 1)
        {
            return EnemyType.Scout;
        }

        return EnemyType.Normal;
    }

    private Material GetEnemyMaterial(EnemyType enemyType)
    {
        if (enemyType == EnemyType.Scout && scoutEnemyMaterial != null)
        {
            return scoutEnemyMaterial;
        }

        if (enemyType == EnemyType.Brute && bruteEnemyMaterial != null)
        {
            return bruteEnemyMaterial;
        }

        return enemyMaterial;
    }

    private int GetEnemyHealth(EnemyType enemyType, int waveNumber)
    {
        int waveBonus = (waveNumber - 1) * 8;
        float difficultyMultiplier = GetEnemyHealthMultiplier();
        int baseHealth;

        if (enemyType == EnemyType.Scout)
        {
            baseHealth = 70 + waveBonus;
            return Mathf.RoundToInt(baseHealth * difficultyMultiplier);
        }

        if (enemyType == EnemyType.Brute)
        {
            baseHealth = 160 + waveBonus;
            return Mathf.RoundToInt(baseHealth * difficultyMultiplier);
        }

        baseHealth = 100 + waveBonus;
        return Mathf.RoundToInt(baseHealth * difficultyMultiplier);
    }

    private float GetEnemySpeed(EnemyType enemyType, int waveNumber)
    {
        float waveBonus = (waveNumber - 1) * 0.12f;
        float difficultyMultiplier = GetEnemySpeedMultiplier();
        float baseSpeed;

        if (enemyType == EnemyType.Scout)
        {
            baseSpeed = 3f + waveBonus;
            return baseSpeed * difficultyMultiplier;
        }

        if (enemyType == EnemyType.Brute)
        {
            baseSpeed = 1.6f + waveBonus;
            return baseSpeed * difficultyMultiplier;
        }

        baseSpeed = 2.2f + waveBonus;
        return baseSpeed * difficultyMultiplier;
    }

    private int GetEnemyDamage(EnemyType enemyType, int waveNumber)
    {
        int difficultyBonus = GetEnemyDamageBonus();

        if (enemyType == EnemyType.Brute)
        {
            return 2 + difficultyBonus;
        }

        return 1 + difficultyBonus;
    }

    private void DisableVisualColliders(GameObject visual)
    {
        Collider[] colliders = visual.GetComponentsInChildren<Collider>();

        foreach (Collider collider in colliders)
        {
            collider.enabled = false;
        }
    }

    private int GetEnemiesPerWaveForDifficulty()
    {
        if (GameMenu.SelectedDifficulty == GameMenu.DifficultyLevel.Beginner)
        {
            return 4;
        }

        if (GameMenu.SelectedDifficulty == GameMenu.DifficultyLevel.Veteran)
        {
            return 10;
        }

        return enemiesPerWave;
    }

    private float GetEnemyHealthMultiplier()
    {
        if (GameMenu.SelectedDifficulty == GameMenu.DifficultyLevel.Beginner)
        {
            return 0.65f;
        }

        if (GameMenu.SelectedDifficulty == GameMenu.DifficultyLevel.Veteran)
        {
            return 2.2f;
        }

        return 1f;
    }

    private float GetEnemySpeedMultiplier()
    {
        if (GameMenu.SelectedDifficulty == GameMenu.DifficultyLevel.Beginner)
        {
            return 0.75f;
        }

        if (GameMenu.SelectedDifficulty == GameMenu.DifficultyLevel.Veteran)
        {
            return 1.75f;
        }

        return 1f;
    }

    private int GetEnemyDamageBonus()
    {
        if (GameMenu.SelectedDifficulty == GameMenu.DifficultyLevel.Beginner)
        {
            return 0;
        }

        if (GameMenu.SelectedDifficulty == GameMenu.DifficultyLevel.Veteran)
        {
            return 4;
        }

        return 0;
    }

    private float GetEnemyAttackCooldown()
    {
        if (GameMenu.SelectedDifficulty == GameMenu.DifficultyLevel.Beginner)
        {
            return 0.75f;
        }

        if (GameMenu.SelectedDifficulty == GameMenu.DifficultyLevel.Veteran)
        {
            return 0.15f;
        }

        return 0.4f;
    }

    private float GetEnemyDetectionRange()
    {
        if (GameMenu.SelectedDifficulty == GameMenu.DifficultyLevel.Beginner)
        {
            return 35f;
        }

        if (GameMenu.SelectedDifficulty == GameMenu.DifficultyLevel.Veteran)
        {
            return 90f;
        }

        return 55f;
    }

    private float GetEnemyRangedAttackRange()
    {
        if (GameMenu.SelectedDifficulty == GameMenu.DifficultyLevel.Beginner)
        {
            return 10f;
        }

        if (GameMenu.SelectedDifficulty == GameMenu.DifficultyLevel.Veteran)
        {
            return 24f;
        }

        return 14f;
    }

    private float GetSpawnMinDistanceForDifficulty()
    {
        if (GameMenu.SelectedDifficulty == GameMenu.DifficultyLevel.Beginner)
        {
            return mediumSpawnMinDistance + 4f;
        }

        if (GameMenu.SelectedDifficulty == GameMenu.DifficultyLevel.Veteran)
        {
            return mediumSpawnMinDistance - 4f;
        }

        return mediumSpawnMinDistance;
    }

    private float GetSpawnMaxDistanceForDifficulty()
    {
        if (GameMenu.SelectedDifficulty == GameMenu.DifficultyLevel.Beginner)
        {
            return mediumSpawnMaxDistance + 6f;
        }

        if (GameMenu.SelectedDifficulty == GameMenu.DifficultyLevel.Veteran)
        {
            return mediumSpawnMaxDistance - 6f;
        }

        return mediumSpawnMaxDistance;
    }

    private enum EnemyType
    {
        Normal,
        Scout,
        Brute
    }
}
