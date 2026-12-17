// 유니티 게임 공간 설계와 연출 7장
// Assets/ArtDirection/Scripts에 넣고 Ch07_Player에 연결한다.
// Play를 누른 뒤 Game 뷰를 클릭하고 조작한다.
// W/S는 전진·후진, A/D는 좌우 이동, Q/E는 좌우 회전이다.
// Ch07_CameraTarget은 Ch07_Player의 자식이므로 이동과 회전을 함께 전달받는다.

using UnityEngine;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

[RequireComponent(typeof(CharacterController))]
public class Ch07_PlayerMove : MonoBehaviour
{
    // 한 방향으로 이동할 때의 초당 유닛 수다.
    [SerializeField] private float moveSpeed = 2.4f;

    // Q 또는 E를 누르고 있을 때 초당 회전하는 각도다.
    [SerializeField] private float turnSpeed = 120f;

    private CharacterController controller;

    private void Awake()
    {
        // 같은 오브젝트에 붙어 있는 이동·충돌 컴포넌트를 가져온다.
        controller = GetComponent<CharacterController>();
    }

    private void Update()
    {
        ReadKeys(out Vector2 moveInput, out float turnInput);
        float dt = Time.deltaTime;

        // Q는 왼쪽, E는 오른쪽으로 Y축을 중심으로 몸을 돌린다.
        // 초당 회전 속도에 프레임 간격을 곱해 이번 프레임의 회전각을 구한다.
        transform.Rotate(0f, turnInput * turnSpeed * dt, 0f);

        // W와 D처럼 두 키를 함께 누르면 대각선으로 이동한다.
        // 입력 벡터의 길이를 최대 1로 제한해 대각선에서도 이동 속도를 맞춘다.
        moveInput = Vector2.ClampMagnitude(moveInput, 1f);

        // 플레이어의 현재 앞쪽과 오른쪽을 기준으로 수평 이동 방향을 구한다.
        // A/D는 x값에만 영향을 주므로 몸의 방향을 유지한 채 옆으로 이동한다.
        Vector3 moveDirection = transform.right * moveInput.x
                              + transform.forward * moveInput.y;
        Vector3 velocity = moveDirection * moveSpeed;

        // 평평한 통로 실습에서는 일정한 하향 속도로 바닥 접촉을 유지한다.
        // Move에는 이번 프레임의 이동량을 전달한다. 바닥과 벽은 이동을 제한한다.
        velocity.y = -2f;
        controller.Move(velocity * dt);
    }

    private static void ReadKeys(out Vector2 moveInput, out float turnInput)
    {
#if ENABLE_INPUT_SYSTEM
        // 새 Input System을 사용하는 프로젝트에서 현재 키보드를 읽는다.
        var keys = Keyboard.current;
        if (keys == null)
        {
            moveInput = Vector2.zero;
            turnInput = 0f;
            return;
        }

        float horizontal = ReadAxis(keys.dKey.isPressed, keys.aKey.isPressed);
        float vertical = ReadAxis(keys.wKey.isPressed, keys.sKey.isPressed);
        turnInput = ReadAxis(keys.eKey.isPressed, keys.qKey.isPressed);
#else
        // 기존 Input Manager를 사용하는 프로젝트에서도 같은 키 배치를 적용한다.
        float horizontal = ReadAxis(Input.GetKey(KeyCode.D), Input.GetKey(KeyCode.A));
        float vertical = ReadAxis(Input.GetKey(KeyCode.W), Input.GetKey(KeyCode.S));
        turnInput = ReadAxis(Input.GetKey(KeyCode.E), Input.GetKey(KeyCode.Q));
#endif

        // x는 좌우 이동, y는 전진·후진 입력이다.
        moveInput = new Vector2(horizontal, vertical);
    }

    private static float ReadAxis(bool positive, bool negative)
    {
        // 양의 방향만 누르면 +1, 음의 방향만 누르면 -1이다.
        // 양쪽을 모두 누르거나 양쪽에서 손을 떼면 두 값의 차이는 0이다.
        return (positive ? 1f : 0f) - (negative ? 1f : 0f);
    }
}
