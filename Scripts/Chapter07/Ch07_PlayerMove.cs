// 유니티 게임 공간 설계와 연출 7장
// 기존 캡슐을 키보드로 움직여 추적 카메라의 구도와 반응을 살펴본다.
//
// 사용 순서
// 1. 이 파일을 Assets/ArtDirection/Scripts에 넣는다.
// 2. Hierarchy의 Ch07_Player에 붙이고 Character Controller가 있는지 확인한다.
// 3. Play를 누른 뒤 Game 뷰를 클릭하고 W/S로 전진·후진, A/D로 좌우 회전한다.
//
// Ch07_CameraTarget은 Ch07_Player의 자식이다. 부모가 이동하고 회전하면
// 추적점도 함께 움직이고, Cinemachine 카메라는 그 추적점을 따라간다.

using UnityEngine;

// 프로젝트에서 새 Input System을 사용하도록 설정하면
// 해당 패키지의 Keyboard 클래스를 사용할 수 있도록 네임스페이스를 가져온다.
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

// 이 스크립트를 오브젝트에 붙일 때 필요한 이동·충돌 컴포넌트를 함께 확보한다.
[RequireComponent(typeof(CharacterController))]
public class Ch07_PlayerMove : MonoBehaviour
{
    // Inspector의 Move Speed. W 또는 S를 누르면 1초에 2.4 유닛만큼 이동을 시도한다.
    [SerializeField] private float moveSpeed = 2.4f;

    // Inspector의 Turn Speed. A 또는 D를 누르면 1초에 120도씩 몸의 방향을 돌린다.
    [SerializeField] private float turnSpeed = 120f;

    // 입력으로 계산한 이동량을 적용할 Character Controller를 보관한다.
    private CharacterController controller;

    private void Awake()
    {
        // 실행 초기에 같은 오브젝트의 컴포넌트를 찾아 보관하고 이후 프레임에서 재사용한다.
        controller = GetComponent<CharacterController>();
    }

    private void Update()
    {
        // x에는 좌우 회전, y에는 전진·후진 입력이 들어 있다.
        Vector2 input = ReadKeys();

        // Time.deltaTime은 직전 프레임부터 흐른 시간(초)이다.
        // 초당 속도에 이 값을 곱해 이번 프레임에 적용할 회전각과 이동 거리를 구한다.
        float dt = Time.deltaTime;

        // 세로축인 Y축을 중심으로 회전한다. A는 음수(왼쪽), D는 양수(오른쪽)다.
        transform.Rotate(0f, input.x * turnSpeed * dt, 0f);

        // 방금 돌린 몸의 앞쪽 방향을 기준으로 수평 속도를 계산한다.
        // W는 그 방향으로 전진하고 S는 반대 방향으로 후진한다.
        Vector3 velocity = transform.forward * (input.y * moveSpeed);

        // CharacterController.Move는 중력을 자동으로 적용하지 않는다.
        // 평평한 통로를 걷는 이 실습에서는 일정한 하향 속도를 주고,
        // 바닥 Collider에 닿으면 Character Controller가 아래쪽 이동을 제한한다.
        velocity.y = -2f;

        // Move에는 속도가 아닌 이번 프레임의 이동량을 전달한다.
        // 벽이나 장비에 닿으면 이동할 수 있는 범위까지만 움직인다.
        controller.Move(velocity * dt);
    }

    private static Vector2 ReadKeys()
    {
#if ENABLE_INPUT_SYSTEM
        // 새 Input System에서 현재 키보드를 가져온다.
        // 키보드가 감지되지 않으면 회전과 전진·후진 입력을 모두 0으로 전달한다.
        var keys = Keyboard.current;
        if (keys == null)
        {
            return Vector2.zero;
        }

        // 누른 키는 1, 누르지 않은 키는 0으로 바꾼 뒤 반대쪽 키 값을 뺀다.
        // 예를 들어 D만 누르면 +1, A만 누르면 -1, 둘 다 누르면 0이다.
        float turn = (keys.dKey.isPressed ? 1f : 0f)
                   - (keys.aKey.isPressed ? 1f : 0f);
        float move = (keys.wKey.isPressed ? 1f : 0f)
                   - (keys.sKey.isPressed ? 1f : 0f);
#else
        // 새 Input System이 활성화되지 않은 프로젝트에서는 기존 Input Manager로 읽는다.
        // 키를 읽는 방법만 다르고, 회전과 이동에 쓰는 +1, -1, 0의 의미는 같다.
        float turn = (Input.GetKey(KeyCode.D) ? 1f : 0f)
                   - (Input.GetKey(KeyCode.A) ? 1f : 0f);
        float move = (Input.GetKey(KeyCode.W) ? 1f : 0f)
                   - (Input.GetKey(KeyCode.S) ? 1f : 0f);
#endif

        // 두 값을 Vector2에 담아 Update에 전달한다.
        return new Vector2(turn, move);
    }
}
