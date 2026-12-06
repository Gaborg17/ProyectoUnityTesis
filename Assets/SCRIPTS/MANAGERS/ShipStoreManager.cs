using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShipStoreManager : MonoBehaviour
{
    [SerializeField] private BarcoSO[] ships;

    [SerializeField] private TextMeshProUGUI shipName;
    [SerializeField] private TextMeshProUGUI shipCrewmates;
    [SerializeField] private TextMeshProUGUI shipLives;
    [SerializeField] private TextMeshProUGUI shipBonus;
    [SerializeField] private TextMeshProUGUI shipPrice;
    [SerializeField] private TextMeshProUGUI noticeText;
    [SerializeField] private TextMeshProUGUI GoldCount;

    [SerializeField] private Button buyButton;
    [SerializeField] private GameObject actualBoatGO;

    [SerializeField] private Transform boatDisplayPoint;
    private Coroutine messageToShow;
    private Coroutine boatModelChange;
    private int shipInDisplay = 0;

    private GameManager gm;

    private void Start()
    {
        gm = GameManager.Instance;
        ChangeShipData();
        CheckIfOwned();
        GoldCount.text = $"Gold: {GameManager.Instance.oro}";
    }

    private void OnEnable()
    {
        ChangeShipData();
        CheckIfOwned();
        GoldCount.text = $"Gold: {GameManager.Instance.oro}";
    }

    public void BuyShip()
    {
        if(gm.oro >= ships[shipInDisplay].inStorePrice)
        {
            gm.actualBoat = ships[shipInDisplay];
            gm.oro -= ships[shipInDisplay].inStorePrice;
            GoldCount.text = $"Gold: {GameManager.Instance.oro}";
            gm.UpdateTripulationLimit();
            gm.maxshipHealth = ships[shipInDisplay].boatHealth;
            gm.shipHealth = gm.maxshipHealth;
            if (messageToShow == null)
            {
                messageToShow = StartCoroutine(DisplayMessage($"{gm.actualBoat.name} was bought"));
            }
        }
        else
        {
            if (messageToShow == null)
            {
                messageToShow = StartCoroutine(DisplayMessage($"You don´t have enough gold to buy this ship"));
            }
        }

        
    }

    public void ChangeLeft()
    {
        shipInDisplay--;
        if (shipInDisplay < 0) shipInDisplay = ships.Length -1;
        if (boatModelChange != null)
        {
            StopCoroutine(boatModelChange);
            boatModelChange = null;
        }
        ChangeShipData();

        CheckIfOwned();
    }

    public void ChangeRight()
    {
        shipInDisplay++;
        if (shipInDisplay > ships.Length -1) shipInDisplay = 0;
        if (boatModelChange != null)
        {
            StopCoroutine(boatModelChange);
            boatModelChange = null;
        }
        ChangeShipData();

        CheckIfOwned();
    }

    private void CheckIfOwned()
    {
        if (ships[shipInDisplay].wasOwned == true || ships[shipInDisplay].boatNumber <= gm.actualBoat.boatNumber)
        {
            buyButton.enabled = false;
        }
        else
        {
            buyButton.enabled = true;
        }
    }

    private void ChangeShipData()
    {
        BarcoSO shipData = ships[shipInDisplay];

        shipName.text = shipData.boatName;
        shipCrewmates.text = $"Crewmate Slots: {shipData.maxAllies}";
        shipLives.text = $"Lives: {shipData.boatHealth}";
        shipBonus.text = "";
        shipPrice.text = $"${shipData.inStorePrice}";
        boatModelChange = StartCoroutine(ModelChangeBoat());
    }


    [SerializeField] private GameObject cameraTab;
    [SerializeField] private GameObject playerCam;
    [SerializeField] private GameObject canvasTab;
    [SerializeField] private GameObject playerHUD;
    public void CloseRecruitmentTab()
    {
        playerHUD.SetActive(true);
        cameraTab.SetActive(false);
        canvasTab.SetActive(false);
        playerCam.SetActive(true);
        GameManager.Instance.ToggleCursor();
    }

    public IEnumerator DisplayMessage(string messageText)
    {
        noticeText.gameObject.SetActive(true);
        noticeText.text = messageText;
        yield return new WaitForSeconds(0.8f);
        noticeText.gameObject.SetActive(false);
        messageToShow = null;
    }

    public IEnumerator ModelChangeBoat()
    {
        yield return new WaitForSeconds(0.2f);
        actualBoatGO.SetActive(false);
        Destroy(actualBoatGO);
        actualBoatGO = Instantiate(ships[shipInDisplay].boatGO, boatDisplayPoint);
        boatModelChange = null;
    }
}
