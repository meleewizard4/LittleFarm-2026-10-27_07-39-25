using Firebase.Auth;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class HarvestFestivalQuest : MonoBehaviour
{
    [Header("Quest")]
    [SerializeField] private RecycableInventoryManager inventoryManager;
    [SerializeField] private int carrotRequired = 10;
    [SerializeField] private int tomatoRequired = 10;
    [SerializeField] private int cornRequired = 10;

    [Header("UI")]
    [SerializeField] private GameObject QuestPanel;
    [SerializeField] private Text progressText;
    [SerializeField] private Text statusText;
    [SerializeField] private GameObject endingPanel;
    [SerializeField] private string loginSceneName = "Login";

    private bool completed;

    private void Start()
    {
        if (QuestPanel != null)
        {
            QuestPanel.SetActive(false);
        }

        if (endingPanel != null)
        {
            endingPanel.SetActive(false);
        }

        RefreshProgress();
    }

    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.Q))
        {
            ToggleQuestPanel();
        }

        if (!completed)
        {
            RefreshProgress();
        }
    }

    public void SubmitHarvest()
    {
        if (completed)
        {
            return;
        }

        if (inventoryManager == null)
        {
            SetStatus("Chưa gán Inventory Manager.");
            return;
        }

        if (!inventoryManager.IsLoaded)
        {
            SetStatus("Đang tải inventory, vui lòng thử lại.");
            return;
        }

        bool delivered = inventoryManager.TryDeliverCrops(
            carrotRequired,
            tomatoRequired,
            cornRequired);

        if (!delivered)
        {
            SetStatus("Chưa đủ nông sản để giao.");
            return;
        }

        completed = true;

        if (progressText != null)
        {
            progressText.text = "Đã giao đủ nông sản cho Lễ hội Mùa Màng!";
        }

        SetStatus("Chúc mừng! Bạn đã hoàn thành Little Farm.");

        if (QuestPanel != null)
        {
            QuestPanel.SetActive(false);
        }

        if (endingPanel != null)
        {
            endingPanel.SetActive(true);
        }
    }

    private void RefreshProgress()
    {
        if (progressText == null)
        {
            return;
        }

        if (inventoryManager == null || !inventoryManager.IsLoaded)
        {
            progressText.text = "Đang tải nhiệm vụ...";
            return;
        }

        progressText.text =
            "Tiến trình giao hàng" +
            "\n"
            + "Carrot: "
            + inventoryManager.GetCropCount(CropType.Carrot)
            + " / "
            + carrotRequired
            + "\nTomato: "
            + inventoryManager.GetCropCount(CropType.Tomato)
            + " / "
            + tomatoRequired
            + "\nCorn: "
            + inventoryManager.GetCropCount(CropType.Corn)
            + " / "
            + cornRequired;
    }

    private void SetStatus(string message)
    {
        if (statusText != null)
        {
            statusText.text = message;
        }
    }

    public void ToggleQuestPanel()
    {
        if (QuestPanel == null)
        {
            Debug.LogWarning("Chưa gán QuestPanel.");
            return;
        }

        QuestPanel.SetActive(!QuestPanel.activeSelf);

        if (QuestPanel.activeSelf && !completed)
        {
            RefreshProgress();
        }
    }

    public void CloseQuestPanel()
    {
        if (QuestPanel != null)
        {
            QuestPanel.SetActive(false);
        }
    }

    public void ContinuePlaying()
    {
        if (endingPanel != null)
        {
            endingPanel.SetActive(false);
        }
    }

    public void ReturnToLoginMenu()
    {
        if (string.IsNullOrEmpty(loginSceneName))
        {
            Debug.LogError("Hãy nhập tên scene đăng nhập trong Inspector.");
            return;
        }

        FirebaseAuth auth = FirebaseAuth.DefaultInstance;

        if (auth.CurrentUser != null)
        {
            auth.SignOut();
        }

        LoadDataManager.firebaseUser = null;
        SceneManager.LoadScene(loginSceneName);
    }
}

