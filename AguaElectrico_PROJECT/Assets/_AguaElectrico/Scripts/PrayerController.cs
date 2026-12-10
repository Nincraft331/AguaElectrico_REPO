using UnityEngine;
using UnityEngine.InputSystem;

public class PrayerController : MonoBehaviour
{
    [Header("Movemnt")]
    public float speed = 6;

    Rigidbody2D playerRB; //Ref al rigybody2d del payer
    Vector2 moveImput; //Ref a los valores de pulsacion de teclas en movimiento
    private void Awake()
    {
        //Awake: metodo de inicialisacion antes del start, antes de que arranque el juego
        //GetComponent: accion que permite rellenar una variable con su referencia (autoreferencial)
        playerRB = GetComponent<Rigidbody2D>();
    }

    void Start()
    {

    }


    void Update()
    {

    }

    private void FixedUpdate()
    {
        Movement();
    }

    void Movement()
    {
        playerRB.linearVelocity = new Vector2(moveImput.x * speed, moveImput.y * speed);
    }
        


    public void OnMove(InputAction.CallbackContext context)
    {
        moveImput = context.ReadValue<Vector2>();
    }
}
