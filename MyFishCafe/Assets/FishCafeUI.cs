using UnityEngine;

public partial class FishCafeSystem : MonoBehaviour
{
    private Texture2D MakeTex(Color col) { Texture2D tex = new Texture2D(1, 1); tex.SetPixel(0, 0, col); tex.Apply(); return tex; }

    private void EnsureTextures()
    {
        if (bgTex == null) bgTex = MakeTex(invBgColor);
        if (slotTex == null) slotTex = MakeTex(invSlotColor);
        if (accentTex == null) accentTex = MakeTex(invAccentColor);
        if (btnDangerTex == null) btnDangerTex = MakeTex(new Color(0.75f, 0.25f, 0.25f, 0.95f));
        if (darkOverlayTex == null) darkOverlayTex = MakeTex(new Color(0.05f, 0.08f, 0.12f, 0.82f));
    }

    private void DrawBorderBox(Rect rect, Texture2D fill, Texture2D border, float b)
    {
        GUI.DrawTexture(rect, border);
        GUI.DrawTexture(new Rect(rect.x + b, rect.y + b, rect.width - b * 2f, rect.height - b * 2f), fill);
    }

    private void DrawSpriteIcon(Rect rect, Sprite sprite)
    {
        if (sprite == null || sprite.texture == null) return;
        Texture2D tex = sprite.texture;
        Rect tr = sprite.textureRect;
        GUI.DrawTextureWithTexCoords(rect, tex, new Rect(tr.x / tex.width, tr.y / tex.height, tr.width / tex.width, tr.height / tex.height));
    }

    void OnGUI()
    {
        EnsureTextures();
        GUIStyle btnText = new GUIStyle(GUI.skin.label) { fontSize = 19, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter }; btnText.normal.textColor = Color.white;
        GUIStyle smallBtn = new GUIStyle(GUI.skin.label) { fontSize = 16, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter }; smallBtn.normal.textColor = Color.white;

        if (isStartMenuOpen) { DrawStartMenuUI(btnText); return; }

        DrawBorderBox(new Rect(20, 20, 210, 44), bgTex, accentTex, 2f);
        GUIStyle cStyle = new GUIStyle(GUI.skin.label) { fontSize = 20, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter }; cStyle.normal.textColor = invAccentColor;
        GUI.Label(new Rect(20, 20, 210, 44), $"Золотые: {coins}", cStyle);

        DrawBorderBox(new Rect(20, 72, 210, 38), slotTex, accentTex, 1.5f);
        if (GUI.Button(new Rect(20, 72, 210, 38), isInventoryOpen ? "Закрыть рюкзак [Q]" : "Рюкзак рыбака [Q]", smallBtn)) { isInventoryOpen = !isInventoryOpen; if (isInventoryOpen) isShopOpen = false; }

        DrawBorderBox(new Rect(20, 118, 210, 38), slotTex, accentTex, 1.5f);
        if (GUI.Button(new Rect(20, 118, 210, 38), isShopOpen ? "Закрыть магазин [B]" : "Магазин декора [B]", smallBtn)) { isShopOpen = !isShopOpen; if (isShopOpen) isInventoryOpen = false; }

        DrawBorderBox(new Rect(Screen.width - 150, 20, 130, 40), bgTex, accentTex, 1.5f);
        if (GUI.Button(new Rect(Screen.width - 150, 20, 130, 40), "Меню [Esc]", smallBtn)) { isPauseMenuOpen = !isPauseMenuOpen; isSavePanelOpen = false; }

        if (!string.IsNullOrEmpty(topBannerText))
        {
            GUIStyle top = new GUIStyle(GUI.skin.label) { fontSize = 32, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            Rect bRect = new Rect(Screen.width / 2f - 450, 24, 900, 56);
            top.normal.textColor = new Color(0f, 0f, 0f, 0.75f); GUI.Label(new Rect(bRect.x + 2, bRect.y + 2, bRect.width, bRect.height), topBannerText, top);
            top.normal.textColor = Color.white; GUI.Label(bRect, topBannerText, top);
        }

        if (isFishingMiniGame)
        {
            float bx = Screen.width / 2f - 230f, by = Screen.height - 150f;
            GUIStyle tStyle = new GUIStyle(GUI.skin.label) { fontSize = 22, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter }; tStyle.normal.textColor = Color.white;
            GUI.Label(new Rect(bx, by - 40f, 460f, 35f), "Жми ПРОБЕЛ или КЛИК в зелёной зоне!", tStyle);
            DrawBorderBox(new Rect(bx, by, 460f, 44f), bgTex, accentTex, 2f);
            Color old = GUI.color; GUI.color = new Color(0.22f, 0.88f, 0.42f, 0.9f);
            GUI.DrawTexture(new Rect(bx + 460f * sweetSpotCenter - 460f * sweetSpotWidth * 0.5f, by + 4f, 460f * sweetSpotWidth, 36f), Texture2D.whiteTexture);
            GUI.color = Color.white; GUI.DrawTexture(new Rect(bx + bobberPos * 450f, by - 4f, 10f, 52f), Texture2D.whiteTexture); GUI.color = old;
        }
        else if (!string.IsNullOrEmpty(actionHint))
        {
            Rect hRect = new Rect(Screen.width / 2f - 250, Screen.height - 80, 500, 46);
            DrawBorderBox(hRect, bgTex, accentTex, 1.5f);
            GUIStyle hStyle = new GUIStyle(GUI.skin.label) { fontSize = 20, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter }; hStyle.normal.textColor = Color.white;
            GUI.Label(hRect, actionHint, hStyle);
        }

        if (isInventoryOpen) DrawInventoryUI(btnText);
        if (isShopOpen) DrawShopUI(smallBtn);
        if (isPauseMenuOpen) DrawPauseMenuUI(btnText, smallBtn);
    }
}
