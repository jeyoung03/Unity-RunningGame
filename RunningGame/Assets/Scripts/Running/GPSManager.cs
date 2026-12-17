
using System.Collections;
using UnityEngine;
using UnityEngine.Android;

public class GPSManager : MonoBehaviour
{
   public static GPSManager Instance { get; private set; }

    [Header("GPS 설정")]
    [SerializeField] private float updateInterval = 1f; 
    [SerializeField] private float minDistanceFilter = 5f;

    // 현재 GPS 데이터
    public float Latitude { get; private set; }
    public float Longitude { get; private set; }
    public float Speed { get; private set; }  // m/s
    public bool IsRunning { get; private set; }

    // 거리 계산용
    private Vector2 lastPosition;
    private bool hasLastPosition = false;
    public float TotalDistance { get; private set; }  // 미터



    private void Awake()
    {
        // 싱글톤
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    // GPS 시작
    public IEnumerator StartGPS()
    {
        if (!Permission.HasUserAuthorizedPermission(Permission.FineLocation))
        {
            Permission.RequestUserPermission(Permission.FineLocation);
            // 권한 요청 후 바로 GPS 시작하면 실패할 수 있으니,
            // 다음 프레임이나 권한 허용 후 다시 시도하는 게 안전합니다.
            yield break;
        }
        // 위치 서비스 권한 확인
        if (!Input.location.isEnabledByUser)
        {
            Debug.LogWarning("GPS 권한이 없습니다.");
            yield break;
        }

        Input.location.Start(minDistanceFilter, minDistanceFilter);

        // GPS 초기화 대기 (최대 20초)
        int maxWait = 20;
        while (Input.location.status == LocationServiceStatus.Initializing && maxWait > 0)
        {
            yield return new WaitForSeconds(1f);
            maxWait--;
        }

        if (Input.location.status != LocationServiceStatus.Running)
        {
            Debug.LogWarning("GPS 시작 실패");
            yield break;
        }

        IsRunning = true;
        Debug.Log("GPS 시작 성공!");
        StartCoroutine(UpdateGPS());
    }

    // GPS 업데이트 루프
    private IEnumerator UpdateGPS()
    {
        while (IsRunning)
        {
            var data = Input.location.lastData;

            Latitude = data.latitude;
            Longitude = data.longitude;
            Speed = data.horizontalAccuracy;  // 실제 속도는 RunningManager에서 계산

            // 거리 계산
            Vector2 currentPos = new Vector2(data.latitude, data.longitude);

            if (hasLastPosition)
            {
                float distance = CalculateDistance(lastPosition, currentPos);

                // 최소 필터 이상일 때만 거리 추가 (노이즈 제거)
                if (distance > minDistanceFilter)
                {
                    TotalDistance += distance;
                    lastPosition = currentPos;
                }
            }
            else
            {
                lastPosition = currentPos;
                hasLastPosition = true;
            }

            yield return new WaitForSeconds(updateInterval);
        }
    }

    // GPS 정지
    public void StopGPS()
    {
        IsRunning = false;
        Input.location.Stop();
    }

    // 거리 초기화 (런닝 새로 시작할 때)
    public void ResetDistance()
    {
        TotalDistance = 0f;
        hasLastPosition = false;
    }

    // 위경도 → 미터 거리 계산 (Haversine 공식)
    private float CalculateDistance(Vector2 posA, Vector2 posB)
    {
        const float earthRadius = 6371000f;  // 지구 반지름 (미터)

        float dLat = Mathf.Deg2Rad * (posB.x - posA.x);
        float dLon = Mathf.Deg2Rad * (posB.y - posA.y);

        float a = Mathf.Sin(dLat / 2) * Mathf.Sin(dLat / 2) +
                  Mathf.Cos(Mathf.Deg2Rad * posA.x) * Mathf.Cos(Mathf.Deg2Rad * posB.x) *
                  Mathf.Sin(dLon / 2) * Mathf.Sin(dLon / 2);

        float c = 2 * Mathf.Atan2(Mathf.Sqrt(a), Mathf.Sqrt(1 - a));

        return earthRadius * c;
    }
}

