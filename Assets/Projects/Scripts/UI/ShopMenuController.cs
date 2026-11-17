using UnityEngine;
using UnityEngine.SceneManagement;

public class ShopMenuController : MonoBehaviour
{
    [Header("Scene")]
    [SerializeField] private string mainSceneName = "Main";
    [SerializeField] private string shopSceneName = "Shop";
    [SerializeField] private string startSceneName = "Start";

    [Header("Main")]
    [SerializeField] private CanvasGroup buyablesCG;
    [SerializeField] private CanvasGroup sectionsCG;
    [SerializeField] private GameObject backBtn;

    [Header("Buyables")]
    [SerializeField] private CanvasGroup facilitiesCG;

    [Header("Sections")]
    [SerializeField] private GameObject facilitiesBtn;

    // 초기 생성자
    private void Start()
    {
        facilitiesCG.alpha = 1;
        facilitiesCG.interactable = true;
        facilitiesCG.blocksRaycasts = true;
    }

    // 섹션 그룹 중 건물 탭 버튼을 눌렀을 때 콜백함수
    public void OnClickFacilitiesButton()
    {
        facilitiesCG.alpha = 1;
        facilitiesCG.interactable = true;
        facilitiesCG.blocksRaycasts = true;
    }

    // 뒤로가기 버튼을 눌렀을 때 콜백함수
    public void OnClickBackBtn()
    {
        SceneManager.LoadScene(mainSceneName);
    }

}
