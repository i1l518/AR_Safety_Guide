using UnityEngine;

public class Billboard : MonoBehaviour
{
    private Transform mainCameraTransform;

    void Start()
    {
        // AR Camera를 찾습니다. Camera.main을 사용하는 것이 가장 일반적입니다.
        if (Camera.main != null)
        {
            mainCameraTransform = Camera.main.transform;
        }
        else
        {
            Debug.LogError("Billboard Script: 메인 카메라를 찾을 수 없습니다! AR Camera에 'MainCamera' 태그가 있는지 확인하세요.");
        }
    }

    // LateUpdate는 카메라의 모든 움직임이 끝난 후에 호출되므로,
    // 카메라를 따라다니는 이런 로직에 가장 적합합니다.
    void LateUpdate()
    {
        if (mainCameraTransform == null) return;

        // --- 여기가 핵심 수정 부분입니다 ---

        // 1. UI의 위치에서 카메라 위치를 뺀 방향 벡터를 구합니다.
        //    이 벡터는 UI에서 카메라를 '등지는' 방향을 가리킵니다.
        Vector3 directionToLook = transform.position - mainCameraTransform.position;

        // 2. Quaternion.LookRotation을 사용하여 해당 방향을 바라보는 회전값을 계산합니다.
        //    UI가 카메라를 등지도록 회전시키면, UI의 '앞면'이 자연스럽게 카메라를 보게 됩니다.
        transform.rotation = Quaternion.LookRotation(directionToLook);
    }
}