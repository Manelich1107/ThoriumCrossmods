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
using ThoriumMod.Items.Depths;
using ThoriumMod.Projectiles.Enemy;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs.Contracts;

public class BlueHag : HagBase
{
	public override int TeleportAndDeathDust => 113;

	public override int AttackDust => 29;

	public override int HeadGore => ((ModType)this).Mod.Find<ModGore>("HagBlueHeadGore").Type;

	public override int DeathDustAlpha => 0;

	public override SoundStyle? AttackSound => SoundID.Item43;

	public override Vector3 LightColor => new Vector3(0.1f, 0.1f, 0.3f);

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[1] { (IBestiaryInfoElement)Biomes.Ocean });
	}

	public override void Shoot(IEntitySource source, Player player)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		Projectile.NewProjectile(source, ((Entity)player).Center.X, ((Entity)player).Center.Y - 30f, 0f, -0.35f, ModContent.ProjectileType<HagGlobule>(), 25, 0f, Main.myPlayer, 0f, 0f, 0f);
	}

	public override float SpawnChance(NPCSpawnInfo spawnInfo)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (!NPC.downedBoss2 || !SpawnInfoUtils.NormalSpawn(spawnInfo) || spawnInfo.PlayerSafe)
		{
			return 0f;
		}
		return SpawnCondition.OceanMonster.Chance * 0.0035f;
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		((NPCLoot)(ref npcLoot)).Add((IItemDropRule)new DropBasedOnExpertMode(ItemDropRule.Common(275, 1, 2, 4), ItemDropRule.Common(275, 1, 4, 8)));
		((NPCLoot)(ref npcLoot)).Add((IItemDropRule)new DropBasedOnExpertMode(ItemDropRule.Common(ModContent.ItemType<Aquaite>(), 3, 2, 5), ItemDropRule.Common(ModContent.ItemType<Aquaite>(), 3, 5, 10)));
	}
}
