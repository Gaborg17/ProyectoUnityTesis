using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class SeleccionarIsla : MonoBehaviour, IClickable
{
    public UnityEvent<Transform> OnIslaSeleccionada;

    public static Dictionary<string, IslasSO> islaACargar = new Dictionary<string, IslasSO>();

    [SerializeField] private string nombreDeIsla;

    public IslasSO IslaSeleccionada;

    private Collider colliderisla;
    public Collider[] islasAccesibles;

    public Material islaDisponibleMaterial;
    public Material islaBloqueadaMaterial;

    public Image DisplayIsle;



    [SerializeField] private Vector3 newCamPosition;
    private void Awake()
    {
        if (islaACargar.ContainsKey(nombreDeIsla))
        {
            IslaSeleccionada = islaACargar[nombreDeIsla];
        }
        DisplayIsle = transform.GetChild(1).GetChild(0).GetComponent<Image>();
    }


    private void OnDestroy()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.RemoveFromArray(this.gameObject);

        if (!string.IsNullOrEmpty(nombreDeIsla))
        {
            islaACargar[nombreDeIsla] = IslaSeleccionada;
        }
    }


    private void Start()
    {
        
        colliderisla = GetComponent<Collider>();
        GameManager.Instance.AddToArray(this.gameObject);
        if (GameManager.Instance.islaActual == this.gameObject.name)
        {
            colliderisla.enabled = false;
            StartCoroutine(ActivarIslasConRetraso());
        }
        if(IslaSeleccionada != null)
        {
            DisplayIsle.sprite = IslaSeleccionada.isleRepresentation; 
        }
    }
    public void CambiarValor(IslasSO isla)
    {
        IslaSeleccionada = isla;
        if(!string.IsNullOrEmpty(nombreDeIsla))
            islaACargar[nombreDeIsla] = isla;
    }

    public void OnClick()
    {
        if(IslaSeleccionada == null)
        {
            //Get Random Isle
            IslaSeleccionada = GameManager.Instance.RandomIsleSelector();
        }

        GameManager.Instance.islaSeleccionada = IslaSeleccionada;

        ActivarIslas();

        OnIslaSeleccionada?.Invoke(transform.GetChild(0));
    }

    public void ActivarIslas()
    {
        GameManager.Instance.DeactivateIsles(islaBloqueadaMaterial);
        
        foreach(Collider isla in islasAccesibles)
        {
            isla.enabled = true;
            isla.gameObject.GetComponent<MeshRenderer>().material = islaDisponibleMaterial;
            
        }
    }
    private IEnumerator ActivarIslasConRetraso()
    {
        yield return null;
        ActivarIslas();
    }


    public void MoverCamera()
    {
        StartCoroutine(MovimientoCam());
    }

    public IEnumerator MovimientoCam()
    {
        while (Vector3.Distance(Camera.main.transform.position, newCamPosition) > 0.01f)
        { 
            Camera.main.transform.position = Vector3.MoveTowards(Camera.main.transform.position, newCamPosition, 15 * Time.deltaTime);
            GameManager.Instance.CamPosition = newCamPosition;
            yield return null;
        }
    }
}
