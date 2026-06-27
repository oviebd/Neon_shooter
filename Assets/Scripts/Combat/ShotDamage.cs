using System;
using System.Collections.Generic;
using UnityEngine;

namespace NeonSurvivor
{
    public enum ProceduralSpriteShape
    {
        Circle = 0,
        Capsule = 1,
        Diamond = 2,
        Triangle = 3,
        Square = 4,
        Hexagon = 5
    }

    public static class ProceduralSpriteFactory
    {
        private static readonly Dictionary<string, Sprite> Cache = new Dictionary<string, Sprite>();

        public static Sprite GetShape(ProceduralSpriteShape shape, int size = 32)
        {
            return shape switch
            {
                ProceduralSpriteShape.Capsule => GetCapsule(size, Mathf.RoundToInt(size * 1.6f)),
                ProceduralSpriteShape.Diamond => GetDiamond(size),
                ProceduralSpriteShape.Triangle => GetTriangle(size),
                ProceduralSpriteShape.Square => GetSquare(size),
                ProceduralSpriteShape.Hexagon => GetHexagon(size),
                _ => GetCircle(size)
            };
        }

        public static Sprite GetCircle(int size = 32) =>
            GetOrCreate($"circle_{size}", () => CreateCircle(size));

        public static Sprite GetCapsule(int width = 24, int height = 40) =>
            GetOrCreate($"capsule_{width}x{height}", () => CreateCapsule(width, height));

        public static Sprite GetDiamond(int size = 32) =>
            GetOrCreate($"diamond_{size}", () => CreateDiamond(size));

        public static Sprite GetTriangle(int size = 24) =>
            GetOrCreate($"triangle_{size}", () => CreateTriangle(size));

        public static Sprite GetSquare(int size = 20) =>
            GetOrCreate($"square_{size}", () => CreateSquare(size));

        public static Sprite GetHexagon(int size = 24) =>
            GetOrCreate($"hexagon_{size}", () => CreateHexagon(size));

        private static Sprite GetOrCreate(string key, Func<Sprite> factory)
        {
            if (Cache.TryGetValue(key, out Sprite cached))
            {
                return cached;
            }

            Sprite sprite = factory();
            Cache[key] = sprite;
            return sprite;
        }

        private static Sprite CreateCircle(int size)
        {
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Bilinear;
            Vector2 center = new Vector2(size * 0.5f, size * 0.5f);
            float radius = size * 0.42f;
            Fill(texture, (x, y) => Vector2.Distance(new Vector2(x, y), center) <= radius ? 1f : 0f);
            return Finalize(texture, size);
        }

        private static Sprite CreateCapsule(int width, int height)
        {
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Bilinear;
            float radius = width * 0.42f;
            Vector2 center = new Vector2(width * 0.5f, height * 0.5f);
            float halfBody = Mathf.Max(0f, center.y - radius);
            Fill(texture, (x, y) =>
            {
                float dx = Mathf.Abs(x - center.x);
                float dy = y - center.y;
                if (Mathf.Abs(dy) <= halfBody)
                {
                    return dx <= radius ? 1f : 0f;
                }

                float capCenterY = center.y + Mathf.Sign(dy) * halfBody;
                return Vector2.Distance(new Vector2(x, y), new Vector2(center.x, capCenterY)) <= radius ? 1f : 0f;
            });
            return Finalize(texture, width, height);
        }

        private static Sprite CreateDiamond(int size)
        {
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Bilinear;
            Vector2 center = new Vector2(size * 0.5f, size * 0.5f);
            float radius = size * 0.46f;
            Fill(texture, (x, y) =>
                (Mathf.Abs(x - center.x) + Mathf.Abs(y - center.y)) / radius <= 1f ? 1f : 0f);
            return Finalize(texture, size);
        }

        private static Sprite CreateTriangle(int size)
        {
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Bilinear;
            Vector2 top = new Vector2(size * 0.5f, size * 0.88f);
            Vector2 left = new Vector2(size * 0.12f, size * 0.12f);
            Vector2 right = new Vector2(size * 0.88f, size * 0.12f);
            Fill(texture, (x, y) => PointInTriangle(new Vector2(x, y), top, left, right) ? 1f : 0f);
            return Finalize(texture, size);
        }

        private static Sprite CreateSquare(int size)
        {
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Bilinear;
            int inset = Mathf.Max(1, size / 8);
            Fill(texture, (x, y) =>
                x >= inset && x < size - inset && y >= inset && y < size - inset ? 1f : 0f);
            return Finalize(texture, size);
        }

        private static Sprite CreateHexagon(int size)
        {
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Bilinear;
            Vector2 center = new Vector2(size * 0.5f, size * 0.5f);
            float radius = size * 0.44f;
            Fill(texture, (x, y) =>
            {
                Vector2 point = new Vector2(x, y) - center;
                float angle = Mathf.Atan2(point.y, point.x);
                float sector = Mathf.PI / 3f;
                float hexRadius = radius / Mathf.Cos(angle - sector * Mathf.Floor((angle + sector) / sector));
                return point.magnitude <= hexRadius ? 1f : 0f;
            });
            return Finalize(texture, size);
        }

        private static void Fill(Texture2D texture, Func<int, int, float> alphaAt)
        {
            for (int y = 0; y < texture.height; y++)
            {
                for (int x = 0; x < texture.width; x++)
                {
                    texture.SetPixel(x, y, new Color(1f, 1f, 1f, alphaAt(x, y)));
                }
            }

            texture.Apply();
        }

        private static Sprite Finalize(Texture2D texture, int width, int height = -1)
        {
            if (height < 0)
            {
                height = width;
            }

            return Sprite.Create(
                texture,
                new Rect(0f, 0f, width, height),
                new Vector2(0.5f, 0.5f),
                Mathf.Max(width, height));
        }

        private static bool PointInTriangle(Vector2 point, Vector2 a, Vector2 b, Vector2 c)
        {
            float d1 = Sign(point, a, b);
            float d2 = Sign(point, b, c);
            float d3 = Sign(point, c, a);
            bool hasNegative = d1 < 0f || d2 < 0f || d3 < 0f;
            bool hasPositive = d1 > 0f || d2 > 0f || d3 > 0f;
            return !(hasNegative && hasPositive);
        }

        private static float Sign(Vector2 p1, Vector2 p2, Vector2 p3) =>
            (p1.x - p3.x) * (p2.y - p3.y) - (p2.x - p3.x) * (p1.y - p3.y);
    }

    public readonly struct ShotDamage
    {
        public float Amount { get; }
        public bool IsCrit { get; }

        public ShotDamage(float amount, bool isCrit)
        {
            Amount = amount;
            IsCrit = isCrit;
        }
    }
}
