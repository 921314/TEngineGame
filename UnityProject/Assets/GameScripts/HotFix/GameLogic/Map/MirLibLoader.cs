using System.Collections.Generic;
using UnityEngine;

namespace GameLogic.Map
{
    /// <summary>
    /// MLibrary 资源加载骨架（占位阶段返回纯色纹理，后期对接 YooAsset/.Lib）。
    /// </summary>
    public sealed class MirLibLoader
    {
        private readonly Dictionary<string, Texture2D> m_placeholderCache = new();

        public Texture2D GetPlaceholder(string key, Color color)
        {
            if (m_placeholderCache.TryGetValue(key, out var texture))
            {
                return texture;
            }

            texture = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            texture.SetPixel(0, 0, color);
            texture.Apply();
            m_placeholderCache[key] = texture;
            return texture;
        }

        public void Clear()
        {
            foreach (var texture in m_placeholderCache.Values)
            {
                Object.Destroy(texture);
            }

            m_placeholderCache.Clear();
        }
    }
}
