using Terraria.ModLoader;

namespace ThoriumMod.Scenes;

/// <summary>
/// Base class for all thorium boss scenes (usually used for non-NPC.boss bosses)
/// </summary>
public abstract class BossSceneBase<T> : EventSceneBase<T> where T : ModSceneEffect
{
	public override SceneEffectPriority Priority => (SceneEffectPriority)6;
}
