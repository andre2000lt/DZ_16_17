using UnityEngine;

public class Controller : MonoBehaviour
{
    [SerializeField] private float _rotateSpeed = 30f;
    [SerializeField] private float _speed = 10f;

    private void Update()
    {
        RotateOnPressHorizontal();

        RunOnPressUp();
    }

    private void RotateOnPressHorizontal()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");

        transform.Rotate(Vector3.up, horizontal * _rotateSpeed * Time.deltaTime);
    }

    private void RunOnPressUp()
    {
        bool isPressedUp = Input.GetKey(KeyCode.UpArrow);

        if (isPressedUp)
            transform.Translate(Vector3.forward * (Time.deltaTime * _speed), Space.Self);
    }
}