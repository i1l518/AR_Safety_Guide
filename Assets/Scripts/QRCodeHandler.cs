using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems; // TrackingState, TrackableId 등을 사용하기 위해 필요
public class QRCodeHandler : MonoBehaviour
{
    // Inspector에서 할당할 AR Tracked Image Manager
    [SerializeField] private ARTrackedImageManager arTrackedImageManager;
    // Inspector에서 할당할 AR 정보 UI 프리팹
    [SerializeField] private GameObject arInfoUIPrefab;

    // 모든 SafetyData ScriptableObject 에셋들을 담을 배열 (Inspector에서 수동 할당)
    [SerializeField] private SafetyData[] allSafetyDatas;

    // QR 코드 이름과 SafetyData를 매핑할 Dictionary
    private Dictionary<string, SafetyData> safetyDataMap = new Dictionary<string, SafetyData>();

    // 현재 추적 중인 QR 코드와 연결된 AR 정보 UI 인스턴스를 저장할 Dictionary
    // Key: 추적된 이미지의 고유 ID (TrackableId), Value: 생성된 AR 정보 UI 게임 오브젝트
    private Dictionary<TrackableId, GameObject> spawnedSafetyCards = new Dictionary<TrackableId, GameObject>();

    void Awake()
    {
        // SafetyData 에셋들을 Dictionary에 미리 로드하여 빠르게 접근할 수 있도록 합니다.
        if (allSafetyDatas != null)
        {
            foreach (SafetyData data in allSafetyDatas)
            {
                if (data == null)
                {
                    Debug.LogWarning("allSafetyDatas 배열에 비어있는(null) 요소가 있습니다.");
                    continue;
                }

                if (!string.IsNullOrEmpty(data.qrCodeName) && !safetyDataMap.ContainsKey(data.qrCodeName))
                {
                    safetyDataMap.Add(data.qrCodeName, data);
                    Debug.Log($"Loaded SafetyData: {data.qrCodeName}");
                }
                else if (string.IsNullOrEmpty(data.qrCodeName))
                {
                    Debug.LogWarning("SafetyData 에셋 중 'QR Code Name'이 비어있는 것이 있습니다. 확인해주세요.", data);
                }
                else if (safetyDataMap.ContainsKey(data.qrCodeName))
                {
                    Debug.LogWarning($"SafetyData 에셋 중 중복된 'QR Code Name'이 있습니다: {data.qrCodeName}. 첫 번째 데이터가 사용됩니다.", data);
                }
            }
        }
        else
        {
            Debug.LogError("allSafetyDatas 배열이 비어있습니다. Inspector에서 SafetyData 에셋들을 할당해주세요.");
        }
    }

    void OnEnable()
    {
        // AR Tracked Image Manager의 'trackedImagesChanged' 이벤트 구독
        if (arTrackedImageManager != null)
        {
            arTrackedImageManager.trackedImagesChanged += OnTrackedImagesChanged;
        }
        else
        {
            Debug.LogError("AR Tracked Image Manager가 할당되지 않았습니다. Inspector에서 할당해주세요.");
        }
    }

    void OnDisable()
    {
        // 앱이 비활성화되거나 오브젝트가 파괴될 때 이벤트 구독 해제
        if (arTrackedImageManager != null)
        {
            arTrackedImageManager.trackedImagesChanged -= OnTrackedImagesChanged;
        }
    }

    // 추적된 이미지 변경 이벤트 핸들러
    void OnTrackedImagesChanged(ARTrackedImagesChangedEventArgs eventArgs)
    {
        // 1. 새로 추가된 이미지 처리
        foreach (var trackedImage in eventArgs.added)
        {
            HandleAddedImage(trackedImage);
        }

        // 2. 업데이트된 이미지 처리
        foreach (var trackedImage in eventArgs.updated)
        {
            HandleUpdatedImage(trackedImage);
        }

        // 3. 제거된 이미지 처리
        foreach (var trackedImage in eventArgs.removed)
        {
            HandleRemovedImage(trackedImage);
        }
    }

    private void HandleAddedImage(ARTrackedImage trackedImage)
    {
        Debug.Log($"새로운 이미지 추가됨: {trackedImage.referenceImage.name}");

        // Reference Image Library에 등록된 이미지의 이름을 사용하여 SafetyData를 찾습니다.
        if (safetyDataMap.TryGetValue(trackedImage.referenceImage.name, out SafetyData data))
        {
            // AR 정보 UI 프리팹 인스턴스화
            GameObject safetyCardInstance = Instantiate(arInfoUIPrefab, trackedImage.transform);

            // 위치와 회전을 부모(trackedImage) 기준으로 초기화합니다.
            // Instantiate의 두 번째 인자로 부모를 지정하면 자동으로 자식이 되므로 SetParent는 필요 없습니다.
            safetyCardInstance.transform.localPosition = Vector3.zero;
            safetyCardInstance.transform.localRotation = Quaternion.identity;

            // SafetyInfoCard 스크립트를 찾아 데이터 설정
            SafetyInfoCard infoCard = safetyCardInstance.GetComponent<SafetyInfoCard>();
            if (infoCard != null)
            {
                infoCard.Setup(data);
                Debug.Log($"Safety Card 생성 및 데이터 설정 완료: {trackedImage.referenceImage.name}");
            }
            else
            {
                Debug.LogError("생성된 AR 정보 UI 프리팹에 SafetyInfoCard 컴포넌트가 없습니다.", safetyCardInstance);
            }

            // 추적된 이미지의 고유 ID와 생성된 UI 인스턴스를 Dictionary에 저장
            spawnedSafetyCards.Add(trackedImage.trackableId, safetyCardInstance);

            // 처음 인식 시 UI를 활성화 상태로 만듭니다.
            safetyCardInstance.SetActive(true);
        }
        else
        {
            Debug.LogWarning($"'{trackedImage.referenceImage.name}'에 해당하는 SafetyData를 찾을 수 없습니다.");
        }
    }

    private void HandleUpdatedImage(ARTrackedImage trackedImage)
    {
        // 추적 상태에 따라 UI의 활성화/비활성화를 제어합니다.
        if (spawnedSafetyCards.TryGetValue(trackedImage.trackableId, out GameObject safetyCardInstance))
        {
            // 추적 중일 때만 활성화하고, 제한적이거나 추적되지 않을 때는 비활성화합니다.
            bool isTracking = trackedImage.trackingState == TrackingState.Tracking;
            safetyCardInstance.SetActive(isTracking);

            if (isTracking)
            {
                // 위치는 부모인 trackedImage에 의해 자동으로 업데이트됩니다.
                // 특별한 로직이 필요하다면 여기에 추가합니다.
            }
        }
    }

    private void HandleRemovedImage(ARTrackedImage trackedImage)
    {
        Debug.Log($"이미지 제거됨: {trackedImage.referenceImage.name}");

        // 추적을 잃어버린 이미지에 연결된 UI 오브젝트를 파괴합니다.
        if (spawnedSafetyCards.TryGetValue(trackedImage.trackableId, out GameObject safetyCardInstance))
        {
            Destroy(safetyCardInstance);
            spawnedSafetyCards.Remove(trackedImage.trackableId);
            Debug.Log($"Safety Card 파괴 완료: {trackedImage.referenceImage.name}");
        }
    }
}