using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Bestiary.Sorting;
using ThoriumMod.Buffs;
using ThoriumMod.Items.Banners;
using ThoriumMod.NPCs.BossGraniteEnergyStorm;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs;

public class GraniteFusedSlime : ModNPC
{
	public override void SetStaticDefaults()
	{
		Main.npcFrameCount[((ModNPC)this).NPC.type] = Main.npcFrameCount[1];
		Sets.ShimmerTransformToNPC[((ModNPC)this).Type] = 676;
		ThoriumCacheHandler.RoyalGelNoAggroNPCs.Add(((ModNPC)this).NPC.type);
		BestiarySortingSystem.SetCriterion(((ModNPC)this).NPC.type, new SortAfterCriterion(ModContent.NPCType<UnstableEnergyAnomaly>()));
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][31] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][24] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][20] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][ModContent.BuffType<GraniteSurge>()] = true;
	}

	public override void SetDefaults()
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModNPC)this).NPC).width = 26;
		((Entity)((ModNPC)this).NPC).height = 20;
		((ModNPC)this).NPC.damage = 30;
		((ModNPC)this).NPC.defense = 10;
		((ModNPC)this).NPC.lifeMax = 80;
		((ModNPC)this).NPC.scale = 1.2f;
		((ModNPC)this).NPC.aiStyle = 1;
		((ModNPC)this).NPC.knockBackResist = 0.6f;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit3;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath1;
		((ModNPC)this).NPC.value = Item.buyPrice(0, 0, 5, 0);
		((ModNPC)this).Banner = ((ModNPC)this).NPC.type;
		((ModNPC)this).BannerItem = ModContent.ItemType<GraniteFusedSlimeBanner>();
		((ModNPC)this).AIType = -8;
		((ModNPC)this).AnimationType = 1;
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[1] { (IBestiaryInfoElement)Biomes.Granite });
	}

	public override Color? GetAlpha(Color drawColor)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		return new Color(255, 255, 255, 150) * 1f;
	}

	public override void PostDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		Color color = (((ModNPC)this).NPC.IsABestiaryIconDummy ? Color.White : drawColor);
		spriteBatch.Draw(((ModType)this).Mod.Assets.Request<Texture2D>("NPCs/GraniteFusedSlime_Effect", (AssetRequestMode)2).Value, ((Entity)((ModNPC)this).NPC).Center - screenPos, (Rectangle?)((ModNPC)this).NPC.frame, color, ((ModNPC)this).NPC.rotation, new Vector2(17f, 12f), 1.2f, (SpriteEffects)0, 0f);
	}

	public override void AI()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		Lighting.AddLight(((Entity)((ModNPC)this).NPC).position, 0.15f, 0.35f, 0.6f);
		if (((Entity)((ModNPC)this).NPC).velocity.Y == 0f)
		{
			((ModNPC)this).NPC.ai[0] += 1f;
		}
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 20; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 15, 2.5f * (float)hit.HitDirection, -2.5f, 255, default(Color), 1.15f);
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 37, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 1.25f);
			}
		}
		else
		{
			for (int i = 0; (double)i < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; i++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 15, (float)hit.HitDirection, -1f, 255, default(Color), 1f);
			}
		}
	}

	public override void OnHitPlayer(Player target, HurtInfo hurtInfo)
	{
		if (Main.expertMode && Utils.NextBool(Main.rand, 3))
		{
			target.AddBuff(ModContent.BuffType<GraniteSurge>(), 300, true, false);
		}
	}

	public override float SpawnChance(NPCSpawnInfo spawnInfo)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		int x = spawnInfo.SpawnTileX;
		int y = spawnInfo.SpawnTileY;
		Tile val = ((Tilemap)(ref Main.tile))[x, y];
		int tile = ((Tile)(ref val)).TileType;
		if (!SpawnInfoUtils.NormalSpawn(spawnInfo) || tile != 368 || !NPC.downedBoss3 || !SpawnInfoUtils.BelowSurface(spawnInfo))
		{
			return 0f;
		}
		return 0.4f;
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		LootGlobalNPC.CommonGraniteLoot(npcLoot);
	}
}
