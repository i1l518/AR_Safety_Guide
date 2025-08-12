using UnityEngine;

// System.Serializable 어트리뷰트를 추가해야 Inspector 뷰에서 보이고 편집할 수 있습니다.
[System.Serializable]
public class PageData
{
    public string pageTitle;
    [TextArea(3, 10)]
    public string pageDescription;
    public Sprite pageImage;
}


[CreateAssetMenu(fileName = "NewSafetyData", menuName = "Safety/Safety Data")]
public class SafetyData : ScriptableObject
{
    [Header("QR Code_Info")]
    [Tooltip("The name of the QR code image to be linked to this safety information. (Must match the name in the Reference Image Library.)")]
    public string qrCodeName;

    [Header("Safety information per page")]
    // 기존의 title, description, dangerImage 대신 아래의 배열을 사용합니다.
    public PageData[] pages;
}