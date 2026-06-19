using TEngine;

namespace GameLogic
{
    [EventInterface(EEventGroup.GroupUI)]
    public interface IGameFlowUI
    {
        void OnAuthLoginSuccess();
        void OnCharacterListUpdated();
        void OnEnterGameSuccess();
    }
}
