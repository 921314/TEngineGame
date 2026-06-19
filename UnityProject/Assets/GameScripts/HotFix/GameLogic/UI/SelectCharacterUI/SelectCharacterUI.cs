using System.Collections.Generic;
using Fantasy;
using TEngine;
using UnityEngine;
using UnityEngine.UI;
using Log = TEngine.Log;

namespace GameLogic
{
    [Window(UILayer.UI, location: "SelectCharacterUI")]
    public sealed class SelectCharacterUI : UIWindow
    {
        private readonly List<Button> m_characterButtons = new();
        private Text m_titleText = null!;
        private Transform m_panel = null!;
        private Button m_btnCreate = null!;
        private Button m_btnEnter = null!;
        private InputField m_inputName = null!;
        private CharacterInfoData? m_selected;

        protected override void ScriptGenerator()
        {
        }

        protected override void RegisterEvent()
        {
            AddUIEvent(IGameFlowUI_Event.OnCharacterListUpdated, RefreshCharacterList);
            AddUIEvent(IGameFlowUI_Event.OnEnterGameSuccess, OnEnterGameSuccess);
        }

        protected override void OnCreate()
        {
            BuildUi();
            RefreshCharacterList();
        }

        private void BuildUi()
        {
            var panel = new GameObject("Panel", typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(transform, false);
            var panelRect = panel.GetComponent<RectTransform>();
            panelRect.anchorMin = Vector2.zero;
            panelRect.anchorMax = Vector2.one;
            panelRect.offsetMin = Vector2.zero;
            panelRect.offsetMax = Vector2.zero;
            panel.GetComponent<Image>().color = new Color(0, 0, 0, 0.75f);

            m_panel = panel.transform;
            m_titleText = CreateText(m_panel, "选择角色", new Vector2(0, 220), 28);
            m_inputName = CreateInput(m_panel, "角色名", new Vector2(0, 150));
            m_btnCreate = CreateButton(m_panel, "创建战士", new Vector2(-120, 80), OnClickCreateWarrior);
            CreateButton(m_panel, "创建法师", new Vector2(120, 80), OnClickCreateWizard);
            m_btnEnter = CreateButton(m_panel, "进入游戏", new Vector2(0, -180), OnClickEnterGame);
            CreateButton(m_panel, "删除角色", new Vector2(0, -120), OnClickDeleteCharacter);
        }

        private void RefreshCharacterList()
        {
            foreach (var button in m_characterButtons)
            {
                Object.Destroy(button.gameObject);
            }

            m_characterButtons.Clear();
            var y = 20f;
            foreach (var character in GameSessionData.Characters)
            {
                var captured = character;
                var btn = CreateButton(m_panel, $"{character.Name} Lv.{character.Level}", new Vector2(0, y),
                    () => SelectCharacter(captured));
                m_characterButtons.Add(btn);
                y -= 50f;
            }

            if (GameSessionData.Characters.Count > 0)
            {
                SelectCharacter(GameSessionData.Characters[0]);
            }
        }

        private void SelectCharacter(CharacterInfoData character)
        {
            m_selected = character;
            m_titleText.text = $"已选: {character.Name}";
        }

        private void OnClickCreateWarrior() => CreateCharacter(0, 0);
        private void OnClickCreateWizard() => CreateCharacter(1, 0);

        private void CreateCharacter(uint classType, uint gender)
        {
            var name = string.IsNullOrWhiteSpace(m_inputName.text)
                ? $"Hero{GameSessionData.Characters.Count + 1}"
                : m_inputName.text;
            CharacterNetMgr.Instance.CreateCharacter(name, classType, gender).Coroutine();
        }

        private void OnClickDeleteCharacter()
        {
            if (m_selected == null)
            {
                return;
            }

            CharacterNetMgr.Instance.DeleteCharacter(m_selected.CharacterId).Coroutine();
        }

        private void OnEnterGameSuccess()
        {
            Close();
            GameModule.UI.ShowUIAsync<BattleMainUI>();
        }

        private void OnClickEnterGame()
        {
            if (m_selected == null)
            {
                Log.Warning("请先选择角色");
                return;
            }

            CharacterNetMgr.Instance.ConnectGateAndEnterGame(m_selected).Coroutine();
        }

        private static Text CreateText(Transform parent, string content, Vector2 pos, int fontSize)
        {
            var go = new GameObject("Text", typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            var rect = go.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(500, 40);
            rect.anchoredPosition = pos;
            var text = go.GetComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.text = content;
            text.fontSize = fontSize;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;
            return text;
        }

        private static InputField CreateInput(Transform parent, string placeholder, Vector2 pos)
        {
            var go = new GameObject("Input", typeof(RectTransform), typeof(Image), typeof(InputField));
            go.transform.SetParent(parent, false);
            var rect = go.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(260, 36);
            rect.anchoredPosition = pos;
            go.GetComponent<Image>().color = new Color(1, 1, 1, 0.9f);
            var input = go.GetComponent<InputField>();
            var textGo = new GameObject("Text", typeof(RectTransform), typeof(Text));
            textGo.transform.SetParent(go.transform, false);
            var text = textGo.GetComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.supportRichText = false;
            text.color = Color.black;
            var textRect = textGo.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = new Vector2(8, 4);
            textRect.offsetMax = new Vector2(-8, -4);
            input.textComponent = text;
            input.placeholder = CreateText(go.transform, placeholder, Vector2.zero, 18);
            ((Text)input.placeholder).color = new Color(0.4f, 0.4f, 0.4f);
            return input;
        }

        private static Button CreateButton(Transform parent, string label, Vector2 pos, UnityEngine.Events.UnityAction onClick)
        {
            var go = new GameObject(label, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var rect = go.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(200, 40);
            rect.anchoredPosition = pos;
            go.GetComponent<Image>().color = new Color(0.2f, 0.45f, 0.8f, 1f);
            var button = go.GetComponent<Button>();
            button.onClick.AddListener(onClick);
            CreateText(go.transform, label, Vector2.zero, 18);
            return button;
        }
    }
}
