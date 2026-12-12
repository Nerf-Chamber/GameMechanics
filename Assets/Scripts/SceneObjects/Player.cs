using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour, InputSystem_Actions.IPlayerActions
{
    [SerializeField] private Grenade grenadePrefab;
    [SerializeField] private Transform grenadeParent;

    private InputSystem_Actions inputActions;

    private Pool<Grenade> pool;

    private void Awake()
    {
        inputActions = new InputSystem_Actions();
        inputActions.Player.SetCallbacks(this);

        pool = new Pool<Grenade>(grenadePrefab, grenadeParent);
    }

    private void OnEnable() => inputActions.Enable();
    private void OnDisable() => inputActions.Disable();

    public void OnClick(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Vector3 clickPoint = Camera.main.ScreenToWorldPoint(context.ReadValue<Vector2>());
            clickPoint.z = 0f;

            Grenade grenade = pool.Get(clickPoint, Quaternion.identity);
            grenade.SetPool(pool);
        }
    }
}