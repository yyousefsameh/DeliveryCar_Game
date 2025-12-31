using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;


public class Driver : MonoBehaviour
{
    [SerializeField] float currentSpeed = 5f;
    [SerializeField] float regularSpeed = 5f;
    [SerializeField] float boostSpeed = 10f;
    [SerializeField] float steerSpeed = 200f;

    [SerializeField] TMP_Text BoostText;

    void Start()
    {
        BoostText.gameObject.SetActive(false);
    }


    void Update()
    {
        int moveDirection = 0;
        int SteerDirection = 0;

        if (Keyboard.current.wKey.isPressed)
        {
            moveDirection = 1;
        }
        else if (Keyboard.current.sKey.isPressed)
        {
            moveDirection = -1;
        }

        if (Keyboard.current.aKey.isPressed)
        {
            SteerDirection = 1;
        }
        else if (Keyboard.current.dKey.isPressed)
        {
            SteerDirection = -1;
        }
        float moveAmount = moveDirection * currentSpeed * Time.deltaTime;
        float steerAmount = SteerDirection * steerSpeed * Time.deltaTime;

        transform.Translate(0, moveAmount, 0);
        transform.Rotate(0, 0, steerAmount);

    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("WorldCollision"))
        {
            BoostText.gameObject.SetActive(false);
            currentSpeed = regularSpeed;
            Debug.Log("Collision");
        }
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Boost"))
        {
            currentSpeed = boostSpeed;
            BoostText.gameObject.SetActive(true);
            Destroy(collision.gameObject);
        }
    }




}
