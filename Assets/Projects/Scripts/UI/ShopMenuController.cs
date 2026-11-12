using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class ShopMenuController : MonoBehaviour
{
    [Header("Scene")]
    [SerializeField] private string mainSceneName = "Main";
    [SerializeField] private string shopSceneName = "Shop";
    [SerializeField] private string startSceneName = "Start";

    [Header("Main")]
    [SerializeField] private CanvasGroup buyablesCG;
    [SerializeField] private CanvasGroup sectionsCG;

    [Header("Buyables")]
    [SerializeField] private CanvasGroup facilitiesCG;
    [SerializeField] private CanvasGroup themesCG;

    [Header("Facilities")]
    [SerializeField] private GameObject upTentButton;
    [SerializeField] private GameObject upMerryButton;
    [SerializeField] private GameObject upTicketButton;

    [Header("Themes")]
    [SerializeField] private GameObject changeBGButton;
    [SerializeField] private GameObject changeIconButton;
    [SerializeField] private GameObject changeFacButton;

    [Header("Sections")]
    [SerializeField] private GameObject facilitiesButton;
    [SerializeField] private GameObject themesButton;

    // 초기 생성자
    private void Start()
    {
        facilitiesCG.alpha = 1;
        facilitiesCG.interactable = true;
        facilitiesCG.blocksRaycasts = true;

        themesCG.alpha = 0;
        themesCG.interactable = false;
        themesCG.blocksRaycasts = false;
    }

    // 구매 그룹 중 텐트 업그레이드 탭 버튼을 눌렀을 때 콜백함수
    public void OnClickUpTentButton()
    {

    }

    // 구매 그룹 중 회전목마 업그레이드 탭 버튼을 눌렀을 때 콜백함수
    public void OnClickUpMerryButton()
    {

    }

    // 구매 그룹 중 매표소 업그레이드 탭 버튼을 눌렀을 때 콜백함수
    public void OnClickUpTicketButton()
    {

    }

    // 테마 그룹 중 배경화면 변경 탭 버튼을 눌렀을 때 콜백함수
    public void OnClickChangeBGButton()
    {

    }

    // 테마 그룹 중 아이콘 변경 탭 버튼을 눌렀을 때 콜백함수
    public void OnClickChangeIconButton()
    {

    }

    // 테마 그룹 중 건물 변경 탭 버튼을 눌렀을 때 콜백함수
    public void OnClickChangeFacButton()
    {

    }

    // 섹션 그룹 중 건물 탭 버튼을 눌렀을 때 콜백함수
    public void OnClickFacilitiesButton()
    {
        facilitiesCG.alpha = 1;
        facilitiesCG.interactable = true;
        facilitiesCG.blocksRaycasts = true;

        themesCG.alpha = 0;
        themesCG.interactable = false;
        themesCG.blocksRaycasts = false;
    }

    // 섹션 그룹 중 테마 탭 버튼을 눌렀을 때 콜백함수
    public void OnClickThemesButton()
    {
        facilitiesCG.alpha = 0;
        facilitiesCG.interactable = false;
        facilitiesCG.blocksRaycasts = false;

        themesCG.alpha = 1;
        themesCG.interactable = true;
        themesCG.blocksRaycasts = true;
    }
}
