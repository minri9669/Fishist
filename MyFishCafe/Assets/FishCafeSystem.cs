using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Networking;

public partial class FishCafeSystem : MonoBehaviour
{
    public Texture2D startMenuBackground;
    public List<FishSpecies> fishDatabase = new List<FishSpecies>();
    public List<ShopItem> shopCatalog = new List<ShopItem>();
    public int maxSlots = 6;
    public int maxStack = 15;
    public int coins = 0;

    public Color invBgColor = new Color(0.11f, 0.16f, 0.22f, 0.96f);
    public Color invSlotColor = new Color(0.17f, 0.24f, 0.32f, 1f);
    public Color invAccentColor = new Color(0.95f, 0.72f, 0.22f, 1f);

    private List<InventorySlot> inventory = new List<InventorySlot>();
    private List<PlacedDecor> placedDecors = new List<PlacedDecor>();
    private List<GameObject> spawnedDecorObjects = new List<GameObject>();

    private bool isStartMenuOpen = true;
    private bool isPauseMenuOpen = false;
    private bool isSavePanelOpen = false;
    private bool isInventoryOpen = false;
    private bool isShopOpen = false;

    private int placingShopIndex = -1;
    private GameObject ghostDecorObj;

    private string playerNickname = "Рыбак";
    private string lastFishCaught = "";
    private int totalFishCaught = 0;

    private bool isFishingMiniGame = false;
    private float bobberPos = 0f;
    private float bobberDir = 1f;
    private float bobberSpeed = 1.6f;
    private float sweetSpotCenter = 0.5f;
    private float sweetSpotWidth = 0.24f;

    private string currentZone = "";
    private string actionHint = "";
    private string topBannerText = "";
    private float bannerTimer = 0f;

    private Texture2D bgTex;
    private Texture2D slotTex;
    private Texture2D accentTex;
    private Texture2D btnDangerTex;
    private Texture2D darkOverlayTex;

    void Start()
    {
        if (fishDatabase.Count == 0)
        {
            fishDatabase.Add(new FishSpecies { fishName = "Карась", dishName = "Жареный карась", sellPrice = 2 });
            fishDatabase.Add(new FishSpecies { fishName = "Окунь", dishName = "Запечённый окунь", sellPrice = 4 });
            fishDatabase.Add(new FishSpecies { fishName = "Форель", dishName = "Стейк из форели", sellPrice = 7 });
            fishDatabase.Add(new FishSpecies { fishName = "Золотой карп", dishName = "Царский карп", sellPrice = 12 });
        }

        if (shopCatalog.Count == 0)
        {
            shopCatalog.Add(new ShopItem { itemName = "Уютный столик", price = 4, scale = 1.5f });
            shopCatalog.Add(new ShopItem { itemName = "Комнатный цветок", price = 3, scale = 1.5f });
            shopCatalog.Add(new ShopItem { itemName = "Деревянная бочка", price = 5, scale = 1.5f });
            shopCatalog.Add(new ShopItem { itemName = "Мягкий ковёр", price = 6, scale = 1.8f });
        }
    }

    void Update()
    {
        if (bannerTimer > 0f)
        {
            bannerTimer -= Time.deltaTime;
            if (bannerTimer <= 0f) topBannerText = "";
        }

        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (placingShopIndex >= 0) { CancelPlacingDecor(true); return; }
            if (isShopOpen) { isShopOpen = false; return; }
            if (isInventoryOpen) { isInventoryOpen = false; return; }
            if (!isStartMenuOpen) { isPauseMenuOpen = !isPauseMenuOpen; isSavePanelOpen = false; }
        }

        if (isStartMenuOpen || isPauseMenuOpen) return;

        if (placingShopIndex >= 0) { UpdateDecorPlacement(); return; }

        if (isFishingMiniGame)
        {
            bobberPos += bobberDir * bobberSpeed * Time.deltaTime;
            if (bobberPos >= 1f) { bobberPos = 1f; bobberDir = -1f; }
            else if (bobberPos <= 0f) { bobberPos = 0f; bobberDir = 1f; }

            bool catchPressed = (Keyboard.current != null && (Keyboard.current.spaceKey.wasPressedThisFrame || Keyboard.current.eKey.wasPressedThisFrame)) ||
                                (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame);

            if (catchPressed)
            {
                isFishingMiniGame = false;
                if (Mathf.Abs(bobberPos - sweetSpotCenter) <= sweetSpotWidth * 0.5f) CatchRandomFish();
                else ShowTopMessage("Рыба сорвалась! Попробуй ещё раз.");
            }
            return;
        }

        if (Keyboard.current != null)
        {
            if (Keyboard.current.qKey.wasPressedThisFrame) { isInventoryOpen = !isInventoryOpen; if (isInventoryOpen) isShopOpen = false; }
            if (Keyboard.current.bKey.wasPressedThisFrame) { isShopOpen = !isShopOpen; if (isShopOpen) isInventoryOpen = false; }
            if (Keyboard.current.eKey.wasPressedThisFrame && !isInventoryOpen && !isShopOpen)
            {
                if (currentZone == "Lake") StartFishingMiniGame();
                else if (currentZone == "Stove") TryCookFish();
                else if (currentZone == "CafeTable") TryServeDish();
            }
        }

        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame && !isInventoryOpen && !isShopOpen && Camera.main != null)
        {
            Vector2 worldPos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            Collider2D[] hits = Physics2D.OverlapPointAll(worldPos);
            for (int i = 0; i < hits.Length; i++)
            {
                if (hits[i].gameObject.name == "Lake")
                {
                    if (currentZone == "Lake") StartFishingMiniGame();
                    else ShowTopMessage("Подойди ближе к берегу озера!");
                    break;
                }
            }
        }
    }
}
