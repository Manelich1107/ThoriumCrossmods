using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.NPCs.BossThePrimordials;

namespace ThoriumMod.Scenes;

public class DreamEaterScene : ModSceneEffect
{
	public override SceneEffectPriority Priority => (SceneEffectPriority)8;

	public override bool IsSceneEffectActive(Player player)
	{
		return NPC.npcsFoundForCheckActive[ModContent.NPCType<DreamEater>()];
	}

	public override void SpecialVisuals(Player player, bool isActive)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		player.ManageSpecialBiomeVisuals("ThoriumMod:DreamEater", isActive, default(Vector2));
	}
}
