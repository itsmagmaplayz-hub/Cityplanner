namespace CtyPlan2
{
    public enum ViewMode
    {
        Normal,
        Ground,    // bridges semi-transparent, tunnels hidden
        Bridge,    // bridges highlighted, others semi-transparent, tunnels hidden
        Tunnel     // tunnels visible, others hidden
    }
}
