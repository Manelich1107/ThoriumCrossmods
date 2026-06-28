using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Enemy;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs.Contracts;

public class CyanHag : HagBase
{
	public override int TeleportAndDeathDust => 176;

	public override int AttackDust => 111;

	public override int HeadGore => ((ModType)this).Mod.Find<ModGore>("HagCyanHeadGore").Type;

	public override int DeathDustAlpha => 125;

	public override SoundStyle? AttackSound => SoundID.Item45;

	public override Vector3 LightColor => new Vector3(0.1f, 0.2f, 0.2f);

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[1] { (IBestiaryInfoElement)Biomes.Sky });
	}

	public override void Shoot(IEntitySource source, Player player)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		Projectile.NewProjectile(source, ((Entity)player).Center.X, ((Entity)player).Center.Y + 8f, 0f, 0f, ModContent.ProjectileType<CyanHagPro>(), 25, 0f, Main.myPlayer, 0f, 0f, 0f);
	}

	public override float SpawnChance(NPCSpawnInfo spawnInfo)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		if (!NPC.downedBoss2 || !spawnInfo.Sky || !SpawnInfoUtils.NormalSpawn(spawnInfo) || spawnInfo.PlayerSafe)
		{
			return 0f;
		}
		return 0.004f;
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		((NPCLoot)(ref npcLoot)).Add((IItemDropRule)new DropBasedOnExpertMode(ItemDropRule.Common(751, 1, 3, 5), ItemDropRule.Common(751, 1, 8, 15)));
		((NPCLoot)(ref npcLoot)).Add((IItemDropRule)new DropBasedOnExpertMode(ItemDropRule.Common(320, 3, 1, 3), ItemDropRule.Common(320, 3, 2, 5)));
	}
}
