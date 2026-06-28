using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Bestiary.Sorting;
using ThoriumMod.Buffs;
using ThoriumMod.Items.Banners;
using ThoriumMod.NPCs.BossGraniteEnergyStorm;
using ThoriumMod.Projectiles.Enemy;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs;

public class GraniteSurger : ModNPC
{
	public int counter;

	public override void SetStaticDefaults()
	{
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 6;
		BestiarySortingSystem.SetCriterion(((ModNPC)this).NPC.type, new SortAfterCriterion(ModContent.NPCType<UnstableEnergyAnomaly>()));
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][31] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][24] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][20] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][ModContent.BuffType<GraniteSurge>()] = true;
	}

	public override void SetDefaults()
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		((ModNPC)this).NPC.lifeMax = 90;
		((ModNPC)this).NPC.damage = 20;
		((ModNPC)this).NPC.defense = 10;
		((Entity)((ModNPC)this).NPC).width = 38;
		((Entity)((ModNPC)this).NPC).height = 42;
		((ModNPC)this).NPC.aiStyle = -1;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit3;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath37;
		((ModNPC)this).NPC.alpha = 40;
		((ModNPC)this).NPC.noGravity = true;
		((ModNPC)this).NPC.knockBackResist = 0.5f;
		((ModNPC)this).NPC.value = Item.buyPrice(0, 0, 5, 0);
		((ModNPC)this).Banner = ((ModNPC)this).NPC.type;
		((ModNPC)this).BannerItem = ModContent.ItemType<GraniteSurgerBanner>();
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

	public override void FindFrame(int frameHeight)
	{
		NPC nPC = ((ModNPC)this).NPC;
		nPC.frameCounter += 1.0;
		if (((ModNPC)this).NPC.frameCounter > 5.0)
		{
			counter++;
			if (counter >= 6)
			{
				counter = 0;
			}
			((ModNPC)this).NPC.frameCounter = 0.0;
		}
		((ModNPC)this).NPC.frame.Y = counter * frameHeight;
	}

	public override void PostDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		Color color = (((ModNPC)this).NPC.IsABestiaryIconDummy ? Color.White : drawColor);
		SpriteEffects effects = (SpriteEffects)(((ModNPC)this).NPC.spriteDirection >= 0);
		spriteBatch.Draw(((ModType)this).Mod.Assets.Request<Texture2D>("NPCs/GraniteSurger_Effect", (AssetRequestMode)2).Value, ((Entity)((ModNPC)this).NPC).Center - screenPos, (Rectangle?)((ModNPC)this).NPC.frame, color, ((ModNPC)this).NPC.rotation, new Vector2(19f, 18f), 1f, effects, 0f);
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
		return 0.2f;
	}

	public override bool? CanFallThroughPlatforms()
	{
		return true;
	}

	public override void AI()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		Lighting.AddLight(((Entity)((ModNPC)this).NPC).Center, 0.25f, 0.45f, 0.8f);
		NPCHelper.BatAI(((ModNPC)this).NPC, ((ModNPC)this).AIType);
		Player player = Main.player[((ModNPC)this).NPC.target];
		((ModNPC)this).NPC.ai[2] += 1f;
		if (((ModNPC)this).NPC.ai[1] == 0f)
		{
			if (((Entity)player).position.X < ((Entity)((ModNPC)this).NPC).position.X && ((Entity)((ModNPC)this).NPC).velocity.X > -8f)
			{
				((Entity)((ModNPC)this).NPC).velocity.X -= 0.3f;
			}
			if (((Entity)player).position.X > ((Entity)((ModNPC)this).NPC).position.X && ((Entity)((ModNPC)this).NPC).velocity.X < 8f)
			{
				((Entity)((ModNPC)this).NPC).velocity.X += 0.3f;
			}
			if (((Entity)player).position.Y < ((Entity)((ModNPC)this).NPC).position.Y + 200f)
			{
				if (((Entity)((ModNPC)this).NPC).velocity.Y < 0f)
				{
					if (((Entity)((ModNPC)this).NPC).velocity.Y > -4f)
					{
						((Entity)((ModNPC)this).NPC).velocity.Y -= 0.4f;
					}
				}
				else
				{
					((Entity)((ModNPC)this).NPC).velocity.Y -= 0.8f;
				}
			}
			if (((Entity)player).position.Y > ((Entity)((ModNPC)this).NPC).position.Y + 200f)
			{
				if (((Entity)((ModNPC)this).NPC).velocity.Y > 0f)
				{
					if (((Entity)((ModNPC)this).NPC).velocity.Y < 4f)
					{
						((Entity)((ModNPC)this).NPC).velocity.Y += 0.4f;
					}
				}
				else
				{
					((Entity)((ModNPC)this).NPC).velocity.Y += 0.6f;
				}
			}
		}
		if (!player.dead && ((ModNPC)this).NPC.ai[2] >= -20f && ((ModNPC)this).NPC.ai[2] % 20f == 0f && Main.netMode != 1)
		{
			IEntitySource source_FromAI = ((Entity)((ModNPC)this).NPC).GetSource_FromAI((string)null);
			Vector2 toPlayer = ((Entity)((ModNPC)this).NPC).DirectionTo(((Entity)player).Center);
			Projectile.NewProjectile(source_FromAI, ((Entity)((ModNPC)this).NPC).Center, toPlayer * 5f, ModContent.ProjectileType<GraniteAttack>(), 20, 0f, Main.myPlayer, 0f, 0f, 0f);
			if (((ModNPC)this).NPC.ai[2] >= 0f)
			{
				((ModNPC)this).NPC.ai[2] = -240f;
				((ModNPC)this).NPC.netUpdate = true;
			}
		}
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 25; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 15, 2.5f * (float)hit.HitDirection, -3f, 0, default(Color), 1.6f);
			}
			for (int i = 0; i < 5; i++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 29, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 0.6f);
			}
		}
		else
		{
			for (int j = 0; (double)j < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; j++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 15, (float)hit.HitDirection, -1f, 0, default(Color), 0.6f);
			}
		}
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		LootGlobalNPC.CommonGraniteLoot(npcLoot);
	}
}
