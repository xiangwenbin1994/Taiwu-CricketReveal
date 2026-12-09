using System;
using UnityEngine;
using UnityEngine.UI;

namespace CricketReveal
{
    internal static class Labels
    {
        private static Text[] _labels;

        public static void Show(GetQuquWindow win)
        {
            try
            {
                if (win == null || win.placeImage == null || win.cricketDate == null)
                {
                    return;
                }

                if (_labels == null || _labels.Length != win.placeImage.Length)
                {
                    _labels = new Text[win.placeImage.Length];
                }

                for (int i = 0; i < win.placeImage.Length; i++)
                {
                    Image img = win.placeImage[i];
                    if (img == null)
                    {
                        _labels[i] = null;
                        continue;
                    }

                    Text label = _labels[i];
                    if (label == null || label.transform.parent != img.transform)
                    {
                        label = Create(img, i);
                    }

                    _labels[i] = label;
                    Update(label, win, i);
                }
            }
            catch (Exception e)
            {
                Main.Log("Labels.Show failed: " + e);
            }
        }

        private static Text Create(Image img, int index)
        {
            GameObject go = new GameObject("CricketRevealLabel_" + index, typeof(RectTransform));
            go.transform.SetParent(img.transform, false);
            go.layer = img.gameObject.layer;

            RectTransform rt = (RectTransform)go.transform;
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2(0f, Config.OffsetY);

            float width = img.rectTransform != null ? img.rectTransform.rect.width : 0f;
            float height = img.rectTransform != null ? img.rectTransform.rect.height : 0f;
            rt.sizeDelta = new Vector2(Mathf.Max(width, 180f), Mathf.Max(height * 0.8f, 60f));

            Text text = go.AddComponent<Text>();
            text.font = DateFile.instance != null ? DateFile.instance.font : null;
            if (text.font == null && GetQuquWindow.instance != null && GetQuquWindow.instance.getQuquTimeText != null)
            {
                text.font = GetQuquWindow.instance.getQuquTimeText.font;
            }
            if (text.font == null && GetQuquWindow.instance != null && GetQuquWindow.instance.startTimeText != null)
            {
                text.font = GetQuquWindow.instance.startTimeText.font;
            }
            if (text.font == null)
            {
                try
                {
                    text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
                }
                catch (Exception e)
                {
                    Main.Log("Built-in font load failed: " + e.Message);
                }
                Main.Log("Warning: using built-in Arial; Chinese glyphs may be missing.");
            }

            text.fontSize = Config.FontSize;
            text.alignment = TextAnchor.MiddleCenter;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.supportRichText = true;
            text.raycastTarget = false;
            text.color = Color.white;

            Outline outline = go.AddComponent<Outline>();
            outline.effectColor = new Color(0f, 0f, 0f, 0.85f);
            outline.effectDistance = new Vector2(1.5f, -1.5f);
            outline.useGraphicAlpha = true;

            go.transform.SetAsLastSibling();
            return text;
        }

        private static void Update(Text label, GetQuquWindow win, int index)
        {
            if (label == null)
            {
                return;
            }

            int[] data;
            if (!win.cricketDate.TryGetValue(index, out data) || data == null)
            {
                label.gameObject.SetActive(false);
                return;
            }

            int colorId = data.Length > 1 ? data[1] : 0;
            int partId = data.Length > 2 ? data[2] : 0;

            if (colorId <= 0)
            {
                if (!Config.ShowEmpty)
                {
                    label.gameObject.SetActive(false);
                    return;
                }

                label.gameObject.SetActive(true);
                label.text = "无";
                label.color = CricketData.EmptyColor;
                return;
            }

            var cricketDate = DateFile.instance != null ? DateFile.instance.cricketDate : null;

            // Item quality = max(color level, part level), matching DateFile.GetItemDate(itemId, 8)
            // and the color QuquBox uses. cricketDate[3] is the game's catch-chance average,
            // not the item quality (e.g. 正黑宝石头: color 2 / part 4 -> max 4 -> six pin light blue).
            int internalGrade = CricketData.GetGrade(cricketDate, colorId, partId);
            if (internalGrade <= 0 && data.Length > 3)
            {
                // Fallback for unusual/modified data.
                internalGrade = data[3];
            }
            if (internalGrade > 9)
            {
                internalGrade = 9;
            }

            int displayGrade = CricketData.ToDisplayGrade(internalGrade);
            if (displayGrade <= 0)
            {
                // Unknown quality: show as 九品 gray rather than pretending it is best.
                displayGrade = 9;
            }

            string cricketName = CricketData.GetName(cricketDate, colorId, partId);
            if (string.IsNullOrEmpty(cricketName))
            {
                cricketName = "???";
            }

            label.gameObject.SetActive(true);

            // Use the game's own item-quality color table (the same one QuquBox uses)
            // for grades 2..9, so the colors exactly match the in-game item names
            // (e.g. 六品 light blue, 二品 orange) without guessing the mapping.
            // 九品 keeps the requested transparent gray.
            bool usedGameColor = false;
            if (internalGrade == 1)
            {
                label.text = cricketName;
                label.color = CricketData.GetGradeColor(9);
                usedGameColor = true;
            }
            else if (internalGrade >= 2 && internalGrade <= 9 && DateFile.instance != null)
            {
                try
                {
                    string colored = DateFile.instance.SetColoer(20001 + internalGrade, cricketName, false);
                    if (!string.IsNullOrEmpty(colored))
                    {
                        label.text = colored;
                        label.color = Color.white;
                        usedGameColor = true;
                    }
                }
                catch (Exception e)
                {
                    Main.Log("SetColoer failed for internal grade " + internalGrade + ": " + e.Message);
                }
            }

            if (!usedGameColor)
            {
                label.text = cricketName;
                label.color = CricketData.GetGradeColor(displayGrade);
            }

            if (Config.Debug)
            {
                int placeId = data.Length > 0 ? data[0] : -1;
                int average = data.Length > 3 ? data[3] : -1;
                Main.Log(string.Format(
                    "spot[{0}] place={1} color={2} part={3} avg={4} internal={5} display={6} name={7}",
                    index, placeId, colorId, partId, average, internalGrade, displayGrade, cricketName));
            }
        }

        public static void HideAll()
        {
            if (_labels == null)
            {
                return;
            }

            for (int i = 0; i < _labels.Length; i++)
            {
                if (_labels[i] != null)
                {
                    _labels[i].gameObject.SetActive(false);
                }
            }
        }
    }
}
