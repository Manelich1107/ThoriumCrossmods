using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.Banners;
using ThoriumMod.Items.NPCItems;
using ThoriumMod.Projectiles.Enemy;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs;

public class UFO : ModNPC
{
	public override void SetStaticDefaults()
	{
		Main.npcFrameCount[((ModNPC)this).NPC.type] = Main.npcFrameCount[63];
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][31] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][24] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][20] = true;
	}

	public override void SetDefaults()
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		((ModNPC)this).NPC.lifeMax = 60;
		((ModNPC)this).NPC.damage = 20;
		((ModNPC)this).NPC.defense = 6;
		((ModNPC)this).NPC.knockBackResist = 0.3f;
		((Entity)((ModNPC)this).NPC).width = 64;
		((Entity)((ModNPC)this).NPC).height = 38;
		((ModNPC)this).NPC.aiStyle = -1;
		((ModNPC)this).NPC.noGravity = true;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit4;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath14;
		((ModNPC)this).Banner = ((ModNPC)this).NPC.type;
		((ModNPC)this).BannerItem = ModContent.ItemType<UFOBanner>();
		((ModNPC)this).NPC.value = Item.buyPrice(0, 0, 0, 90);
		((ModNPC)this).AnimationType = 63;
	}

	public override void PostDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		((ModNPC)this).NPC.DrawLikeVanilla(spriteBatch, screenPos, Color.White * ((ModNPC)this).NPC.Opacity, ModContent.Request<Texture2D>(((ModNPC)this).Texture + "_Glow", (AssetRequestMode)2).Value);
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[1] { (IBestiaryInfoElement)Biomes.Meteor });
	}

	public override float SpawnChance(NPCSpawnInfo spawnInfo)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		if (!spawnInfo.Player.ZoneMeteor || !SpawnInfoUtils.NoInvasion(spawnInfo))
		{
			return 0f;
		}
		if (Main.hardMode)
		{
			return 0.05f;
		}
		return 0.25f;
	}

	public override bool? CanFallThroughPlatforms()
	{
		return true;
	}

	public override void AI()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0376: Unknown result type (might be due to invalid IL or missing references)
		//IL_0386: Unknown result type (might be due to invalid IL or missing references)
		//IL_039c: Unknown result type (might be due to invalid IL or missing references)
		//IL_039d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03aa: Unknown result type (might be due to invalid IL or missing references)
		NPCHelper.BatAI(((ModNPC)this).NPC, ((ModNPC)this).AIType);
		Player player = Main.player[((ModNPC)this).NPC.target];
		Lighting.AddLight(((Entity)((ModNPC)this).NPC).Center, 0.3f, 0.15f, 0.4f);
		if (((Entity)player).position.Y < ((Entity)((ModNPC)this).NPC).position.Y + 125f)
		{
			((Entity)((ModNPC)this).NPC).velocity.Y -= ((((Entity)((ModNPC)this).NPC).velocity.Y > 0f) ? 0.25f : 0.05f);
		}
		if (((Entity)player).position.Y > ((Entity)((ModNPC)this).NPC).position.Y + 125f)
		{
			((Entity)((ModNPC)this).NPC).velocity.Y += ((((Entity)((ModNPC)this).NPC).velocity.Y < 0f) ? 0.5f : 0.05f);
		}
		((ModNPC)this).NPC.rotation = ((Entity)((ModNPC)this).NPC).velocity.X * 0.05f;
		if (((ModNPC)this).NPC.ai[1] == 0f)
		{
			if (((Entity)player).position.X < ((Entity)((ModNPC)this).NPC).position.X && ((Entity)((ModNPC)this).NPC).velocity.X > -8f)
			{
				((Entity)((ModNPC)this).NPC).velocity.X -= 0.1f;
			}
			if (((Entity)player).position.X > ((Entity)((ModNPC)this).NPC).position.X && ((Entity)((ModNPC)this).NPC).velocity.X < 8f)
			{
				((Entity)((ModNPC)this).NPC).velocity.X += 0.1f;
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
		if (!player.dead && Collision.CanHit(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, ((Entity)player).position, ((Entity)player).width, ((Entity)player).height))
		{
			((ModNPC)this).NPC.ai[0] += 1f;
		}
		else
		{
			((ModNPC)this).NPC.ai[0] = 0f;
		}
		if (((ModNPC)this).NPC.ai[0] > 180f)
		{
			if (Main.netMode != 1)
			{
				IEntitySource source_FromAI = ((Entity)((ModNPC)this).NPC).GetSource_FromAI((string)null);
				Vector2 pos = default(Vector2);
				((Vector2)(ref pos))._002Ector(((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y + 10f);
				Vector2 toPlayer = ((Entity)player).DirectionFrom(pos);
				Projectile.NewProjectile(source_FromAI, pos, toPlayer * 15f, ModContent.ProjectileType<UFOBlast>(), 20, 0f, Main.myPlayer, 0f, 0f, 0f);
			}
			((ModNPC)this).NPC.ai[0] = 0f;
		}
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		if (((ModNPC)this).NPC.life <= 0)
		{
			if (Main.netMode != 2)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 1, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 1.1f);
				IEntitySource source_Death = ((Entity)((ModNPC)this).NPC).GetSource_Death((string)null);
				Gore.NewGore(source_Death, ((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("UFOGore1").Type, 1f);
				Gore.NewGore(source_Death, ((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("UFOGore1").Type, 1f);
				for (int k = 0; k < 10; k++)
				{
					Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 62, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 1.8f);
				}
			}
		}
		else
		{
			if (((ModNPC)this).NPC.ai[0] > 0f)
			{
				((ModNPC)this).NPC.ai[0] -= 30f;
			}
			for (int i = 0; (double)i < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; i++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 1, (float)hit.HitDirection, -1f, 0, default(Color), 0.6f);
			}
		}
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot)
	{
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<StrangeAlienTech>(), 3, 1, 2));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<DetachedBlaster>(), 20, 1, 1));
	}
}
