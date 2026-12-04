using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Clearance.Editor
{
    public struct FilipinoUiSpriteSet
    {
        public Sprite PanelFrame;
        public Sprite PaperSlipFrame;
        public Sprite PromptPill;
        public Sprite InabelDivider;
        public Sprite SunCrest;
        public Sprite BaybayinOras;
        public Sprite BaybayinSelyo;
        public Sprite BaybayinBantay;
        public Sprite BaybayinTala;
        public Sprite BaybayinLuna;
        public Sprite BaybayinPahinga;
        public Sprite BaybayinPointer;
        public Sprite StampEmpty;
        public Sprite StampCleared;
        public Sprite[] AttentionEyeFrames;
        public Sprite AttentionVignette;
        public Sprite ObjectiveNotepad;
        public Sprite BallpenStrike;
        public Sprite InventorySlotNormal;
        public Sprite InventorySlotSelected;
        public Sprite[] InventoryIcons;
    }

    public static class FilipinoUiSpriteGenerator
    {
        public const string UiArtDirectory = "Assets/_Project/Art/UI";

        private static readonly Color32 Transparent = new Color32(0, 0, 0, 0);
        private static readonly Color32 DeepInk = new Color32(5, 5, 9, 255);
        private static readonly Color32 VoidPanel = new Color32(11, 11, 18, 246);
        private static readonly Color32 VoidInner = new Color32(19, 19, 30, 248);
        private static readonly Color32 AshSilver = new Color32(198, 204, 218, 255);
        private static readonly Color32 StormSlate = new Color32(84, 90, 112, 255);
        private static readonly Color32 ShadowSlate = new Color32(44, 47, 62, 255);
        private static readonly Color32 DampSlipFill = new Color32(20, 20, 30, 250);
        private static readonly Color32 DampSlipLine = new Color32(34, 36, 50, 255);
        private static readonly Color32 FogJade = new Color32(116, 152, 146, 255);
        private static readonly Color32 BloodCrimson = new Color32(168, 38, 54, 255);
        private static readonly Color32 BloodDark = new Color32(92, 18, 28, 255);
        private static readonly Color32 EyeSclera = new Color32(196, 200, 208, 255);
        private static readonly Color32 EyeIrisMid = new Color32(138, 46, 62, 255);
        private static readonly Color32 NotepadPaper = new Color32(206, 190, 148, 252);
        private static readonly Color32 NotepadPaperEdge = new Color32(178, 160, 118, 252);
        private static readonly Color32 NotepadPaperShadow = new Color32(132, 114, 82, 255);
        private static readonly Color32 NotepadBinding = new Color32(66, 46, 32, 255);
        private static readonly Color32 NotepadBindingDark = new Color32(42, 28, 20, 255);
        private static readonly Color32 NotepadRuleLine = new Color32(158, 146, 114, 255);
        private static readonly Color32 NotepadMarginLine = new Color32(156, 86, 78, 220);
        private static readonly Color32 NotepadWire = new Color32(142, 146, 156, 255);
        private static readonly Color32 NotepadWireShadow = new Color32(54, 56, 68, 255);
        private static readonly Color32 BallpenCore = new Color32(24, 39, 75, 255);
        private static readonly Color32 BallpenEdge = new Color32(48, 66, 108, 185);

        public static FilipinoUiSpriteSet GenerateAll()
        {
            Directory.CreateDirectory(UiArtDirectory);

            var set = new FilipinoUiSpriteSet
            {
                PanelFrame = GenerateInabelPanelFrame("UiPanelFrame", 48, 48),
                PaperSlipFrame = GeneratePaperSlipFrame("UiPaperSlipFrame", 48, 48),
                PromptPill = GeneratePromptPill("UiPromptPill", 40, 24),
                InabelDivider = GenerateInabelDivider("UiInabelDivider", 160, 9),
                SunCrest = GenerateSunCrest("UiSunCrest", 48, 48),
                BaybayinOras = GenerateBaybayinWord("Baybayin_Oras", new[] { BaybayinGlyph.O, BaybayinGlyph.Ra, BaybayinGlyph.SaVirama }),
                BaybayinSelyo = GenerateBaybayinWord("Baybayin_Selyo", new[] { BaybayinGlyph.Si, BaybayinGlyph.LaVirama, BaybayinGlyph.Yo }),
                BaybayinBantay = GenerateBaybayinWord("Baybayin_Bantay", new[] { BaybayinGlyph.Ba, BaybayinGlyph.NaVirama, BaybayinGlyph.Ta, BaybayinGlyph.YaVirama }),
                BaybayinTala = GenerateBaybayinWord("Baybayin_Tala", new[] { BaybayinGlyph.Ta, BaybayinGlyph.La }),
                BaybayinLuna = GenerateBaybayinWord("Baybayin_Luna", new[] { BaybayinGlyph.Lu, BaybayinGlyph.Na }),
                BaybayinPahinga = GenerateBaybayinWord("Baybayin_Pahinga", new[] { BaybayinGlyph.Pa, BaybayinGlyph.Hi, BaybayinGlyph.Nga }),
                BaybayinPointer = GeneratePointer("Baybayin_Pointer", 14, 14),
                StampEmpty = GenerateStampSeal("StampEmpty", 18, 18, false),
                StampCleared = GenerateStampSeal("StampCleared", 18, 18, true),
                AttentionEyeFrames = new Sprite[7],
                AttentionVignette = GenerateAttentionVignette("AttentionVignette", 128, 72),
                ObjectiveNotepad = GenerateObjectiveNotepad("UiObjectiveNotepad", 184, 124),
                BallpenStrike = GenerateBallpenStrike("UiBallpenStrike", 128, 7),
                InventorySlotNormal = GenerateInventorySlot("UiInventorySlot", 32, 32, false),
                InventorySlotSelected = GenerateInventorySlot("UiInventorySlotSelected", 32, 32, true),
                InventoryIcons = new[]
                {
                    GenerateIconClearanceForm("Icon_ClearanceForm", 24, 24),
                    GenerateIconSchoolId("Icon_SchoolId", 24, 24),
                    GenerateIconNote("Icon_Note", 24, 24),
                    GenerateIconNotebookPage("Icon_NotebookPage", 24, 24),
                    GenerateIconCoupon("Icon_Coupon", 24, 24),
                    GenerateIconOldSlip("Icon_OldSlip", 24, 24),
                    GenerateIconRelicId("Icon_RelicId", 24, 24),
                    GenerateIconHandkerchief("Icon_Handkerchief", 24, 24)
                }
            };

            for (int level = 0; level < 7; level++)
            {
                set.AttentionEyeFrames[level] = GenerateAttentionEye($"AttentionEye_{level}", 36, 24, level);
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            return set;
        }

        private static Sprite GenerateInabelPanelFrame(string name, int w, int h)
        {
            Color32[] px = CreateBlank(w, h);
            FillRect(px, w, h, 2, 2, w - 4, h - 4, VoidPanel);
            DrawRectOutline(px, w, h, 0, 0, w, h, DeepInk);
            DrawRectOutline(px, w, h, 1, 1, w - 2, h - 2, StormSlate);
            DrawRectOutline(px, w, h, 3, 3, w - 6, h - 6, VoidInner);
            DrawRectOutline(px, w, h, 4, 4, w - 8, h - 8, ShadowSlate);

            DrawInabelCorner(px, w, h, 2, 2, 1, 1);
            DrawInabelCorner(px, w, h, w - 3, 2, -1, 1);
            DrawInabelCorner(px, w, h, 2, h - 3, 1, -1);
            DrawInabelCorner(px, w, h, w - 3, h - 3, -1, -1);

            for (int x = 14; x < w - 14; x += 4)
            {
                SetPx(px, w, h, x, 2, ShadowSlate);
                SetPx(px, w, h, x, h - 3, ShadowSlate);
            }

            for (int y = 14; y < h - 14; y += 4)
            {
                SetPx(px, w, h, 2, y, ShadowSlate);
                SetPx(px, w, h, w - 3, y, ShadowSlate);
            }

            return SaveSprite(name, w, h, px, new Vector4(14f, 14f, 14f, 14f));
        }

        private static void DrawInabelCorner(Color32[] px, int w, int h, int ox, int oy, int dx, int dy)
        {
            SetPx(px, w, h, ox + dx * 2, oy + dy * 2, StormSlate);
            SetPx(px, w, h, ox + dx * 4, oy + dy * 2, StormSlate);
            SetPx(px, w, h, ox + dx * 2, oy + dy * 4, StormSlate);
            SetPx(px, w, h, ox + dx * 5, oy + dy * 3, AshSilver);
            SetPx(px, w, h, ox + dx * 3, oy + dy * 5, AshSilver);
            SetPx(px, w, h, ox + dx * 4, oy + dy * 4, BloodCrimson);
            SetPx(px, w, h, ox + dx * 6, oy + dy * 2, ShadowSlate);
            SetPx(px, w, h, ox + dx * 2, oy + dy * 6, ShadowSlate);
        }

        private static Sprite GeneratePaperSlipFrame(string name, int w, int h)
        {
            Color32[] px = CreateBlank(w, h);
            FillRect(px, w, h, 1, 1, w - 2, h - 2, DampSlipFill);
            for (int y = 8; y < h - 8; y += 6)
            {
                for (int x = 5; x < w - 5; x++)
                {
                    SetPx(px, w, h, x, y, DampSlipLine);
                }
            }

            DrawRectOutline(px, w, h, 0, 0, w, h, DeepInk);
            DrawRectOutline(px, w, h, 1, 1, w - 2, h - 2, StormSlate);
            DrawRectOutline(px, w, h, 2, 2, w - 4, h - 4, ShadowSlate);

            FillRect(px, w, h, 2, 2, 3, 3, BloodDark);
            FillRect(px, w, h, w - 5, 2, 3, 3, BloodDark);
            FillRect(px, w, h, 2, h - 5, 3, 3, BloodDark);
            FillRect(px, w, h, w - 5, h - 5, 3, 3, BloodDark);

            return SaveSprite(name, w, h, px, new Vector4(10f, 10f, 10f, 10f));
        }

        private static Sprite GeneratePromptPill(string name, int w, int h)
        {
            Color32[] px = CreateBlank(w, h);
            FillRect(px, w, h, 2, 1, w - 4, h - 2, VoidPanel);
            FillRect(px, w, h, 1, 2, w - 2, h - 4, VoidPanel);

            for (int x = 3; x < w - 3; x++)
            {
                SetPx(px, w, h, x, 0, DeepInk);
                SetPx(px, w, h, x, h - 1, DeepInk);
                SetPx(px, w, h, x, 1, StormSlate);
                SetPx(px, w, h, x, h - 2, StormSlate);
            }

            for (int y = 3; y < h - 3; y++)
            {
                SetPx(px, w, h, 0, y, DeepInk);
                SetPx(px, w, h, w - 1, y, DeepInk);
                SetPx(px, w, h, 1, y, StormSlate);
                SetPx(px, w, h, w - 2, y, StormSlate);
            }

            SetPx(px, w, h, 2, 2, BloodCrimson);
            SetPx(px, w, h, w - 3, 2, BloodCrimson);
            SetPx(px, w, h, 2, h - 3, BloodCrimson);
            SetPx(px, w, h, w - 3, h - 3, BloodCrimson);

            return SaveSprite(name, w, h, px, new Vector4(10f, 8f, 10f, 8f));
        }

        private static Sprite GenerateInabelDivider(string name, int w, int h)
        {
            Color32[] px = CreateBlank(w, h);
            int midY = h / 2;
            int midX = w / 2;

            for (int x = 4; x < w - 4; x++)
            {
                SetPx(px, w, h, x, midY, ShadowSlate);
                if (Math.Abs(x - midX) > 10 && x % 8 == 0)
                {
                    SetPx(px, w, h, x, midY - 1, StormSlate);
                    SetPx(px, w, h, x, midY + 1, StormSlate);
                    SetPx(px, w, h, x - 1, midY, StormSlate);
                    SetPx(px, w, h, x + 1, midY, StormSlate);
                }
            }

            DrawDiamond(px, w, h, midX, midY, 4, StormSlate, true);
            DrawDiamond(px, w, h, midX, midY, 2, BloodCrimson, true);
            SetPx(px, w, h, midX, midY, AshSilver);
            SetPx(px, w, h, midX - 7, midY, StormSlate);
            SetPx(px, w, h, midX + 7, midY, StormSlate);

            return SaveSprite(name, w, h, px, Vector4.zero);
        }

        private static Sprite GenerateSunCrest(string name, int w, int h)
        {
            Color32[] px = CreateBlank(w, h);
            int cx = w / 2;
            int cy = h / 2;

            for (int ray = 0; ray < 8; ray++)
            {
                float angle = ray * (Mathf.PI * 0.25f);
                float cos = Mathf.Cos(angle);
                float sin = Mathf.Sin(angle);
                for (int r = 10; r <= 21; r++)
                {
                    int x = Mathf.RoundToInt(cx + cos * r);
                    int y = Mathf.RoundToInt(cy + sin * r);
                    Color32 col = r > 17 ? ShadowSlate : AshSilver;
                    SetPx(px, w, h, x, y, col);
                    if (r < 16)
                    {
                        SetPx(px, w, h, x + Mathf.RoundToInt(-sin), y + Mathf.RoundToInt(cos), StormSlate);
                        SetPx(px, w, h, x + Mathf.RoundToInt(sin), y + Mathf.RoundToInt(-cos), StormSlate);
                    }
                }
            }

            DrawCircle(px, w, h, cx, cy, 9, StormSlate, false);
            DrawCircle(px, w, h, cx, cy, 7, VoidPanel, true);
            DrawDiamond(px, w, h, cx, cy, 4, BloodDark, true);
            DrawDiamond(px, w, h, cx, cy, 2, BloodCrimson, true);
            SetPx(px, w, h, cx, cy, AshSilver);

            return SaveSprite(name, w, h, px, Vector4.zero);
        }

        private static Sprite GeneratePointer(string name, int w, int h)
        {
            Color32[] px = CreateBlank(w, h);
            int cy = h / 2;
            for (int x = 2; x <= 11; x++)
            {
                int span = x <= 7 ? (x - 2) : (11 - x);
                for (int dy = -span; dy <= span; dy++)
                {
                    Color32 c = Math.Abs(dy) == span ? DeepInk : (x >= 5 && x <= 8 ? BloodCrimson : AshSilver);
                    SetPx(px, w, h, x, cy + dy, c);
                }
            }

            return SaveSprite(name, w, h, px, Vector4.zero);
        }

        private static Sprite GenerateStampSeal(string name, int w, int h, bool cleared)
        {
            Color32[] px = CreateBlank(w, h);
            int cx = w / 2;
            int cy = h / 2;
            Color32 outerRing = cleared ? BloodCrimson : StormSlate;
            Color32 fillCol = cleared ? BloodDark : VoidInner;

            DrawCircle(px, w, h, cx, cy, 7, fillCol, true);
            DrawCircle(px, w, h, cx, cy, 7, outerRing, false);
            DrawCircle(px, w, h, cx, cy, 8, DeepInk, false);

            if (cleared)
            {
                DrawDiamond(px, w, h, cx, cy, 3, AshSilver, true);
                SetPx(px, w, h, cx, cy, BloodCrimson);
                SetPx(px, w, h, cx - 5, cy, AshSilver);
                SetPx(px, w, h, cx + 5, cy, AshSilver);
                SetPx(px, w, h, cx, cy - 5, AshSilver);
                SetPx(px, w, h, cx, cy + 5, AshSilver);
            }
            else
            {
                DrawDiamond(px, w, h, cx, cy, 2, ShadowSlate, false);
            }

            return SaveSprite(name, w, h, px, Vector4.zero);
        }

        private static Sprite GenerateAttentionEye(string name, int w, int h, int level)
        {
            Color32[] px = CreateBlank(w, h);
            int cx = w / 2;
            int cy = h / 2;

            float openness = level switch
            {
                0 => 0f,
                1 => 0.22f,
                2 => 0.40f,
                3 => 0.62f,
                4 => 0.78f,
                5 => 0.92f,
                _ => 1.0f
            };

            if (level >= 5)
            {
                for (int ray = 0; ray < 8; ray++)
                {
                    float a = ray * (Mathf.PI * 0.25f);
                    int rx = Mathf.RoundToInt(cx + Mathf.Cos(a) * 16f);
                    int ry = Mathf.RoundToInt(cy + Mathf.Sin(a) * 10f);
                    SetPx(px, w, h, rx, ry, level == 6 ? BloodCrimson : StormSlate);
                    SetPx(px, w, h, Mathf.RoundToInt(cx + Mathf.Cos(a) * 14f), Mathf.RoundToInt(cy + Mathf.Sin(a) * 9f), BloodDark);
                }
            }

            int halfWidth = 13;
            float maxHalfHeight = 7.5f * openness;

            for (int dx = -halfWidth; dx <= halfWidth; dx++)
            {
                float nx = dx / (float)halfWidth;
                float arch = Mathf.Sqrt(Mathf.Max(0f, 1f - nx * nx));
                int topY = Mathf.RoundToInt(cy + arch * maxHalfHeight);
                int botY = Mathf.RoundToInt(cy - arch * maxHalfHeight);

                if (level == 0)
                {
                    int lidY = Mathf.RoundToInt(cy - arch * 2.2f);
                    SetPx(px, w, h, cx + dx, lidY, StormSlate);
                    SetPx(px, w, h, cx + dx, lidY - 1, DeepInk);
                    continue;
                }

                for (int y = botY; y <= topY; y++)
                {
                    Color32 col = EyeSclera;
                    if (level >= 5 && (Math.Abs(dx) > 9 || y == topY - 1))
                    {
                        col = new Color32(198, 148, 154, 255);
                    }

                    SetPx(px, w, h, cx + dx, y, col);
                }

                Color32 lidColor = level >= 5 ? BloodCrimson : AshSilver;
                SetPx(px, w, h, cx + dx, topY, lidColor);
                SetPx(px, w, h, cx + dx, botY, StormSlate);
                SetPx(px, w, h, cx + dx, topY + 1, DeepInk);
                SetPx(px, w, h, cx + dx, botY - 1, DeepInk);
            }

            if (level >= 1)
            {
                int irisRadius = level >= 5 ? 5 : 4;
                Color32 irisColor = level >= 5 ? BloodCrimson : (level >= 3 ? EyeIrisMid : FogJade);
                for (int dy = -irisRadius; dy <= irisRadius; dy++)
                {
                    for (int dx = -irisRadius; dx <= irisRadius; dx++)
                    {
                        int d2 = dx * dx + dy * dy;
                        if (d2 > irisRadius * irisRadius)
                        {
                            continue;
                        }

                        int pxX = cx + dx;
                        int pxY = cy + dy;
                        float nx = dx / (float)halfWidth;
                        float arch = Mathf.Sqrt(Mathf.Max(0f, 1f - nx * nx));
                        int topY = Mathf.RoundToInt(cy + arch * maxHalfHeight);
                        int botY = Mathf.RoundToInt(cy - arch * maxHalfHeight);
                        if (pxY <= botY || pxY >= topY)
                        {
                            continue;
                        }

                        int pupilR2 = level >= 6 ? 6 : (level >= 4 ? 4 : 3);
                        Color32 c = d2 <= pupilR2 ? DeepInk : irisColor;
                        SetPx(px, w, h, pxX, pxY, c);
                    }
                }

                if (level >= 2)
                {
                    SetPx(px, w, h, cx - 1, cy + 1, AshSilver);
                }
            }

            if (level >= 3)
            {
                SetPx(px, w, h, cx, h - 2, BloodCrimson);
                SetPx(px, w, h, cx, 1, BloodCrimson);
            }

            return SaveSprite(name, w, h, px, Vector4.zero);
        }

        private static Sprite GenerateAttentionVignette(string name, int w, int h)
        {
            Color32[] px = CreateBlank(w, h);
            float cx = (w - 1) * 0.5f;
            float cy = (h - 1) * 0.5f;

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float nx = (x - cx) / cx;
                    float ny = (y - cy) / cy;
                    float dist = Mathf.Sqrt(nx * nx + ny * ny);
                    float edge = Mathf.Clamp01((dist - 0.52f) / 0.72f);
                    byte alpha = (byte)Mathf.RoundToInt(edge * edge * 240f);
                    px[y * w + x] = new Color32(14, 4, 10, alpha);
                }
            }

            return SaveSprite(name, w, h, px, Vector4.zero, FilterMode.Bilinear);
        }

        private static Sprite GenerateObjectiveNotepad(string name, int w, int h)
        {
            Color32[] px = CreateBlank(w, h);
            int bindingHeight = 14;
            int paperTop = h - bindingHeight;

            FillRect(px, w, h, 2, 2, w - 4, paperTop - 2, NotepadPaper);
            FillRect(px, w, h, 2, 2, w - 4, 4, NotepadPaperEdge);
            FillRect(px, w, h, w - 6, 2, 4, paperTop - 2, NotepadPaperEdge);
            FillRect(px, w, h, 2, 2, 3, paperTop - 2, NotepadPaperEdge);

            for (int y = 24; y < paperTop - 8; y += 18)
            {
                for (int x = 6; x < w - 6; x++)
                {
                    SetPx(px, w, h, x, y, NotepadRuleLine);
                }
            }

            for (int y = 4; y < paperTop - 2; y++)
            {
                SetPx(px, w, h, 16, y, NotepadMarginLine);
            }

            FillRect(px, w, h, 1, paperTop, w - 2, bindingHeight - 1, NotepadBinding);
            FillRect(px, w, h, 1, paperTop, w - 2, 2, NotepadBindingDark);
            FillRect(px, w, h, 1, h - 3, w - 2, 2, NotepadBindingDark);

            for (int x = 14; x < w - 12; x += 14)
            {
                FillRect(px, w, h, x, paperTop - 3, 4, 3, DeepInk);
                FillRect(px, w, h, x + 1, paperTop - 2, 2, bindingHeight, NotepadWire);
                SetPx(px, w, h, x, h - 2, NotepadWireShadow);
                SetPx(px, w, h, x + 3, h - 2, NotepadWireShadow);
            }

            for (int i = 0; i < 8; i++)
            {
                FillRect(px, w, h, w - 3 - i, 2, 1, i + 1, NotepadPaperShadow);
            }

            DrawRectOutline(px, w, h, 1, 1, w - 2, h - 2, NotepadPaperShadow);
            DrawRectOutline(px, w, h, 0, 0, w, h, DeepInk);

            return SaveSprite(name, w, h, px, Vector4.zero);
        }

        private static Sprite GenerateBallpenStrike(string name, int w, int h)
        {
            Color32[] px = CreateBlank(w, h);
            int midY = h / 2;
            for (int x = 1; x < w - 1; x++)
            {
                float wave = Mathf.Sin(x * 0.14f) * 0.65f;
                int y = Mathf.Clamp(midY + Mathf.RoundToInt(wave), 1, h - 2);
                SetPx(px, w, h, x, y, BallpenCore);
                SetPx(px, w, h, x, y + 1, BallpenEdge);
                if (x % 3 == 0)
                {
                    SetPx(px, w, h, x, y - 1, BallpenEdge);
                }
            }

            return SaveSprite(name, w, h, px, Vector4.zero);
        }

        private static Sprite GenerateInventorySlot(string name, int w, int h, bool selected)
        {
            Color32[] px = CreateBlank(w, h);
            Color32 fill = selected ? new Color32(42, 22, 30, 246) : VoidInner;
            Color32 border = selected ? BloodCrimson : StormSlate;
            Color32 inner = selected ? AshSilver : ShadowSlate;

            FillRect(px, w, h, 2, 2, w - 4, h - 4, fill);
            DrawRectOutline(px, w, h, 0, 0, w, h, DeepInk);
            DrawRectOutline(px, w, h, 1, 1, w - 2, h - 2, border);
            DrawRectOutline(px, w, h, 2, 2, w - 4, h - 4, inner);

            if (selected)
            {
                FillRect(px, w, h, 2, 2, 3, 3, BloodCrimson);
                FillRect(px, w, h, w - 5, 2, 3, 3, BloodCrimson);
                FillRect(px, w, h, 2, h - 5, 3, 3, BloodCrimson);
                FillRect(px, w, h, w - 5, h - 5, 3, 3, BloodCrimson);
            }

            return SaveSprite(name, w, h, px, new Vector4(6f, 6f, 6f, 6f));
        }

        private static Sprite GenerateIconClearanceForm(string name, int w, int h)
        {
            Color32[] px = CreateBlank(w, h);
            FillRect(px, w, h, 4, 2, 16, 20, NotepadPaper);
            DrawRectOutline(px, w, h, 4, 2, 16, 20, DeepInk);
            for (int y = 16; y >= 8; y -= 3)
            {
                FillRect(px, w, h, 7, y, 10, 1, ShadowSlate);
            }

            DrawCircle(px, w, h, 15, 6, 3, BloodCrimson, true);
            SetPx(px, w, h, 15, 6, AshSilver);
            return SaveSprite(name, w, h, px, Vector4.zero);
        }

        private static Sprite GenerateIconSchoolId(string name, int w, int h)
        {
            Color32[] px = CreateBlank(w, h);
            FillRect(px, w, h, 10, 17, 4, 5, BloodCrimson);
            FillRect(px, w, h, 4, 4, 16, 13, AshSilver);
            DrawRectOutline(px, w, h, 4, 4, 16, 13, DeepInk);
            FillRect(px, w, h, 5, 13, 14, 3, BallpenCore);
            FillRect(px, w, h, 6, 6, 5, 6, StormSlate);
            FillRect(px, w, h, 12, 10, 6, 1, DeepInk);
            FillRect(px, w, h, 12, 8, 5, 1, ShadowSlate);
            FillRect(px, w, h, 12, 6, 4, 1, ShadowSlate);
            return SaveSprite(name, w, h, px, Vector4.zero);
        }

        private static Sprite GenerateIconNote(string name, int w, int h)
        {
            Color32[] px = CreateBlank(w, h);
            FillRect(px, w, h, 4, 4, 16, 16, NotepadPaper);
            DrawRectOutline(px, w, h, 4, 4, 16, 16, DeepInk);
            FillRect(px, w, h, 15, 15, 4, 4, NotepadPaperEdge);
            for (int y = 15; y >= 7; y -= 3)
            {
                FillRect(px, w, h, 7, y, 9, 1, BallpenCore);
            }

            return SaveSprite(name, w, h, px, Vector4.zero);
        }

        private static Sprite GenerateIconNotebookPage(string name, int w, int h)
        {
            Color32[] px = CreateBlank(w, h);
            FillRect(px, w, h, 5, 2, 14, 20, NotepadPaper);
            DrawRectOutline(px, w, h, 5, 2, 14, 20, DeepInk);
            FillRect(px, w, h, 8, 3, 1, 18, NotepadMarginLine);
            for (int y = 17; y >= 5; y -= 3)
            {
                FillRect(px, w, h, 10, y, 7, 1, BallpenCore);
            }

            return SaveSprite(name, w, h, px, Vector4.zero);
        }

        private static Sprite GenerateIconCoupon(string name, int w, int h)
        {
            Color32[] px = CreateBlank(w, h);
            FillRect(px, w, h, 3, 6, 18, 12, NotepadPaperEdge);
            DrawRectOutline(px, w, h, 3, 6, 18, 12, DeepInk);
            FillRect(px, w, h, 6, 12, 12, 2, BloodCrimson);
            FillRect(px, w, h, 6, 9, 8, 1, ShadowSlate);
            return SaveSprite(name, w, h, px, Vector4.zero);
        }

        private static Sprite GenerateIconOldSlip(string name, int w, int h)
        {
            Color32[] px = CreateBlank(w, h);
            FillRect(px, w, h, 5, 3, 14, 18, NotepadPaperEdge);
            DrawRectOutline(px, w, h, 5, 3, 14, 18, DeepInk);
            FillRect(px, w, h, 7, 15, 10, 1, BloodDark);
            FillRect(px, w, h, 7, 11, 9, 1, ShadowSlate);
            FillRect(px, w, h, 7, 7, 8, 1, ShadowSlate);
            return SaveSprite(name, w, h, px, Vector4.zero);
        }

        private static Sprite GenerateIconRelicId(string name, int w, int h)
        {
            Color32[] px = CreateBlank(w, h);
            FillRect(px, w, h, 4, 5, 16, 14, NotepadPaperEdge);
            DrawRectOutline(px, w, h, 4, 5, 16, 14, DeepInk);
            FillRect(px, w, h, 5, 15, 14, 3, BloodDark);
            FillRect(px, w, h, 6, 7, 5, 6, ShadowSlate);
            FillRect(px, w, h, 12, 11, 6, 1, DeepInk);
            FillRect(px, w, h, 12, 8, 5, 1, ShadowSlate);
            return SaveSprite(name, w, h, px, Vector4.zero);
        }

        private static Sprite GenerateIconHandkerchief(string name, int w, int h)
        {
            Color32[] px = CreateBlank(w, h);
            FillRect(px, w, h, 4, 4, 16, 16, AshSilver);
            DrawRectOutline(px, w, h, 4, 4, 16, 16, DeepInk);
            DrawRectOutline(px, w, h, 6, 6, 12, 12, StormSlate);
            SetPx(px, w, h, 11, 12, EyeSclera);
            SetPx(px, w, h, 13, 11, EyeSclera);
            SetPx(px, w, h, 12, 10, EyeSclera);
            return SaveSprite(name, w, h, px, Vector4.zero);
        }

        private enum BaybayinGlyph
        {
            O,
            Ra,
            SaVirama,
            Si,
            La,
            Lu,
            LaVirama,
            Yo,
            Ba,
            Na,
            NaVirama,
            Ta,
            YaVirama,
            Pa,
            Hi,
            Nga
        }

        private static Sprite GenerateBaybayinWord(string name, BaybayinGlyph[] glyphs)
        {
            const int glyphWidth = 10;
            const int spacing = 2;
            int w = glyphs.Length * glyphWidth + Math.Max(0, glyphs.Length - 1) * spacing + 4;
            const int h = 18;
            Color32[] px = CreateBlank(w, h);

            for (int i = 0; i < glyphs.Length; i++)
            {
                int ox = 2 + i * (glyphWidth + spacing);
                DrawBaybayinGlyph(px, w, h, ox, 3, glyphs[i]);
            }

            return SaveSprite(name, w, h, px, Vector4.zero);
        }

        private static void DrawBaybayinGlyph(Color32[] px, int w, int h, int ox, int oy, BaybayinGlyph glyph)
        {
            string[] rows = glyph switch
            {
                BaybayinGlyph.O => new[]
                {
                    "..#####...",
                    ".##...##..",
                    "......##..",
                    "...####...",
                    "......##..",
                    ".##...##..",
                    "..#####..."
                },
                BaybayinGlyph.Ra => new[]
                {
                    ".######...",
                    ".....##...",
                    "..#####...",
                    ".##.......",
                    ".##..###..",
                    "..###..##.",
                    ".......##."
                },
                BaybayinGlyph.SaVirama => new[]
                {
                    ".##..##...",
                    ".##..##...",
                    "..####....",
                    "....##....",
                    ".#####....",
                    ".##..##...",
                    ".##..##..."
                },
                BaybayinGlyph.Si => new[]
                {
                    ".##..##...",
                    ".##..##...",
                    "..####....",
                    "....##....",
                    ".#####....",
                    ".##..##...",
                    ".##..##..."
                },
                BaybayinGlyph.La => new[]
                {
                    "..####....",
                    ".##..##...",
                    ".....##...",
                    "..####....",
                    ".##..##...",
                    ".##..##...",
                    "..####...."
                },
                BaybayinGlyph.Lu => new[]
                {
                    "..####....",
                    ".##..##...",
                    ".....##...",
                    "..####....",
                    ".##..##...",
                    ".##..##...",
                    "..####...."
                },
                BaybayinGlyph.LaVirama => new[]
                {
                    "..####....",
                    ".##..##...",
                    ".....##...",
                    "..####....",
                    ".##..##...",
                    ".##..##...",
                    "..####...."
                },
                BaybayinGlyph.Yo => new[]
                {
                    ".##...##..",
                    ".##..###..",
                    "..####.##.",
                    "....##....",
                    "...##.##..",
                    "..##...##.",
                    "..##...##."
                },
                BaybayinGlyph.Ba => new[]
                {
                    "...###....",
                    "..##.##...",
                    ".##...##..",
                    ".##...##..",
                    ".##..###..",
                    "..####.##.",
                    "....##...."
                },
                BaybayinGlyph.Na => new[]
                {
                    "..#####...",
                    ".##...##..",
                    ".##.......",
                    "..#####...",
                    "......##..",
                    ".##...##..",
                    "..#####..."
                },
                BaybayinGlyph.NaVirama => new[]
                {
                    "..#####...",
                    ".##...##..",
                    ".##.......",
                    "..#####...",
                    "......##..",
                    ".##...##..",
                    "..#####..."
                },
                BaybayinGlyph.Ta => new[]
                {
                    ".#######..",
                    "....##....",
                    "..#####...",
                    ".##...##..",
                    ".##.......",
                    ".##...##..",
                    "..#####..."
                },
                BaybayinGlyph.YaVirama => new[]
                {
                    ".##...##..",
                    ".##..###..",
                    "..####.##.",
                    "....##....",
                    "...##.##..",
                    "..##...##.",
                    "..##...##."
                },
                BaybayinGlyph.Pa => new[]
                {
                    ".##...##..",
                    ".###.###..",
                    ".##.#.##..",
                    ".##...##..",
                    "..#####...",
                    "......##..",
                    "...####..."
                },
                BaybayinGlyph.Hi => new[]
                {
                    "..#####...",
                    ".##...##..",
                    "......##..",
                    "..#####...",
                    ".##.......",
                    ".##...##..",
                    "..#####..."
                },
                BaybayinGlyph.Nga => new[]
                {
                    "..#####...",
                    ".##...##..",
                    "..####....",
                    ".##..##...",
                    ".##...##..",
                    "..#####...",
                    "....##...."
                },
                _ => Array.Empty<string>()
            };

            for (int r = 0; r < rows.Length; r++)
            {
                string row = rows[r];
                int y = oy + (rows.Length - 1 - r) + 3;
                for (int c = 0; c < row.Length; c++)
                {
                    if (row[c] == '#')
                    {
                        SetPx(px, w, h, ox + c, y - 1, DeepInk);
                        SetPx(px, w, h, ox + c, y, AshSilver);
                    }
                }
            }

            bool hasTopKudlit = glyph == BaybayinGlyph.Si || glyph == BaybayinGlyph.Hi;
            bool hasBottomKudlit = glyph == BaybayinGlyph.Lu || glyph == BaybayinGlyph.Yo;
            bool hasVirama = glyph == BaybayinGlyph.SaVirama || glyph == BaybayinGlyph.LaVirama || glyph == BaybayinGlyph.NaVirama || glyph == BaybayinGlyph.YaVirama;

            if (hasTopKudlit)
            {
                FillRect(px, w, h, ox + 4, oy + 12, 2, 2, BloodCrimson);
            }

            if (hasBottomKudlit)
            {
                FillRect(px, w, h, ox + 4, oy, 2, 2, BloodCrimson);
            }

            if (hasVirama)
            {
                SetPx(px, w, h, ox + 4, oy + 1, BloodCrimson);
                SetPx(px, w, h, ox + 3, oy + 1, StormSlate);
                SetPx(px, w, h, ox + 5, oy + 1, StormSlate);
                SetPx(px, w, h, ox + 4, oy, StormSlate);
                SetPx(px, w, h, ox + 4, oy + 2, StormSlate);
            }
        }

        private static Sprite SaveSprite(string name, int w, int h, Color32[] pixels, Vector4 border, FilterMode filterMode = FilterMode.Point)
        {
            string assetPath = $"{UiArtDirectory}/{name}.png";
            var texture = new Texture2D(w, h, TextureFormat.RGBA32, false);
            texture.SetPixels32(pixels);
            texture.Apply();
            File.WriteAllBytes(assetPath, texture.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(texture);

            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
            var importer = (TextureImporter)AssetImporter.GetAtPath(assetPath);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 64f;
            importer.filterMode = filterMode;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.spriteBorder = border;
            importer.SaveAndReimport();

            return AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
        }

        private static Color32[] CreateBlank(int w, int h)
        {
            var pixels = new Color32[w * h];
            for (int i = 0; i < pixels.Length; i++)
            {
                pixels[i] = Transparent;
            }

            return pixels;
        }

        private static void SetPx(Color32[] px, int w, int h, int x, int y, Color32 color)
        {
            if (x < 0 || x >= w || y < 0 || y >= h)
            {
                return;
            }

            px[y * w + x] = color;
        }

        private static void FillRect(Color32[] px, int w, int h, int x, int y, int rw, int rh, Color32 color)
        {
            for (int py = y; py < y + rh; py++)
            {
                for (int pxX = x; pxX < x + rw; pxX++)
                {
                    SetPx(px, w, h, pxX, py, color);
                }
            }
        }

        private static void DrawRectOutline(Color32[] px, int w, int h, int x, int y, int rw, int rh, Color32 color)
        {
            for (int pxX = x; pxX < x + rw; pxX++)
            {
                SetPx(px, w, h, pxX, y, color);
                SetPx(px, w, h, pxX, y + rh - 1, color);
            }

            for (int py = y; py < y + rh; py++)
            {
                SetPx(px, w, h, x, py, color);
                SetPx(px, w, h, x + rw - 1, py, color);
            }
        }

        private static void DrawDiamond(Color32[] px, int w, int h, int cx, int cy, int radius, Color32 color, bool filled)
        {
            for (int dy = -radius; dy <= radius; dy++)
            {
                for (int dx = -radius; dx <= radius; dx++)
                {
                    int dist = Math.Abs(dx) + Math.Abs(dy);
                    if ((filled && dist <= radius) || (!filled && dist == radius))
                    {
                        SetPx(px, w, h, cx + dx, cy + dy, color);
                    }
                }
            }
        }

        private static void DrawCircle(Color32[] px, int w, int h, int cx, int cy, int radius, Color32 color, bool filled)
        {
            int r2 = radius * radius;
            int innerR2 = (radius - 1) * (radius - 1);
            for (int dy = -radius; dy <= radius; dy++)
            {
                for (int dx = -radius; dx <= radius; dx++)
                {
                    int d2 = dx * dx + dy * dy;
                    if (filled ? d2 <= r2 : (d2 <= r2 && d2 >= innerR2))
                    {
                        SetPx(px, w, h, cx + dx, cy + dy, color);
                    }
                }
            }
        }
    }
}
