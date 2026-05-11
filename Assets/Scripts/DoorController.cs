using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

public class DoorController : MonoBehaviour
{
    [Header("Puerta")]
    public float distanciaInteraccion = 3f;
    public KeyCode teclaInteraccion = KeyCode.E;
    public float desplazamientoX = 2f;
    public float velocidadApertura = 3f;

    [Header("Timeline")]
    public PlayableDirector timeline;
    public GameObject virtualCameraTimeline;

    [Header("Referencias del jugador")]
    public InputManager inputManager; // <-- CAMBIA ESTO, ya no es PlayerMotor/PlayerLook

    private Vector3 posicionCerrada;
    private Vector3 posicionAbierta;
    private Transform jugador;
    private bool estaAbierta = false;
    private bool jugadorCerca = false;
    private bool timelineYaReproducido = false;

    void Start()
    {
        jugador = GameObject.FindGameObjectWithTag("Player").transform;

        posicionCerrada = transform.position;
        posicionAbierta = posicionCerrada + new Vector3(desplazamientoX, 0f, 0f);

        if (virtualCameraTimeline != null)
            virtualCameraTimeline.SetActive(false);

        if (timeline != null)
            timeline.stopped += OnTimelineTerminado;
    }

    void Update()
    {
        if (timeline != null && timeline.state == PlayState.Playing)
            return;

        float distancia = Vector3.Distance(transform.position, jugador.position);
        jugadorCerca = distancia <= distanciaInteraccion;

        if (jugadorCerca && Input.GetKeyDown(teclaInteraccion) && !timelineYaReproducido)
            AbrirPuertaYReproducirTimeline();

        Vector3 destino = estaAbierta ? posicionAbierta : posicionCerrada;
        transform.position = Vector3.Lerp(transform.position, destino, Time.deltaTime * velocidadApertura);
    }

    void AbrirPuertaYReproducirTimeline()
    {
        estaAbierta = true;
        timelineYaReproducido = true;
        ControlarJugador(false);
        timeline.Play();
    }

    void OnTimelineTerminado(PlayableDirector director)
    {
        ControlarJugador(true);
    }

    void ControlarJugador(bool activar)
    {
        // Desactivar InputManager detiene TODO: movimiento, cámara y salto
        if (inputManager != null)
            inputManager.enabled = activar;

        if (virtualCameraTimeline != null)
            virtualCameraTimeline.SetActive(!activar);

        Cursor.lockState = activar ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !activar;
    }

    void OnGUI()
    {
        if (jugadorCerca && !estaAbierta)
            GUI.Label(new Rect(Screen.width / 2 - 100, Screen.height - 80, 200, 30),
                      "Presiona [E] para abrir");
    }

    void OnDestroy()
    {
        if (timeline != null)
            timeline.stopped -= OnTimelineTerminado;
    }
}