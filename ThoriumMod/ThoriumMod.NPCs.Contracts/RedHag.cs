using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.Utilities;
using ThoriumMod.Projectiles.Minions;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs.Contracts;

public class RedHag : HagBase
{
	public override int TeleportAndDeathDust => 6;

	public override int AttackDust => 6;

	public override int HeadGore => ((ModType)this).Mod.Find<ModGore>("HagRedHeadGore").Type;

	public override int DeathDustAlpha => 150;

	public override SoundStyle? AttackSound => SoundID.Item42;

	public override Vector3 LightColor => new Vector3(0.3f, 0.1f, 0.1f);

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[1] { (IBestiaryInfoElement)Biomes.TheUnderworld });
	}

	public override void Shoot(IEntitySource source, Player player)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		Vector2 toPlayer = ((Entity)((ModNPC)this).NPC).DirectionTo(((Entity)player).Center);
		Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center, toPlayer * 14f, ModContent.ProjectileType<FieryTotemHostilePro>(), 25, 0f, Main.myPlayer, 0f, 0f, 0f);
	}

	public override float SpawnChance(NPCSpawnInfo spawnInfo)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		if (SpawnInfoUtils.DontDigUpStartingIsland(spawnInfo) || !NPC.downedBoss2 || !Main.hardMode)
		{
			return 0f;
		}
		return SpawnCondition.Underworld.Chance * 0.0035f;
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		((NPCLoot)(ref npcLoot)).Add((IItemDropRule)new DropBasedOnExpertMode(ItemDropRule.Common(173, 1, 3, 5), ItemDropRule.Common(173, 1, 5, 10)));
		((NPCLoot)(ref npcLoot)).Add((IItemDropRule)new DropBasedOnExpertMode(ItemDropRule.Common(174, 3, 3, 5), ItemDropRule.Common(174, 3, 4, 6)));
	}
}
