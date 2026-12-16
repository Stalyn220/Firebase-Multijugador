using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class JugadorRed : NetworkBehaviour
{
    [SerializeField] public Animator animator;
    [SerializeField] private float velocidad = 5f;
    [SerializeField] private float suavizado = 10f;

    public readonly NetworkVariable<int> Puntos = new NetworkVariable<int>(
        0,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server);

    private CharacterController controller;
    private float entradaX;
    private float entradaY;

    public void RegistrarCristalRecolectado(int identificador)
    {
        if (!IsServer || !IsSpawned)
        {
            return;
        }

        Puntos.Value++;
        MarcarCristalRecogidoRpc(identificador);
    }

    public override void OnNetworkSpawn()
    {
        controller = GetComponent<CharacterController>();
        if (controller != null)
        {
            controller.enabled = IsOwner;
        }

        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }
    }

    private void Update()
    {
        if (!IsSpawned || !IsOwner)
        {
            return;
        }

        Vector2 entrada = Vector2.zero;
        if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) entrada.y += 1f;
            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) entrada.y -= 1f;
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) entrada.x -= 1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) entrada.x += 1f;
        }

        entrada = Vector2.ClampMagnitude(entrada, 1f);
        Vector3 direccion = new Vector3(entrada.x, 0f, entrada.y);

        if (controller != null && controller.enabled)
        {
            controller.Move(direccion * velocidad * Time.deltaTime);
        }
        else
        {
            transform.position += direccion * velocidad * Time.deltaTime;
        }

        if (direccion != Vector3.zero)
        {
            transform.forward = Vector3.Lerp(transform.forward, direccion, Time.deltaTime * 10f);
        }

        entradaX = Mathf.Lerp(entradaX, entrada.x, Time.deltaTime * suavizado);
        entradaY = Mathf.Lerp(entradaY, entrada.y, Time.deltaTime * suavizado);

        if (animator != null)
        {
            animator.SetFloat("xVal", entradaX);
            animator.SetFloat("yVal", entradaY);
        }
    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)]
    public void SumarPuntoRpc()
    {
        Puntos.Value++;
    }

    [Rpc(SendTo.ClientsAndHost)]
    private void MarcarCristalRecogidoRpc(int identificador)
    {
        CristalRed[] cristales = FindObjectsByType<CristalRed>();
        foreach (CristalRed cristal in cristales)
        {
            if (cristal.Identificador == identificador)
            {
                cristal.RecogerLocalmente();
                return;
            }
        }
    }
}
