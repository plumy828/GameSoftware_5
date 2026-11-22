using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[RequireComponent(typeof(BuildingController))]
public class ShopMenuController : MonoBehaviour
{
    // 구매 그룹 연동 필드
    [Header("Groups")]
    [SerializeField] private CanvasGroup buyablesCG;
    [SerializeField] private CanvasGroup sectionsCG;
    [SerializeField] private CanvasGroup facilitiesCG;

    // 메인 UI 연동 필드
    [Header("Main UI")]
    [SerializeField] private Button facilitiesBtn;
    [SerializeField] private Button backBtn;

    // 건물 구매 연동 필드
    [Header("Facilities")]
    [SerializeField] private Button upBalloonBtn;
    [SerializeField] private Button upMerryBtn;
    [SerializeField] private Button upPopcornBtn;
    [SerializeField] private Button upSweetBtn;
    [SerializeField] private Button upTaroBtn;
    [SerializeField] private Button upTicketBtn;

    // 추가 컨트롤러 연동
    private BuildingController buildingController;

    // 장면 이름 필드
    private const string mainSceneName = "Main";
    private const string shopSceneName = "Shop";
    private const string startSceneName = "Start";

    // 건물 이름 필드
    private const string balloonName = "balloon";
    private const string merryName = "merry";
    private const string popcornName = "popcorn";
    private const string sweetName = "sweet";
    private const string taroName = "taro";
    private const string ticketName = "ticket";
    private const string carpetName = "carpet";

    // 스크립트 연동
    private void Awake()
    {
        buildingController = GetComponent<BuildingController>();
        RefreshScene();
    }

    // 건물 유효성 검사
    private void RefreshScene()
    {
        var data = GameDataManager.Instance.CurrentData;

        upBalloonBtn.interactable = !data.HasBuilding(balloonName);
        upMerryBtn.interactable = !data.HasBuilding(merryName);
        upPopcornBtn.interactable = !data.HasBuilding(popcornName);
        upSweetBtn.interactable = !data.HasBuilding(sweetName);
        upTaroBtn.interactable = !data.HasBuilding(taroName);
        upTicketBtn.interactable = !data.HasBuilding(ticketName);

        bool isCarpetNeeded = (data.HasBuilding(balloonName) && data.HasBuilding(merryName) && data.HasBuilding(popcornName) &&
            data.HasBuilding(sweetName) && data.HasBuilding(taroName) && data.HasBuilding(ticketName)) ? true : false;

        if (isCarpetNeeded && !data.HasBuilding(carpetName))
            buildingController.SetBuildingOwned(carpetName, true);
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

    // 구매 그룹 중 풍선가게 업그레이드 탭 버튼을 눌렀을 때 콜백함수
    public void OnClickUpBalloonBtn()
    {
        buildingController.SetBuildingOwned(balloonName, true);
        RefreshScene();
    }

    // 구매 그룹 중 회전목마 업그레이드 탭 버튼을 눌렀을 때 콜백함수
    public void OnClickUpMerryBtn()
    {
        buildingController.SetBuildingOwned(merryName, true);
        RefreshScene();
    }

    // 구매 그룹 중 팝콘기계 업그레이드 탭 버튼을 눌렀을 때 콜백함수
    public void OnClickUpPopcornBtn()
    {
        buildingController.SetBuildingOwned(popcornName, true);
        RefreshScene();
    }

    // 구매 그룹 중 사탕가게 업그레이드 탭 버튼을 눌렀을 때 콜백함수
    public void OnClickUpSweetBtn()
    {
        buildingController.SetBuildingOwned(sweetName, true);
        RefreshScene();
    }

    // 구매 그룹 중 타로점 업그레이드 탭 버튼을 눌렀을 때 콜백함수
    public void OnClickUpTaroBtn()
    {
        buildingController.SetBuildingOwned(taroName, true);
        RefreshScene();
    }

    // 구매 그룹 중 매표소 업그레이드 탭 버튼을 눌렀을 때 콜백함수
    public void OnClickUpTicketBtn()
    {
        buildingController.SetBuildingOwned(ticketName, true);
        RefreshScene();
    }
}
