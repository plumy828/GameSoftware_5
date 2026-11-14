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

    [Header("Facilities")]
    [SerializeField] private GameObject upMerryBtn;
    [SerializeField] private GameObject upPopcornBtn;
    [SerializeField] private GameObject upSweetBtn;
    [SerializeField] private GameObject upTaroBtn;
    [SerializeField] private GameObject upTicketBtn;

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

    // 구매 그룹 중 회전목마 업그레이드 탭 버튼을 눌렀을 때 콜백함수
    public void OnClickUpMerryBtn()
    {

    }

    // 구매 그룹 중 팝콘기계 업그레이드 탭 버튼을 눌렀을 때 콜백함수
    public void OnClickUpPopcornBtn()
    {

    }

    // 구매 그룹 중 사탕가게 업그레이드 탭 버튼을 눌렀을 때 콜백함수
    public void OnClickUpSweetBtn()
    {

    }

    // 구매 그룹 중 타로점 업그레이드 탭 버튼을 눌렀을 때 콜백함수
    public void OnClickUpTaroBtn()
    {

    }

    // 구매 그룹 중 매표소 업그레이드 탭 버튼을 눌렀을 때 콜백함수
    public void OnClickUpTicketBtn()
    {

    }

}
