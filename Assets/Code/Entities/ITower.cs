internal interface ITower : IRenderable, IGridWriter
{
    internal string GetTowerId();
    internal IDRenderUnit GetIDRenderUnit();
    internal bool ContainsUpgrade(UpgradeType up);
    internal StrategyType GetStrategy();
}
