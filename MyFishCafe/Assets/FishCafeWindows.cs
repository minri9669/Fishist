using UnityEngine;

public partial class FishCafeSystem : MonoBehaviour
{
    private void DrawStartMenuUI(GUIStyle btnText)
    {
        if (startMenuBackground != null) GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), startMenuBackground, ScaleMode.ScaleAndCrop);
        else
        {
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), darkOverlayTex);
            GUIStyle logo = new GUIStyle(GUI.skin.label) { fontSize = 54, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter }; logo.normal.textColor = invAccentColor;
            GUI.Label(new Rect(Screen.width / 2f - 250f, Screen.height * 0.2f, 500f, 70f), "FISHIST", logo);
        }

        float px = Screen.width / 2f - 160f, by = Screen.height * 0.56f;
        DrawBorderBox(new Rect(px, by, 320f, 52f), bgTex, accentTex, 2.5f);
        if (GUI.Button(new Rect(px, by, 320f, 52f), "Играть", btnText)) isStartMenuOpen = false;

        DrawBorderBox(new Rect(px, by + 64f, 320f, 52f), slotTex, accentTex, 2f);
        if (GUI.Button(new Rect(px, by + 64f, 320f, 52f), "Сохранить / Рейтинг", btnText)) isSavePanelOpen = !isSavePanelOpen;

        if (isSavePanelOpen)
        {
            Rect box = new Rect(px - 40f, by + 128f, 400f, 130f);
            DrawBorderBox(box, bgTex, accentTex, 2f);
            GUIStyle lbl = new GUIStyle(GUI.skin.label) { fontSize = 15, alignment = TextAnchor.MiddleCenter }; lbl.normal.textColor = Color.white;
            GUI.Label(new Rect(box.x + 10f, box.y + 8f, 380f, 24f), "Введи свой ник для рейтинга:", lbl);
            GUIStyle fld = new GUIStyle(GUI.skin.textField) { fontSize = 17, alignment = TextAnchor.MiddleCenter };
            playerNickname = GUI.TextField(new Rect(box.x + 25f, box.y + 38f, 350f, 34f), playerNickname, 25, fld);
            DrawBorderBox(new Rect(box.x + 25f, box.y + 82f, 165f, 36f), slotTex, accentTex, 1.5f);
            if (GUI.Button(new Rect(box.x + 25f, box.y + 82f, 165f, 36f), "Сохранить", btnText)) StartCoroutine(SaveToServerCoroutine());
            DrawBorderBox(new Rect(box.x + 205f, box.y + 82f, 170f, 36f), slotTex, accentTex, 1.5f);
            if (GUI.Button(new Rect(box.x + 205f, box.y + 82f, 170f, 36f), "Загрузить", btnText)) StartCoroutine(LoadFromServerCoroutine());
        }

        if (!string.IsNullOrEmpty(topBannerText))
        {
            GUIStyle top = new GUIStyle(GUI.skin.label) { fontSize = 26, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter }; top.normal.textColor = Color.white;
            GUI.Label(new Rect(Screen.width / 2f - 400, 24, 800, 46), topBannerText, top);
        }
    }

    private void DrawInventoryUI(GUIStyle btnText)
    {
        float w = 480f, h = 115f + maxSlots * 58f;
        Rect r = new Rect(Screen.width / 2f - w / 2f, Screen.height / 2f - h / 2f, w, h);
        DrawBorderBox(r, bgTex, accentTex, 2.5f);
        GUIStyle ttl = new GUIStyle(GUI.skin.label) { fontSize = 23, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter }; ttl.normal.textColor = invAccentColor;
        GUI.Label(new Rect(r.x, r.y + 14f, w, 36f), "РЮКЗАК РЫБАКА", ttl);
        GUI.DrawTexture(new Rect(r.x + 24f, r.y + 54f, w - 48f, 2f), accentTex);
        GUIStyle itl = new GUIStyle(GUI.skin.label) { fontSize = 18, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleLeft }; itl.normal.textColor = Color.white;
        GUIStyle sub = new GUIStyle(GUI.skin.label) { fontSize = 14, alignment = TextAnchor.MiddleLeft }; sub.normal.textColor = new Color(0.72f, 0.82f, 0.9f);
        GUIStyle cnt = new GUIStyle(GUI.skin.label) { fontSize = 18, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleRight }; cnt.normal.textColor = invAccentColor;
        GUIStyle emp = new GUIStyle(GUI.skin.label) { fontSize = 16, alignment = TextAnchor.MiddleCenter }; emp.normal.textColor = new Color(0.55f, 0.65f, 0.75f);

        for (int i = 0; i < maxSlots; i++)
        {
            float yp = r.y + 70f + i * 58f;
            Rect rr = new Rect(r.x + 24f, yp, w - 96f, 48f);
            if (i < inventory.Count)
            {
                DrawBorderBox(rr, slotTex, accentTex, 1.5f);
                float ox = 14f;
                if (inventory[i].icon != null) { DrawSpriteIcon(new Rect(rr.x + 8f, rr.y + 6f, 36f, 36f), inventory[i].icon); ox = 52f; }
                GUI.Label(new Rect(rr.x + ox, rr.y + 4f, 230f, 24f), inventory[i].itemName, itl);
                GUI.Label(new Rect(rr.x + ox, rr.y + 24f, 240f, 20f), inventory[i].isCooked ? $"Готовое блюдо • {inventory[i].sellPrice} зол." : "Сырая рыба • пожарь на печи", sub);
                GUI.Label(new Rect(rr.x + rr.width - 75f, rr.y, 62f, 48f), $"×{inventory[i].count}", cnt);
                Rect dr = new Rect(r.x + w - 62f, yp + 4f, 38f, 40f); GUI.DrawTexture(dr, btnDangerTex);
                if (GUI.Button(dr, "×", btnText)) { RemoveSlotItem(i, 1); ShowTopMessage("Предмет выброшен"); }
            }
            else { DrawBorderBox(rr, bgTex, slotTex, 1f); GUI.Label(rr, "Свободный слот", emp); }
        }
        if (GUI.Button(new Rect(r.x + w / 2f - 90f, r.y + h - 36f, 180f, 26f), "[ Закрыть на Q ]", sub)) isInventoryOpen = false;
    }

    private void DrawShopUI(GUIStyle smallBtn)
    {
        float w = 500f, h = 115f + shopCatalog.Count * 62f;
        Rect r = new Rect(Screen.width / 2f - w / 2f, Screen.height / 2f - h / 2f, w, h);
        DrawBorderBox(r, bgTex, accentTex, 2.5f);
        GUIStyle ttl = new GUIStyle(GUI.skin.label) { fontSize = 23, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter }; ttl.normal.textColor = invAccentColor;
        GUI.Label(new Rect(r.x, r.y + 14f, w, 36f), "МАГАЗИН ДЕКОРА ДЛЯ КАФЕ", ttl);
        GUI.DrawTexture(new Rect(r.x + 24f, r.y + 54f, w - 48f, 2f), accentTex);
        GUIStyle itl = new GUIStyle(GUI.skin.label) { fontSize = 18, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleLeft }; itl.normal.textColor = Color.white;
        GUIStyle prc = new GUIStyle(GUI.skin.label) { fontSize = 15, alignment = TextAnchor.MiddleLeft }; prc.normal.textColor = invAccentColor;

        for (int i = 0; i < shopCatalog.Count; i++)
        {
            float yp = r.y + 70f + i * 62f;
            Rect rr = new Rect(r.x + 24f, yp, w - 155f, 52f);
            DrawBorderBox(rr, slotTex, accentTex, 1.5f);
            float ox = 14f;
            if (shopCatalog[i].sprite != null) { DrawSpriteIcon(new Rect(rr.x + 8f, rr.y + 8f, 36f, 36f), shopCatalog[i].sprite); ox = 52f; }
            GUI.Label(new Rect(rr.x + ox, rr.y + 4f, 220f, 24f), shopCatalog[i].itemName, itl);
            GUI.Label(new Rect(rr.x + ox, rr.y + 26f, 220f, 20f), $"Цена: {shopCatalog[i].price} зол.", prc);
            Rect br = new Rect(r.x + w - 120f, yp + 4f, 96f, 44f); DrawBorderBox(br, slotTex, accentTex, 1.5f);
            if (GUI.Button(br, "Купить", smallBtn)) StartPlacingDecor(i);
        }
        if (GUI.Button(new Rect(r.x + w / 2f - 90f, r.y + h - 36f, 180f, 26f), "[ Закрыть на B ]", prc)) isShopOpen = false;
    }

    private void DrawPauseMenuUI(GUIStyle btnText, GUIStyle smallBtn)
    {
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), darkOverlayTex);
        float w = 420f, h = isSavePanelOpen ? 360f : 230f;
        Rect r = new Rect(Screen.width / 2f - w / 2f, Screen.height / 2f - h / 2f, w, h);
        DrawBorderBox(r, bgTex, accentTex, 2.5f);
        GUIStyle ttl = new GUIStyle(GUI.skin.label) { fontSize = 24, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter }; ttl.normal.textColor = invAccentColor;
        GUI.Label(new Rect(r.x, r.y + 14f, w, 36f), "ПАУЗА", ttl);

        DrawBorderBox(new Rect(r.x + 50f, r.y + 64f, w - 100f, 46f), slotTex, accentTex, 1.5f);
        if (GUI.Button(new Rect(r.x + 50f, r.y + 64f, w - 100f, 46f), "Продолжить", btnText)) isPauseMenuOpen = false;

        DrawBorderBox(new Rect(r.x + 50f, r.y + 120f, w - 100f, 46f), slotTex, accentTex, 1.5f);
        if (GUI.Button(new Rect(r.x + 50f, r.y + 120f, w - 100f, 46f), "Сохранить в рейтинг", btnText)) isSavePanelOpen = !isSavePanelOpen;

        if (isSavePanelOpen)
        {
            GUIStyle lbl = new GUIStyle(GUI.skin.label) { fontSize = 15, alignment = TextAnchor.MiddleCenter }; lbl.normal.textColor = Color.white;
            GUI.Label(new Rect(r.x + 30f, r.y + 178f, w - 60f, 24f), "Твой никнейм для таблицы лидеров:", lbl);
            GUIStyle fld = new GUIStyle(GUI.skin.textField) { fontSize = 17, alignment = TextAnchor.MiddleCenter };
            playerNickname = GUI.TextField(new Rect(r.x + 50f, r.y + 206f, w - 100f, 34f), playerNickname, 25, fld);
            DrawBorderBox(new Rect(r.x + 50f, r.y + 250f, 150f, 38f), slotTex, accentTex, 1.5f);
            if (GUI.Button(new Rect(r.x + 50f, r.y + 250f, 150f, 38f), "Сохранить", smallBtn)) StartCoroutine(SaveToServerCoroutine());
            DrawBorderBox(new Rect(r.x + 220f, r.y + 250f, 150f, 38f), slotTex, accentTex, 1.5f);
            if (GUI.Button(new Rect(r.x + 220f, r.y + 250f, 150f, 38f), "Загрузить", smallBtn)) StartCoroutine(LoadFromServerCoroutine());
        }

        DrawBorderBox(new Rect(r.x + 50f, r.y + h - 58f, w - 100f, 42f), bgTex, accentTex, 1.5f);
        if (GUI.Button(new Rect(r.x + 50f, r.y + h - 58f, w - 100f, 42f), "В главное меню", smallBtn)) { isPauseMenuOpen = false; isStartMenuOpen = true; }
    }
}
