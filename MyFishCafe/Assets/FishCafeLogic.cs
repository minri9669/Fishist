using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Networking;

public partial class FishCafeSystem : MonoBehaviour
{
    private void StartPlacingDecor(int index)
    {
        if (index < 0 || index >= shopCatalog.Count) return;
        ShopItem item = shopCatalog[index];
        if (coins < item.price) { ShowTopMessage("Не хватает золотых!"); return; }

        coins -= item.price;
        placingShopIndex = index;
        isShopOpen = false;

        ghostDecorObj = new GameObject("DecorGhost");
        SpriteRenderer sr = ghostDecorObj.AddComponent<SpriteRenderer>();
        sr.sprite = item.sprite != null ? item.sprite : CreateFallbackSprite();
        sr.sortingOrder = 5;
        sr.color = new Color(1f, 1f, 1f, 0.7f);
        ghostDecorObj.transform.localScale = new Vector3(item.scale, item.scale, 1f);
        ShowTopMessage("Кликни ЛКМ, чтобы поставить предмет (ПКМ — отмена)");
    }

    private void UpdateDecorPlacement()
    {
        if (Camera.main == null || Mouse.current == null || ghostDecorObj == null) return;
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        worldPos.z = 0f;
        ghostDecorObj.transform.position = worldPos;

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            PlacedDecor decor = new PlacedDecor { shopIndex = placingShopIndex, x = worldPos.x, y = worldPos.y };
            placedDecors.Add(decor);
            SpawnDecorInstance(decor);
            Destroy(ghostDecorObj);
            ghostDecorObj = null;
            placingShopIndex = -1;
            ShowTopMessage("Предмет установлен в кафе!");
        }
        else if (Mouse.current.rightButton.wasPressedThisFrame) CancelPlacingDecor(true);
    }

    private void CancelPlacingDecor(bool refund)
    {
        if (refund && placingShopIndex >= 0 && placingShopIndex < shopCatalog.Count)
            coins += shopCatalog[placingShopIndex].price;
        if (ghostDecorObj != null) Destroy(ghostDecorObj);
        ghostDecorObj = null;
        placingShopIndex = -1;
        ShowTopMessage("Установка отменена");
    }

    private void SpawnDecorInstance(PlacedDecor decor)
    {
        if (decor.shopIndex < 0 || decor.shopIndex >= shopCatalog.Count) return;
        ShopItem item = shopCatalog[decor.shopIndex];
        GameObject obj = new GameObject("Placed_" + item.itemName);
        obj.transform.position = new Vector3(decor.x, decor.y, 0f);
        obj.transform.localScale = new Vector3(item.scale, item.scale, 1f);
        SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = item.sprite != null ? item.sprite : CreateFallbackSprite();
        sr.sortingOrder = 1;
        spawnedDecorObjects.Add(obj);
    }

    private Sprite CreateFallbackSprite()
    {
        Texture2D tex = new Texture2D(32, 32);
        Color[] cols = new Color[32 * 32];
        for (int i = 0; i < cols.Length; i++) cols[i] = new Color(0.85f, 0.65f, 0.3f, 1f);
        tex.SetPixels(cols);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, 32, 32), new Vector2(0.5f, 0.5f), 32f);
    }

    private void StartFishingMiniGame()
    {
        isFishingMiniGame = true;
        bobberPos = 0f;
        bobberDir = 1f;
        sweetSpotCenter = Random.Range(0.25f, 0.75f);
        bobberSpeed = Random.Range(1.3f, 2.0f);
    }

    private void CatchRandomFish()
    {
        if (fishDatabase.Count == 0) return;
        int roll = Random.Range(0, 100);
        int index = (roll >= 88 && fishDatabase.Count > 3) ? 3 : (roll >= 65 && fishDatabase.Count > 2) ? 2 : (roll >= 35 && fishDatabase.Count > 1) ? 1 : 0;
        FishSpecies caught = fishDatabase[index];
        if (AddItem(caught.fishName, 1, caught.sellPrice, false, caught.rawIcon))
        {
            totalFishCaught++;
            lastFishCaught = caught.fishName;
            ShowTopMessage($"Поймана рыба: {caught.fishName}!");
        }
        else ShowTopMessage("Рюкзак полон!");
    }

    private void TryCookFish()
    {
        for (int i = 0; i < inventory.Count; i++)
        {
            if (!inventory[i].isCooked && inventory[i].count > 0)
            {
                string rawName = inventory[i].itemName;
                int price = inventory[i].sellPrice;
                string dishName = "Жареная " + rawName.ToLower();
                Sprite cookedSprite = null;
                for (int j = 0; j < fishDatabase.Count; j++)
                {
                    if (fishDatabase[j].fishName == rawName) { dishName = fishDatabase[j].dishName; cookedSprite = fishDatabase[j].cookedIcon; break; }
                }
                if (CanAddItem(dishName, 1) || inventory[i].count == 1)
                {
                    RemoveSlotItem(i, 1);
                    AddItem(dishName, 1, price, true, cookedSprite);
                    ShowTopMessage($"Приготовлено: {dishName}!");
                }
                else ShowTopMessage("Нет места в рюкзаке!");
                return;
            }
        }
        ShowTopMessage("Нет сырой рыбы в рюкзаке!");
    }

    private void TryServeDish()
    {
        for (int i = 0; i < inventory.Count; i++)
        {
            if (inventory[i].isCooked && inventory[i].count > 0)
            {
                string dishName = inventory[i].itemName;
                int price = inventory[i].sellPrice;
                RemoveSlotItem(i, 1);
                coins += price;
                ShowTopMessage($"Подано «{dishName}»! +{price} зол.");
                return;
            }
        }
        ShowTopMessage("Нет готовых блюд в рюкзаке!");
    }

    private IEnumerator SaveToServerCoroutine()
    {
        DecorListWrapper wrapper = new DecorListWrapper { items = placedDecors };
        SavePayload payload = new SavePayload { nickname = playerNickname, coins = coins, fish_caught = totalFishCaught, last_fish = lastFishCaught, inventory_json = "", furniture_json = JsonUtility.ToJson(wrapper) };
        byte[] body = Encoding.UTF8.GetBytes(JsonUtility.ToJson(payload));
        using (UnityWebRequest req = new UnityWebRequest("/api/save", "POST"))
        {
            req.uploadHandler = new UploadHandlerRaw(body);
            req.downloadHandler = new DownloadHandlerBuffer();
            req.SetRequestHeader("Content-Type", "application/json");
            req.SetRequestHeader("X-Pinggy-No-Screen", "true");
            yield return req.SendWebRequest();
            if (req.result == UnityWebRequest.Result.Success) ShowTopMessage($"Сохранено в рейтинг под ником {playerNickname}!");
            else ShowTopMessage("Локально сохранено (сервер не отвечает)");
        }
    }

    private IEnumerator LoadFromServerCoroutine()
    {
        using (UnityWebRequest req = UnityWebRequest.Get("/api/load?nickname=" + UnityWebRequest.EscapeURL(playerNickname)))
        {
            req.SetRequestHeader("X-Pinggy-No-Screen", "true");
            yield return req.SendWebRequest();
            if (req.result == UnityWebRequest.Result.Success)
            {
                LoadResponse resp = JsonUtility.FromJson<LoadResponse>(req.downloadHandler.text);
                if (resp != null && resp.data != null)
                {
                    coins = resp.data.coins;
                    totalFishCaught = resp.data.fish_caught;
                    lastFishCaught = resp.data.last_fish;
                    for (int i = 0; i < spawnedDecorObjects.Count; i++) if (spawnedDecorObjects[i] != null) Destroy(spawnedDecorObjects[i]);
                    spawnedDecorObjects.Clear();
                    placedDecors.Clear();
                    if (!string.IsNullOrEmpty(resp.data.furniture_json))
                    {
                        DecorListWrapper wrapper = JsonUtility.FromJson<DecorListWrapper>(resp.data.furniture_json);
                        if (wrapper != null && wrapper.items != null) { placedDecors = wrapper.items; for (int i = 0; i < placedDecors.Count; i++) SpawnDecorInstance(placedDecors[i]); }
                    }
                    isStartMenuOpen = false; isPauseMenuOpen = false; isSavePanelOpen = false;
                    ShowTopMessage($"Прогресс игрока {playerNickname} загружен!");
                }
            }
            else ShowTopMessage("Игрок с таким ником ещё не найден!");
        }
    }

    private bool CanAddItem(string itemName, int amount) { for (int i = 0; i < inventory.Count; i++) if (inventory[i].itemName == itemName && inventory[i].count + amount <= maxStack) return true; return inventory.Count < maxSlots; }
    private bool AddItem(string itemName, int amount, int price, bool cooked, Sprite sprite) { for (int i = 0; i < inventory.Count; i++) if (inventory[i].itemName == itemName && inventory[i].count + amount <= maxStack) { inventory[i].count += amount; return true; } if (inventory.Count < maxSlots) { inventory.Add(new InventorySlot(itemName, amount, price, cooked, sprite)); return true; } return false; }
    private void RemoveSlotItem(int index, int amount) { if (index < 0 || index >= inventory.Count) return; inventory[index].count -= amount; if (inventory[index].count <= 0) inventory.RemoveAt(index); }
    private void ShowTopMessage(string text) { topBannerText = text; bannerTimer = 2.6f; }
    private void OnTriggerEnter2D(Collider2D other) { if (other.gameObject.name == "Lake") { currentZone = "Lake"; actionHint = "Кликни на озеро или [E] — ловить рыбу"; } else if (other.gameObject.name == "Stove") { currentZone = "Stove"; actionHint = "[E] Пожарить рыбу на печи"; } else if (other.gameObject.name == "CafeTable") { currentZone = "CafeTable"; actionHint = "[E] Подать блюдо за стойку"; } }
    private void OnTriggerExit2D(Collider2D other) { if (other.gameObject.name == currentZone) { currentZone = ""; actionHint = ""; } }
}
