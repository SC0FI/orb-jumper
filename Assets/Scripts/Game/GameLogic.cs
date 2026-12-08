using System;
using System.Collections;
using System.Text.RegularExpressions;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameLogic : MonoBehaviour
{
    public enum GoalType
    {
        [InspectorName("Coin Goal")]
        Coin,
        [InspectorName("Location Goal")]
        Location
    }
    [SerializeField] private GoalType goal = GoalType.Coin;
    [SerializeField] private GameObject goalLocation;

    public bool gameActive = true;


    [HideInInspector]
    public int coins = 0;
    [HideInInspector]
    public int totalCoinsInLevel;
    bool won = false;
    [SerializeField]
    private TextMeshProUGUI coinsText;
    [SerializeField]
    private TextMeshProUGUI winText;
    [SerializeField]
    private GameObject endMenu;
    [SerializeField]
    private Button endButton;
    [SerializeField]
    private Button restartButton;
    [SerializeField]
    private EnemyMovement enemyMovement;
    [SerializeField]
    private PlayerController playerController;

    private bool paused = false;

    [SerializeField]
    private GameObject pauseMenu;

    private RectTransform worldspace;
    [SerializeField]
    private PlayerAbilityManager abilityManager;

    [SerializeField]
    private TextMeshProUGUI infoText;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    /*
    FIX ME
    FIX ME
    FIX ME
    */
    void Start()
    {
        totalCoinsInLevel = GameObject.FindGameObjectsWithTag("Pickup").Length;
        SetCountText();
        //winText.gameObject.SetActive(false);
        //endButton.gameObject.SetActive(false);
        endMenu.SetActive(false);
        if (goal == GoalType.Location)
        {
            worldspace = goalLocation.GetComponentInChildren<RectTransform>();
            setInfoText("Reach the end!");
        }
        else
        {
            setInfoText("Collect all coins!");
        }
        if (!abilityManager.canPlayerDash())
        {
            GameObject[] dash = GameObject.FindGameObjectsWithTag("Dash");

            for (int i = 0; i < dash.Length; i++)
            {
                dash[i].SetActive(false);
            }
        }


        String skinName = PlayerPrefs.GetString("skin");

        Material skinMaterial = Resources.Load<Material>($"Mats/Playerskins/{skinName}");

        if (skinMaterial == null)
        {
            Debug.LogError($"Could not find material for skin '{skinName}'.");
            return;
        }

        playerController.GetComponentInChildren<Renderer>().sharedMaterial = skinMaterial;
    }

    // Update is called once per frame
    void Update()
    {
        if (goal == GoalType.Location)
        {
            worldspace.LookAt(Camera.main.transform);
        }
    }

    public void AddCoin()
    {
        coins += 1;
        if (coins == totalCoinsInLevel && won == false && goal == GoalType.Coin      /*coins == 4 && won == false*/)
        {
            EndGame("Win");
        }
    }

    public void CheckLocationGoal(GameObject enteredObject)
    {
        if (goal == GoalType.Location && enteredObject == goalLocation && !won)
        {
            won = true;
            EndGame("Win");
        }
    }

    public void SetCountText()
    {
        coinsText.text = "Coins: " + coins.ToString() + " / " +  totalCoinsInLevel;
    }

    public void EndGame(String End)
    {
        if (End == "Lose")
        {
            winText.GetComponent<TextMeshProUGUI>().text = "You Lose";
        } else
        {
            if (int.TryParse(Regex.Match(SceneManager.GetActiveScene().name, @"\d+").Value, out int levelNumber))
            {
                PlayerPrefs.SetInt("level", levelNumber);
            }
            int totalCoins = PlayerPrefs.GetInt("coins");
            PlayerPrefs.SetInt("coins", totalCoins + coins);
            PlayerPrefs.Save();
        }
        gameActive = false;
        playerController.gameObject.GetComponent<Rigidbody>().constraints = RigidbodyConstraints.FreezePosition;
        endMenu.SetActive(true);
        foreach (GameObject enemy in GameObject.FindGameObjectsWithTag("Enemy"))
        {
            Destroy(enemy);
        }
        
       

    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    

    public void Pause()
    {
        if (gameActive) { 
            if (paused) {
                //UNPAUSE
                enemyMovement.Pause(false);
                playerController.Pause(false);
                pauseMenu.gameObject.SetActive(false);
                paused = false;
            } else
            {
                //PAUSE
                enemyMovement.Pause(true);
                playerController.Pause(true);
                pauseMenu.gameObject.SetActive(true);
                paused = true;
            }
        } else
        {
            print("Cant Pause! Game is over!");
        }
    }

    public void Exit()
    {
        SceneManager.LoadScene("MainMenu");
    }

    private Coroutine infoTextRoutine;

    private void setInfoText(string text)
    {
        if (infoTextRoutine != null)
            StopCoroutine(infoTextRoutine);

        infoText.text = text;
        infoText.alpha = 1f;
        infoText.gameObject.SetActive(true);

        infoTextRoutine = StartCoroutine(FadeInfoText());
    }

    private IEnumerator FadeInfoText()
    {
        yield return new WaitForSecondsRealtime(5f);

        const float fadeDuration = 1f;
        float fadeStart = Time.unscaledTime;

        while (infoText.alpha > 0f)
        {
            float progress = (Time.unscaledTime - fadeStart) / fadeDuration;
            infoText.alpha = 1f - Mathf.Clamp01(progress);
            yield return null;
        }

        infoText.gameObject.SetActive(false);
        infoTextRoutine = null;
    }
}



//thing to make selecting goal in editor easier
#if UNITY_EDITOR
[UnityEditor.CustomEditor(typeof(GameLogic))]
public class GameLogicEditor : UnityEditor.Editor
{
    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        DrawPropertiesExcluding(serializedObject, "goal", "goalLocation");

        var goal = serializedObject.FindProperty("goal");
        UnityEditor.EditorGUILayout.PropertyField(goal);

        if (goal.enumValueIndex == (int)GameLogic.GoalType.Location)
        {
            var location = serializedObject.FindProperty("goalLocation");
            UnityEditor.EditorGUILayout.PropertyField(location);
        }

        serializedObject.ApplyModifiedProperties();
    }
}
#endif