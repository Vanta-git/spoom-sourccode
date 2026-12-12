using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Spoom
{
    public static class PixelArt
    {
        private static void Outline(Color32[] px, bool[] mask, int w, int h, int radius, Color32 ink)
        {
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    if (mask[y * w + x])
                        continue;
                    bool near = false;
                    for (int oy = -radius; oy <= radius && !near; oy++)
                    {
                        for (int ox = -radius; ox <= radius && !near; ox++)
                        {
                            int nx = x + ox;
                            int ny = y + oy;
                            if (nx < 0 || ny < 0 || nx >= w || ny >= h)
                                continue;
                            near = mask[ny * w + nx];
                        }
                    }
                    if (near)
                        px[y * w + x] = ink;
                }
            }
        }

        public static Color32 C32(int r, int g, int b, int a = 255)
        {
            return new Color32(
                (byte)Mathf.Clamp(r, 0, 255),
                (byte)Mathf.Clamp(g, 0, 255),
                (byte)Mathf.Clamp(b, 0, 255),
                (byte)Mathf.Clamp(a, 0, 255));
        }

        public static Color32[] Blank(int w, int h)
        {
            Color32[] tex = new Color32[w * h];
            for (int i = 0; i < tex.Length; i++)
                tex[i] = new Color32(0, 0, 0, 0);
            return tex;
        }

        public static Sprite MakeSprite(Color32[] px, int w, int h)
        {
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Point;
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.SetPixels32(px);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0f, 0f, w, h), new Vector2(0.5f, 0.5f), 100f);
        }

        public static Sprite Solid(Color32 c)
        {
            Color32[] px = new Color32[4];
            for (int i = 0; i < 4; i++)
                px[i] = c;
            return MakeSprite(px, 2, 2);
        }

        public static Sprite Square(int size, Color32 fill, Color32 edge)
        {
            Color32[] px = Blank(size, size);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    bool border = x == 0 || y == 0 || x == size - 1 || y == size - 1;
                    px[y * size + x] = border ? edge : fill;
                }
            }
            return MakeSprite(px, size, size);
        }

        public static Sprite Tracer()
        {
            int w = 11;
            int h = 30;
            Color32 hot = C32(255, 255, 252);
            Color32 core = C32(232, 232, 228);
            Color32 edge = C32(10, 10, 12);
            Color32[] px = Blank(w, h);
            bool[] body = new bool[w * h];
            int cx = w / 2;
            for (int y = 0; y < h; y++)
            {
                int half = (y <= 1 || y >= h - 2) ? 2 : 3;
                for (int x = cx - half; x <= cx + half; x++)
                    body[y * w + x] = true;
            }
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    if (!body[y * w + x])
                        continue;
                    px[y * w + x] = y > h - 6 ? hot : core;
                }
            }

            Outline(px, body, w, h, 2, edge);
            return MakeSprite(px, w, h);
        }

        public static Sprite Spark()
        {
            int w = 3;
            int h = 9;
            Color32[] px = Blank(w, h);
            Color32 hot = C32(255, 253, 242);
            Color32 warm = C32(226, 214, 190);
            for (int y = 0; y < h; y++)
            {
                px[y * w + 1] = y > h - 4 ? hot : warm;
                if (y > 0 && y < h - 1)
                {
                    px[y * w] = warm;
                    px[y * w + 2] = warm;
                }
            }
            return MakeSprite(px, w, h);
        }

        public static Sprite Pip(int size, Color32 fill, Color32 edge, Color32 core)
        {
            Color32[] px = Blank(size, size);
            int cut = Mathf.Max(2, size / 4);
            int rim = Mathf.Max(2, size / 7);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    bool corner = (x < cut && y < cut) || (x >= size - cut && y < cut)
                               || (x < cut && y >= size - cut) || (x >= size - cut && y >= size - cut);
                    if (corner)
                        continue;
                    bool edgePx = x < rim || y < rim || x >= size - rim || y >= size - rim;
                    bool hot = Mathf.Abs(x - size / 2) <= 2 && Mathf.Abs(y - size / 2) <= 2;
                    px[y * size + x] = edgePx ? edge : (hot ? core : fill);
                }
            }
            return MakeSprite(px, size, size);
        }

        public static Sprite Crosshair(int size, Color32 color, Color32 ink)
        {
            Color32[] px = Blank(size, size);
            int c = size / 2;
            int halfArm = Mathf.Max(1, Mathf.RoundToInt(size * 0.05f));
            int gap = Mathf.Max(4, Mathf.RoundToInt(size * 0.18f));
            int len = Mathf.Max(4, Mathf.RoundToInt(size * 0.23f));
            bool[] mask = new bool[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    int ax = Mathf.Abs(x - c);
                    int ay = Mathf.Abs(y - c);
                    bool armX = ay <= halfArm && ax >= gap && ax <= gap + len;
                    bool armY = ax <= halfArm && ay >= gap && ay <= gap + len;
                    bool dot = ax <= 1 && ay <= 1;
                    mask[y * size + x] = armX || armY || dot;
                }
            }
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    if (mask[y * size + x])
                        px[y * size + x] = color;
                }
            }

            Outline(px, mask, size, size, 2, ink);
            return MakeSprite(px, size, size);
        }

        public static Sprite Chevron(Color32 c)
        {
            const int w = 13;
            const int h = 11;
            string[] rows =
            {
                "..####.......",
                "...####......",
                "....####.....",
                ".....####....",
                "......####...",
                ".......####..",
                "......####...",
                ".....####....",
                "....####.....",
                "...####......",
                "..####......."
            };
            Color32[] px = Blank(w, h);
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    if (rows[y][x] == '#')
                        px[(h - 1 - y) * w + x] = c;
                }
            }
            return MakeSprite(px, w, h);
        }

        public static Sprite Ring(int size, Color32 color, float thickness)
        {
            Color32[] px = Blank(size, size);
            float c = (size - 1) * 0.5f;
            float outer = c - 0.5f;
            float inner = outer - Mathf.Max(1f, thickness);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = x - c;
                    float dy = y - c;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    if (d <= outer && d >= inner)
                        px[y * size + x] = color;
                }
            }
            return MakeSprite(px, size, size);
        }

        public static Sprite Disc(int size, Color32 fill, Color32 rim)
        {
            Color32[] px = Blank(size, size);
            float c = (size - 1) * 0.5f;
            float outer = c - 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = x - c;
                    float dy = y - c;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    if (d > outer)
                        continue;
                    px[y * size + x] = d > outer - 2f ? rim : fill;
                }
            }
            return MakeSprite(px, size, size);
        }

        public static Sprite Stroke(int w, int h)
        {
            Color32[] px = Blank(w, h);
            Color32 white = new Color32(255, 255, 255, 255);
            for (int x = 0; x < w; x++)
            {
                if ((x > w * 0.46f && x < w * 0.46f + 3f) || (x > w * 0.81f && x < w * 0.81f + 2f))
                    continue;
                int drift = x * 2 / w;
                int thick = 3 + ((x / 37) & 1);
                if (x < 5 || x >= w - 5)
                    thick = 1;
                int y0 = (h - thick) / 2 + drift;
                for (int y = y0; y < y0 + thick && y < h; y++)
                    px[y * w + x] = white;
            }
            return MakeSprite(px, w, h);
        }
    }

    public static class PixelFont
    {
        public const int GlyphW = 7;
        public const int GlyphH = 9;

        public const int Advance = 7;

        private static readonly Dictionary<char, string[]> Rows = new Dictionary<char, string[]>
        {
            { ' ', S("00000/00000/00000/00000/00000/00000/00000") },
            { '!', S("00100/00100/00100/00100/00100/00000/00100") },
            { '%', S("11001/11010/00010/00100/01000/01011/10011") },
            { '-', S("00000/00000/00000/11111/00000/00000/00000") },
            { '+', S("00000/00100/00100/11111/00100/00100/00000") },
            { '.', S("00000/00000/00000/00000/00000/01100/01100") },
            { ',', S("00000/00000/00000/00000/01100/01100/00100") },
            { '/', S("00001/00001/00010/00100/01000/10000/10000") },
            { ':', S("00000/01100/01100/00000/01100/01100/00000") },
            { '?', S("01110/10001/00001/00010/00100/00000/00100") },
            { '*', S("00000/10101/01110/11111/01110/10101/00000") },
            { '0', S("01110/10001/10011/10101/11001/10001/01110") },
            { '1', S("00100/01100/00100/00100/00100/00100/01110") },
            { '2', S("01110/10001/00001/00010/00100/01000/11111") },
            { '3', S("11111/00010/00100/00010/00001/10001/01110") },
            { '4', S("00010/00110/01010/10010/11111/00010/00010") },
            { '5', S("11111/10000/11110/00001/00001/10001/01110") },
            { '6', S("00110/01000/10000/11110/10001/10001/01110") },
            { '7', S("11111/00001/00010/00100/01000/01000/01000") },
            { '8', S("01110/10001/10001/01110/10001/10001/01110") },
            { '9', S("01110/10001/10001/01111/00001/00010/01100") },
            { 'A', S("01110/10001/10001/11111/10001/10001/10001") },
            { 'B', S("11110/10001/10001/11110/10001/10001/11110") },
            { 'C', S("01110/10001/10000/10000/10000/10001/01110") },
            { 'D', S("11110/10001/10001/10001/10001/10001/11110") },
            { 'E', S("11111/10000/10000/11110/10000/10000/11111") },
            { 'F', S("11111/10000/10000/11110/10000/10000/10000") },
            { 'G', S("01110/10001/10000/10111/10001/10001/01111") },
            { 'H', S("10001/10001/10001/11111/10001/10001/10001") },
            { 'I', S("01110/00100/00100/00100/00100/00100/01110") },
            { 'J', S("00111/00010/00010/00010/00010/10010/01100") },
            { 'K', S("10001/10010/10100/11000/10100/10010/10001") },
            { 'L', S("10000/10000/10000/10000/10000/10000/11111") },
            { 'M', S("10001/11011/10101/10101/10001/10001/10001") },
            { 'N', S("10001/11001/10101/10011/10001/10001/10001") },
            { 'O', S("01110/10001/10001/10001/10001/10001/01110") },
            { 'P', S("11110/10001/10001/11110/10000/10000/10000") },
            { 'Q', S("01110/10001/10001/10001/10101/10010/01101") },
            { 'R', S("11110/10001/10001/11110/10100/10010/10001") },
            { 'S', S("01111/10000/10000/01110/00001/00001/11110") },
            { 'T', S("11111/00100/00100/00100/00100/00100/00100") },
            { 'U', S("10001/10001/10001/10001/10001/10001/01110") },
            { 'V', S("10001/10001/10001/10001/10001/01010/00100") },
            { 'W', S("10001/10001/10001/10101/10101/11011/10001") },
            { 'X', S("10001/10001/01010/00100/01010/10001/10001") },
            { 'Y', S("10001/10001/01010/00100/00100/00100/00100") },
            { 'Z', S("11111/00001/00010/00100/01000/10000/11111") }
        };

        private static string[] S(string rows)
        {
            return rows.Split('/');
        }

        private static readonly Dictionary<char, Sprite> Cache = new Dictionary<char, Sprite>();

        public static Sprite Glyph(char c)
        {
            c = char.ToUpperInvariant(c);
            Sprite cached;
            if (Cache.TryGetValue(c, out cached))
                return cached;

            string[] rows;
            if (!Rows.TryGetValue(c, out rows))
                Rows.TryGetValue('?', out rows);

            Color32[] px = PixelArt.Blank(GlyphW, GlyphH);
            for (int y = 0; y < GlyphH; y++)
            {
                for (int x = 0; x < GlyphW; x++)
                {
                    int gx = x - 1;
                    int gy = y - 1;
                    bool on = gx >= 0 && gx < 5 && gy >= 0 && gy < 7 && rows[6 - gy][gx] == '1';
                    if (on)
                    {
                        px[y * GlyphW + x] = new Color32(255, 255, 255, 255);
                        continue;
                    }
                    bool near = false;
                    for (int dy = -1; dy <= 1 && !near; dy++)
                    {
                        for (int dx = -1; dx <= 1; dx++)
                        {
                            int nx = gx + dx;
                            int ny = gy + dy;
                            if (nx >= 0 && nx < 5 && ny >= 0 && ny < 7 && rows[6 - ny][nx] == '1')
                            {
                                near = true;
                                break;
                            }
                        }
                    }
                    if (near)
                        px[y * GlyphW + x] = new Color32(0, 0, 0, 255);
                }
            }

            Sprite sprite = PixelArt.MakeSprite(px, GlyphW, GlyphH);
            Cache[c] = sprite;
            return sprite;
        }
    }

    public class PixelLabel
    {
        public readonly RectTransform rect;
        private readonly float scale;
        private readonly List<Image> cells = new List<Image>();
        private Color color;
        private string text = null;
        private float usedEff = -1f;
        private float[] jitter;

        public float maxWidth = 0f;

        public PixelLabel(string name, Transform parent, float scale, Color color)
        {
            this.scale = scale;
            this.color = color;
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer));
            rect = go.GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.localScale = Vector3.one;
            Set("");
        }

        public GameObject gameObject
        {
            get { return rect.gameObject; }
        }

        public void SetColor(Color c)
        {
            color = c;
            for (int i = 0; i < cells.Count; i++)
                cells[i].color = c;
        }

        public void SetJitter(float[] offsets)
        {
            jitter = offsets;
            string current = text;
            text = null;
            if (current != null)
                Set(current);
        }

        public void Set(string value)
        {
            if (value == null)
                value = "";
            value = value.ToUpperInvariant();

            float gw = PixelFont.GlyphW * scale;
            float adv = PixelFont.Advance * scale;
            float natural = value.Length > 0 ? (value.Length - 1) * adv + gw : 0f;
            float eff = scale;
            if (maxWidth > 1f && natural > maxWidth)
                eff = Mathf.Max(1f, Mathf.Floor(scale * maxWidth / natural));

            if (text != null && value.Equals(text, StringComparison.Ordinal)
                && Mathf.Approximately(eff, usedEff))
                return;

            text = value;
            usedEff = eff;

            adv = PixelFont.Advance * eff;
            gw = PixelFont.GlyphW * eff;
            float gh = PixelFont.GlyphH * eff;
            float width = value.Length > 0 ? (value.Length - 1) * adv + gw : 0f;
            rect.sizeDelta = new Vector2(width, gh);

            for (int i = 0; i < value.Length; i++)
            {
                if (i >= cells.Count)
                {
                    GameObject go = new GameObject("g", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                    RectTransform rt = go.GetComponent<RectTransform>();
                    rt.SetParent(rect, false);
                    rt.anchorMin = new Vector2(0.5f, 0.5f);
                    rt.anchorMax = new Vector2(0.5f, 0.5f);
                    rt.pivot = new Vector2(0.5f, 0.5f);
                    Image img = go.GetComponent<Image>();
                    img.raycastTarget = false;
                    cells.Add(img);
                }

                Image cell = cells[i];
                cell.sprite = PixelFont.Glyph(value[i]);
                cell.color = color;
                cell.rectTransform.sizeDelta = new Vector2(gw, gh);
                float dy = jitter != null && i < jitter.Length ? jitter[i] : 0f;
                float x = -width * 0.5f + gw * 0.5f + i * adv;
                cell.rectTransform.anchoredPosition = new Vector2(x, dy);
                cell.gameObject.SetActive(true);
            }

            for (int i = value.Length; i < cells.Count; i++)
                cells[i].gameObject.SetActive(false);
        }
    }

    public static class PixelUi
    {
        public static Image NewImage(string name, Transform parent, Sprite sprite, Color color)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            rt.localScale = Vector3.one;
            Image img = go.GetComponent<Image>();
            img.sprite = sprite;
            img.color = color;
            img.raycastTarget = false;
            return img;
        }

        public static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        public static void Place(RectTransform rt, Vector2 anchor, Vector2 pivot, Vector2 offset, Vector2 size)
        {
            rt.anchorMin = anchor;
            rt.anchorMax = anchor;
            rt.pivot = pivot;
            rt.anchoredPosition = offset;
            rt.sizeDelta = size;
        }
    }
}
