using UnityEngine;
using UnityEngine.UI;

public class PetController : MonoBehaviour
{
    [Header("펫 데이터")]
    public PetData petData;
    public int level = 1;

    [Header("이동 설정")]
    [SerializeField] private float moveSpeed = 100f;
    [SerializeField] private float directionChangeInterval = 3f;

    private Vector2 moveDirection;
    private float directionTimer;
    private RectTransform rectTransform;
    private Image petImage;

    // 화면 경계
    private float minX, maxX, minY, maxY;

    private void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        petImage = GetComponent<Image>();

        // 화면 경계 설정
        minX = -480f;
        maxX = 480f;
        minY = -900f;
        maxY = 900f;

        // 랜덤 시작 방향
        ChangeDirection();

        // 이미지 설정
        UpdateSprite();
    }

    private void Update()
    {
        // 이동
        rectTransform.anchoredPosition += moveDirection * moveSpeed * Time.deltaTime;

        // 방향 전환 타이머
        directionTimer += Time.deltaTime;
        if (directionTimer >= directionChangeInterval)
        {
            ChangeDirection();
        }

        // 경계 체크
        CheckBounds();
    }

    // 랜덤 방향 전환
    private void ChangeDirection()
    {
        float randomAngle = Random.Range(0f, 360f);
        moveDirection = new Vector2(
            Mathf.Cos(randomAngle),
            Mathf.Sin(randomAngle)
        ).normalized;

        directionTimer = 0f;

        // 좌우 반전
        if (moveDirection.x < 0)
            rectTransform.localScale = new Vector3(-1, 1, 1);
        else
            rectTransform.localScale = new Vector3(1, 1, 1);
    }

    // 경계 체크
    private void CheckBounds()
    {
        Vector2 pos = rectTransform.anchoredPosition;
        bool bounced = false;

        if (pos.x <= minX || pos.x >= maxX)
        {
            moveDirection.x *= -1;
            bounced = true;
        }
        if (pos.y <= minY || pos.y >= maxY)
        {
            moveDirection.y *= -1;
            bounced = true;
        }

        if (bounced)
        {
            // 경계 안으로 클램프
            pos.x = Mathf.Clamp(pos.x, minX, maxX);
            pos.y = Mathf.Clamp(pos.y, minY, maxY);
            rectTransform.anchoredPosition = pos;
        }
    }

    // 레벨에 맞는 스프라이트 업데이트
    public void UpdateSprite()
    {
        if (petData == null) return;
        Sprite sprite = petData.GetSprite(level);
        if (sprite != null && petImage != null)
            petImage.sprite = sprite;
    }
}