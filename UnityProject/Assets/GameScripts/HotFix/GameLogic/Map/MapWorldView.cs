using System.Collections.Generic;
using Fantasy;
using GameLogic.Map;
using UnityEngine;
using TEngine;

namespace GameLogic
{
    /// <summary>
    /// 占位地图与实体渲染（彩色方块），进游戏后由 BattleMainUI 挂载。
    /// </summary>
    public sealed class MapWorldView : MonoBehaviour
    {
        public static MapWorldView? Instance { get; private set; }

        private const float CellSize = 0.32f;
        private readonly MapLoader m_mapLoader = new();
        private readonly Dictionary<uint, GameObject> m_objectViews = new();
        private Transform m_mapRoot = null!;
        private Transform m_objectRoot = null!;
        private Camera m_worldCamera = null!;

        private void Awake()
        {
            Instance = this;
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        public void Initialize(RectTransform host)
        {
            var root = new GameObject("MapWorldRoot");
            root.transform.SetParent(host, false);
            m_mapRoot = new GameObject("Tiles").transform;
            m_mapRoot.SetParent(root.transform, false);
            m_objectRoot = new GameObject("Objects").transform;
            m_objectRoot.SetParent(root.transform, false);

            var cameraGo = new GameObject("MapCamera");
            cameraGo.transform.SetParent(root.transform, false);
            m_worldCamera = cameraGo.AddComponent<Camera>();
            m_worldCamera.orthographic = true;
            m_worldCamera.orthographicSize = 6f;
            m_worldCamera.clearFlags = CameraClearFlags.SolidColor;
            m_worldCamera.backgroundColor = new Color(0.08f, 0.1f, 0.12f);
            m_worldCamera.depth = 0;
        }

        public void BuildMap(G2C_MapInfo mapInfo)
        {
            ClearChildren(m_mapRoot);
            m_mapLoader.LoadPlaceholder((int)mapInfo.Width, (int)mapInfo.Height);
            for (var x = 0; x < m_mapLoader.Width; x++)
            {
                for (var y = 0; y < m_mapLoader.Height; y++)
                {
                    var tile = GameObject.CreatePrimitive(PrimitiveType.Quad);
                    tile.transform.SetParent(m_mapRoot, false);
                    tile.transform.localPosition = new Vector3(x * CellSize, -y * CellSize, 0);
                    tile.transform.localScale = Vector3.one * (CellSize * 0.95f);
                    var renderer = tile.GetComponent<Renderer>();
                    renderer.material = new Material(Shader.Find("Sprites/Default"));
                    renderer.material.color = m_mapLoader.IsWalkable(x, y)
                        ? new Color(0.22f, 0.35f, 0.2f)
                        : new Color(0.15f, 0.15f, 0.18f);
                    Object.Destroy(tile.GetComponent<Collider>());
                }
            }

            FocusCamera((int)mapInfo.Width / 2, (int)mapInfo.Height / 2);
        }

        public void SyncSelf(MapObjectData self)
        {
            SpawnOrUpdate(self);
            FocusCamera(self.PosX, self.PosY);
        }

        public void SpawnOrUpdate(MapObjectData data)
        {
            if (!m_objectViews.TryGetValue(data.ObjectId, out var view))
            {
                view = GameObject.CreatePrimitive(PrimitiveType.Cube);
                view.transform.SetParent(m_objectRoot, false);
                view.transform.localScale = Vector3.one * (CellSize * 0.7f);
                Object.Destroy(view.GetComponent<Collider>());
                m_objectViews[data.ObjectId] = view;
            }

            view.transform.localPosition = ToWorldPos(data.PosX, data.PosY);
            var renderer = view.GetComponent<Renderer>();
            renderer.material = new Material(Shader.Find("Sprites/Default"));
            renderer.material.color = GetObjectColor(data);
            view.name = $"{data.ObjectType}_{data.ObjectId}";
        }

        public void RemoveObject(uint objectId)
        {
            if (!m_objectViews.TryGetValue(objectId, out var view))
            {
                return;
            }

            m_objectViews.Remove(objectId);
            Object.Destroy(view);
        }

        public void MoveObject(uint objectId, int posX, int posY, uint direction)
        {
            if (!m_objectViews.TryGetValue(objectId, out var view))
            {
                return;
            }

            view.transform.localPosition = ToWorldPos(posX, posY);
            view.transform.rotation = Quaternion.Euler(0, 0, direction * 45f);
        }

        public void PlayAttack(uint objectId, uint direction)
        {
            if (!m_objectViews.TryGetValue(objectId, out var view))
            {
                return;
            }

            view.transform.localScale = Vector3.one * (CellSize * 0.85f);
        }

        public void UpdateHp(uint objectId, uint hp)
        {
            if (!m_objectViews.TryGetValue(objectId, out var view))
            {
                return;
            }

            var renderer = view.GetComponent<Renderer>();
            var color = renderer.material.color;
            color.g = Mathf.Clamp01(hp / 100f);
            renderer.material.color = color;
        }

        public void PlayDied(uint objectId)
        {
            if (!m_objectViews.TryGetValue(objectId, out var view))
            {
                return;
            }

            view.transform.localScale = Vector3.one * (CellSize * 0.2f);
            var renderer = view.GetComponent<Renderer>();
            renderer.material.color = Color.gray;
        }

        private Vector3 ToWorldPos(int x, int y) => new(x * CellSize, -y * CellSize, -0.1f);

        private void FocusCamera(int x, int y)
        {
            if (m_worldCamera == null)
            {
                return;
            }

            var pos = ToWorldPos(x, y);
            m_worldCamera.transform.position = new Vector3(pos.x, pos.y, -10f);
        }

        private static Color GetObjectColor(MapObjectData data)
        {
            return data.ObjectType switch
            {
                1 => new Color(0.2f, 0.55f, 0.95f),
                2 => new Color(0.9f, 0.25f, 0.2f),
                3 => new Color(0.95f, 0.85f, 0.2f),
                _ => Color.white,
            };
        }

        private static void ClearChildren(Transform root)
        {
            for (var i = root.childCount - 1; i >= 0; i--)
            {
                Object.Destroy(root.GetChild(i).gameObject);
            }
        }
    }
}
