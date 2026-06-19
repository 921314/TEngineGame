namespace GameLogic
{
    public sealed partial class DataCenterSys
    {
        partial void InitModule()
        {
            RegisterModule(LoginNetMgr.Instance);
            RegisterModule(CharacterNetMgr.Instance);
            RegisterModule(MapNetMgr.Instance);
            RegisterModule(ActorViewController.Instance);
        }

        public void RegisterModule(IDataCenterModule module)
        {
            if (m_dataCenterModuleList.Contains(module))
            {
                return;
            }

            module.OnInit();
            m_dataCenterModuleList.Add(module);
        }
    }
}
