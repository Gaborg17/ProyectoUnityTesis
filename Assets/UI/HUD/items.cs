using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
public enum itemType
{
    Gold, Food, Wood
}
public class ResourceCounterRoll : MonoBehaviour
{
    [Header("Texto TMP del recurso")]
    public TMP_Text textoNumero;

    [Header("Formato del número")]
    [Tooltip("Ej. 6 si quieres 000000; pon 0 si no quieres ceros a la izquierda")]
    public int digitosMinimos = 6;

    [Header("Velocidad del conteo")]
    [Tooltip("Duración de cada subida de número")]
    public float duracionConteo = 0.35f;

    [Header("Prueba rápida en Play (Nuevo Input System)")]
    public bool probarConTecla = false;
    public Key teclaPrueba = Key.F1;
    public int cantidadPrueba = 25;
    private int valorActual = 0;
    private Coroutine rutinaConteo;

    [SerializeField] private itemType itemType;

    void Start()
    {
        if (textoNumero == null)
            textoNumero = GetComponent<TMP_Text>();

        if (textoNumero != null && int.TryParse(textoNumero.text, out int inicial))
        {
            valorActual = inicial;
        }
        switch (itemType)
        {
            case itemType.Gold:
                valorActual = GameManager.Instance.oro;
                ActualizarTexto(GameManager.Instance.oro);
                GameManager.Instance.UpdateResources_Gold += AgregarRecurso;
                break;
            case itemType.Food:
                valorActual = GameManager.Instance.comida;
                ActualizarTexto(GameManager.Instance.comida);
                GameManager.Instance.UpdateResources_Food += AgregarRecurso;

                break; 
            case itemType.Wood:
                valorActual = GameManager.Instance.madera;
                ActualizarTexto(GameManager.Instance.madera);
                GameManager.Instance.UpdateResources_Wood += AgregarRecurso;

                break;
        }
        
    }

    void Update()
    {
        if (probarConTecla && Keyboard.current != null && Keyboard.current[teclaPrueba].wasPressedThisFrame)
        {
            AgregarRecurso();
        }
    }

    public void AgregarRecurso()
    {
        switch (itemType)
        {
            case itemType.Gold:
                SetValor(GameManager.Instance.oro);
                break;
            case itemType.Food:
                SetValor(GameManager.Instance.comida);
                break;
            case itemType.Wood:
                SetValor(GameManager.Instance.madera);
                break;
        }
    }

    public void SetValor(int nuevoValor)
    {
        nuevoValor = Mathf.Max(0, nuevoValor);

        if (rutinaConteo != null)
            StopCoroutine(rutinaConteo);

        rutinaConteo = StartCoroutine(AnimarNumero(valorActual, nuevoValor));
    }

    private IEnumerator AnimarNumero(int desde, int hasta)
    {
        float dur = Mathf.Max(0.01f, duracionConteo);
        float tiempo = 0f;

        while (tiempo < dur)
        {
            tiempo += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(tiempo / dur);
            t = 1f - Mathf.Pow(1f - t, 3f);

            int mostrado = Mathf.RoundToInt(Mathf.Lerp(desde, hasta, t));
            ActualizarTexto(mostrado);

            yield return null;
        }

        valorActual = hasta;
        ActualizarTexto(valorActual);
        rutinaConteo = null;
    }

    private void ActualizarTexto(int numero)
    {
        if (textoNumero == null) return;

        if (digitosMinimos > 0)
            textoNumero.text = numero.ToString("D" + digitosMinimos);
        else
            textoNumero.text = numero.ToString();
    }

    private void OnDisable()
    {
        switch (itemType)
        {
            case itemType.Gold:
                ActualizarTexto(GameManager.Instance.oro);
                GameManager.Instance.UpdateResources_Gold -= AgregarRecurso;
                break;
            case itemType.Food:
                ActualizarTexto(GameManager.Instance.comida);
                GameManager.Instance.UpdateResources_Food -= AgregarRecurso;

                break;
            case itemType.Wood:
                ActualizarTexto(GameManager.Instance.madera);
                GameManager.Instance.UpdateResources_Wood -= AgregarRecurso;

                break;
        }
    }
}