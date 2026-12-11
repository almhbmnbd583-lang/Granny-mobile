using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class MobilePlayerController : MonoBehaviour
{
    public float moveSpeed = 3.2f;
    public float lookSpeed = 0.12f;
    public Transform cameraPivot;
    CharacterController controller;
    Vector2 lastLook;
    int lookFinger = -1;

    void Awake() { controller = GetComponent<CharacterController>(); }

    void Update()
    {
        Vector2 move = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch t = Input.GetTouch(i);
            if (t.position.x < Screen.width * 0.5f)
            {
                move = new Vector2(
                    Mathf.Clamp((t.position.x - Screen.width * 0.25f) / (Screen.width * 0.18f), -1, 1),
                    Mathf.Clamp((t.position.y - Screen.height * 0.5f) / (Screen.height * 0.22f), -1, 1));
            }
            else if (t.phase == TouchPhase.Began)
            {
                lookFinger = t.fingerId; lastLook = t.position;
            }
            else if (t.fingerId == lookFinger)
            {
                Vector2 delta = t.position - lastLook;
                transform.Rotate(0, delta.x * lookSpeed, 0);
                if (cameraPivot != null)
                {
                    Vector3 e = cameraPivot.localEulerAngles;
                    float pitch = e.x > 180 ? e.x - 360 : e.x;
                    pitch = Mathf.Clamp(pitch - delta.y * lookSpeed, -65, 65);
                    cameraPivot.localEulerAngles = new Vector3(pitch, 0, 0);
                }
                lastLook = t.position;
                if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled) lookFinger = -1;
            }
        }
        Vector3 dir = transform.right * move.x + transform.forward * move.y;
        if (dir.sqrMagnitude > 1) dir.Normalize();
        if (controller.isGrounded && controller.velocity.y < 0)
            controller.Move(Vector3.down * 0.5f * Time.deltaTime);
        controller.Move((dir * moveSpeed + Vector3.up * -9.81f) * Time.deltaTime);
    }
}