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

public class GreenHag : HagBase
{
	public override int TeleportAndDeathDust => 157;

	public override int AttackDust => 44;

	public override int HeadGore => ((ModType)this).Mod.Find<ModGore>("HagGreenHeadGore").Type;

	public override int DeathDustAlpha => 0;

	public override SoundStyle? AttackSound => SoundID.Item43;

	public override Vector3 LightColor => new Vector3(0.1f, 0.3f, 0.1f);

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[1] { (IBestiaryInfoElement)Biomes.UndergroundJungle });
	}

	public override void Shoot(IEntitySource source, Player player)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < 2; i++)
		{
			int dir = ((i == 0) ? 1 : (-1));
			Projectile.NewProjectile(source, ((Entity)player).Center.X + (float)(dir * 50), ((Entity)player).Center.Y + 20f, 0f, -5.5f, ModContent.ProjectileType<GreenHagPro1>(), 25, 0f, Main.myPlayer, 0f, 0f, 0f);
		}
	}

	public override float SpawnChance(NPCSpawnInfo spawnInfo)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		int x = spawnInfo.SpawnTileX;
		int y = spawnInfo.SpawnTileY;
		Tile val = ((Tilemap)(ref Main.tile))[x, y];
		int tile = ((Tile)(ref val)).TileType;
		if (!NPC.downedBoss2 || tile != 60 || !SpawnInfoUtils.NormalSpawn(spawnInfo) || spawnInfo.PlayerSafe || !SpawnInfoUtils.BelowSurface(spawnInfo))
		{
			return 0f;
		}
		return 0.0035f;
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		((NPCLoot)(ref npcLoot)).Add((IItemDropRule)new DropBasedOnExpertMode(ItemDropRule.Common(331, 1, 1, 3), ItemDropRule.Common(331, 1, 2, 6)));
		((NPCLoot)(ref npcLoot)).Add((IItemDropRule)new DropBasedOnExpertMode(ItemDropRule.Common(209, 3, 1, 1), ItemDropRule.Common(209, 3, 1, 2)));
	}
}
