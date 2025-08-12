using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class SafetyInfoCard : MonoBehaviour
{
    [Header("UI 요소 연결")]
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI descriptionText;
    [SerializeField] private Image contentImage; // dangerImage에서 좀 더 범용적인 이름으로 변경
    [SerializeField] private Button previousButton;
    [SerializeField] private Button nextButton;
    [SerializeField] private TextMeshProUGUI pageIndicatorText;

    // 내부 페이지 관리를 위한 변수들
    private PageData[] allPages;
    private int currentPageIndex = 0;

    void Awake()
    {
        // 버튼에 클릭 리스너를 코드로 추가합니다. Inspector에서 수동으로 연결해도 됩니다.
        if (previousButton != null)
        {
            previousButton.onClick.AddListener(GoToPreviousPage);
        }
        if (nextButton != null)
        {
            nextButton.onClick.AddListener(GoToNextPage);
        }
    }

    // QRCodeHandler가 호출할 메인 함수
    public void Setup(SafetyData data)
    {
        // 데이터가 없거나 페이지가 없으면 아무것도 하지 않음
        if (data == null || data.pages.Length == 0)
        {
            Debug.LogError("SafetyData가 비어있거나 페이지가 없습니다.");
            gameObject.SetActive(false); // 카드를 비활성화
            return;
        }

        // 전체 페이지 데이터를 저장하고 첫 페이지로 초기화
        this.allPages = data.pages;
        this.currentPageIndex = 0;

        UpdatePageUI();
    }

    // 이전 페이지로 이동
    public void GoToPreviousPage()
    {
        if (currentPageIndex > 0)
        {
            currentPageIndex--;
            UpdatePageUI();
        }
    }

    // 다음 페이지로 이동
    public void GoToNextPage()
    {
        if (currentPageIndex < allPages.Length - 1)
        {
            currentPageIndex++;
            UpdatePageUI();
        }
    }

    // 현재 페이지 인덱스에 맞춰 UI 내용을 업데이트하는 핵심 함수
    private void UpdatePageUI()
    {
        // 현재 페이지 데이터 가져오기
        PageData currentPage = allPages[currentPageIndex];

        // UI 요소에 내용 채우기
        titleText.text = currentPage.pageTitle;
        descriptionText.text = currentPage.pageDescription;
        contentImage.sprite = currentPage.pageImage;

        // 이미지가 없으면 Image 컴포넌트를 비활성화하여 흰 사각형이 보이지 않게 함
        contentImage.gameObject.SetActive(currentPage.pageImage != null);

        // 페이지 표시기 업데이트 (예: "1 / 3")
        if (pageIndicatorText != null)
        {
            pageIndicatorText.text = $"{currentPageIndex + 1} / {allPages.Length}";
        }

        // 버튼 활성화/비활성화 로직
        // 첫 페이지에서는 '이전' 버튼 비활성화
        previousButton.gameObject.SetActive(currentPageIndex > 0);
        // 마지막 페이지에서는 '다음' 버튼 비활성화
        nextButton.gameObject.SetActive(currentPageIndex < allPages.Length - 1);
        // 페이지가 하나뿐이면 두 버튼 모두 비활성화
        if (allPages.Length <= 1)
        {
            previousButton.gameObject.SetActive(false);
            nextButton.gameObject.SetActive(false);
            if (pageIndicatorText != null) pageIndicatorText.gameObject.SetActive(false);
        }
    }
}