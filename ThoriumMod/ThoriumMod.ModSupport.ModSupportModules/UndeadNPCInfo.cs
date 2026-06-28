namespace ThoriumMod.ModSupport.ModSupportModules;

public struct UndeadNPCInfo(int npcType, bool excludeDeathAnim)
{
	public int npcType = npcType;

	public bool excludeDeathAnim = excludeDeathAnim;
}
