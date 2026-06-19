using UnityEngine;
using UnityEngine.UI;
using TEngine;

namespace GameLogic
{
    [Window(UILayer.UI, location: "BattleMainUI")]
    public class BattleMainUI : UIWindow
    {
        private RectTransform _rectContainer = null!;
        private GameObject _itemTouch = null!;
        private MapWorldView? _mapWorldView;
        private MapInputController? _mapInputController;

        protected override void ScriptGenerator()
        {
            _rectContainer = FindChildComponent<RectTransform>("m_rectContainer");
            _itemTouch = FindChild("m_rectContainer/m_itemTouch").gameObject;
        }

        protected override void RegisterEvent()
        {
            AddUIEvent(IGameFlowUI_Event.OnEnterGameSuccess, OnEnterGameSuccess);
        }

        protected override void OnCreate()
        {
            SetupMapView();
        }

        private void SetupMapView()
        {
            var viewGo = new GameObject("MapWorldView");
            viewGo.transform.SetParent(_rectContainer, false);
            _mapWorldView = viewGo.AddComponent<MapWorldView>();
            _mapWorldView.Initialize(_rectContainer);
            _mapInputController = viewGo.AddComponent<MapInputController>();
            if (_itemTouch != null)
            {
                var touch = _itemTouch.AddComponent<TouchInputController>();
                if (_itemTouch.GetComponent<UnityEngine.UI.Image>() == null)
                {
                    _itemTouch.AddComponent<UnityEngine.UI.Image>().color = new Color(1, 1, 1, 0.01f);
                }
            }

            var hint = new GameObject("Hint", typeof(RectTransform), typeof(Text));
            hint.transform.SetParent(transform, false);
            var rect = hint.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0, 0);
            rect.anchorMax = new Vector2(1, 0);
            rect.pivot = new Vector2(0.5f, 0);
            rect.sizeDelta = new Vector2(0, 36);
            rect.anchoredPosition = new Vector2(0, 8);
            var text = hint.GetComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = 16;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;
            text.text = "WASD 移动 | Shift 奔跑 | 空格 攻击";
        }

        private void OnEnterGameSuccess()
        {
            if (GameSessionData.CurrentMap != null)
            {
                _mapWorldView?.BuildMap(GameSessionData.CurrentMap);
            }

            if (GameSessionData.SelfObject != null)
            {
                _mapWorldView?.SyncSelf(GameSessionData.SelfObject);
            }
        }
    }
}
