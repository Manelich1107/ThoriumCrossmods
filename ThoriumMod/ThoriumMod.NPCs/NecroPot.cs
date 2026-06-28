using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.Utilities;
using ThoriumMod.Bestiary.Sorting;
using ThoriumMod.Items.Banners;
using ThoriumMod.Items.NPCItems;
using ThoriumMod.Projectiles.Enemy;

namespace ThoriumMod.NPCs;

public class NecroPot : ModNPC
{
	private enum AIMode : byte
	{
		Idle,
		Mad,
		Angry
	}

	private AIMode AIState
	{
		get
		{
			return (AIMode)((ModNPC)this).NPC.ai[0];
		}
		set
		{
			((ModNPC)this).NPC.ai[0] = (int)value;
		}
	}

	public int ShootTimer
	{
		get
		{
			return (int)((ModNPC)this).NPC.ai[1];
		}
		set
		{
			((ModNPC)this).NPC.ai[1] = value;
		}
	}

	public override void SetStaticDefaults()
	{
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 9;
		BestiarySortingSystem.SetCriterion(((ModNPC)this).NPC.type, new SortAfterCriterion(ModContent.NPCType<RagingMinotaur>()));
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][31] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][24] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][20] = true;
	}

	public override void SetDefaults()
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModNPC)this).NPC).width = 24;
		((Entity)((ModNPC)this).NPC).height = 24;
		((ModNPC)this).NPC.damage = 50;
		((ModNPC)this).NPC.defense = 25;
		((ModNPC)this).NPC.lifeMax = 325;
		((ModNPC)this).NPC.lavaImmune = true;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit3;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath3;
		((ModNPC)this).Banner = ((ModNPC)this).NPC.type;
		((ModNPC)this).BannerItem = ModContent.ItemType<NecroPotBanner>();
		((ModNPC)this).NPC.value = Item.buyPrice(0, 0, 10, 0);
		((ModNPC)this).NPC.knockBackResist = 0.5f;
		((ModNPC)this).NPC.aiStyle = -1;
		((ModNPC)this).NPC.scale = 1f;
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[1] { (IBestiaryInfoElement)Biomes.TheDungeon });
	}

	public override void PostDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		spriteBatch.Draw(ModContent.Request<Texture2D>(((ModNPC)this).Texture + "_Glow", (AssetRequestMode)2).Value, ((Entity)((ModNPC)this).NPC).Center - screenPos, (Rectangle?)((ModNPC)this).NPC.frame, Color.White, ((ModNPC)this).NPC.rotation, new Vector2(15f, 20f), 1f, (SpriteEffects)0, 0f);
	}

	public override void FindFrame(int frameHeight)
	{
		if (AIState == AIMode.Mad || ((ModNPC)this).NPC.IsABestiaryIconDummy)
		{
			if (((ModNPC)this).NPC.frame.Y == 0)
			{
				((ModNPC)this).NPC.frame.Y = frameHeight;
			}
			else if (((ModNPC)this).NPC.frame.Y / frameHeight > 4)
			{
				((ModNPC)this).NPC.frame.Y -= frameHeight * 4;
			}
			NPC nPC = ((ModNPC)this).NPC;
			nPC.frameCounter += 1.0;
			if (((ModNPC)this).NPC.frameCounter >= 5.0)
			{
				((ModNPC)this).NPC.frameCounter = 0.0;
				((ModNPC)this).NPC.frame.Y += frameHeight;
				if (((ModNPC)this).NPC.frame.Y / frameHeight > 4)
				{
					((ModNPC)this).NPC.frame.Y = frameHeight;
				}
			}
		}
		else if (AIState == AIMode.Angry)
		{
			if (((ModNPC)this).NPC.frame.Y == 0)
			{
				((ModNPC)this).NPC.frame.Y = frameHeight * 5;
			}
			else if (((ModNPC)this).NPC.frame.Y / frameHeight <= 4)
			{
				((ModNPC)this).NPC.frame.Y += frameHeight * 4;
			}
			NPC nPC2 = ((ModNPC)this).NPC;
			nPC2.frameCounter += 1.0;
			if (((ModNPC)this).NPC.frameCounter >= 5.0)
			{
				((ModNPC)this).NPC.frameCounter = 0.0;
				((ModNPC)this).NPC.frame.Y += frameHeight;
				if (((ModNPC)this).NPC.frame.Y / frameHeight > 8)
				{
					((ModNPC)this).NPC.frame.Y = frameHeight * 5;
				}
			}
		}
		else
		{
			((ModNPC)this).NPC.frame.Y = 0;
			((ModNPC)this).NPC.frameCounter = 0.0;
		}
	}

	public override float SpawnChance(NPCSpawnInfo spawnInfo)
	{
		if (!NPC.downedPlantBoss || !Main.hardMode)
		{
			return 0f;
		}
		return SpawnCondition.DungeonNormal.Chance * 0.03f;
	}

	public override bool? DrawHealthBar(byte hbPosition, ref float scale, ref Vector2 position)
	{
		if (AIState != AIMode.Idle)
		{
			return null;
		}
		return false;
	}

	public override void AI()
	{
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		if (((ModNPC)this).NPC.target < 0 || ((ModNPC)this).NPC.target == 255 || Main.player[((ModNPC)this).NPC.target].dead)
		{
			((ModNPC)this).NPC.TargetClosest(true);
			((ModNPC)this).NPC.netUpdate = true;
		}
		Player player = Main.player[((ModNPC)this).NPC.target];
		((ModNPC)this).NPC.ShowNameOnHover = AIState != AIMode.Idle;
		((Entity)((ModNPC)this).NPC).velocity.X *= 0.9f;
		ShootTimer++;
		float distanceSQ = ((Entity)player).DistanceSQ(((Entity)((ModNPC)this).NPC).Center);
		if (distanceSQ < 202500f)
		{
			if (AIState == AIMode.Idle)
			{
				((ModNPC)this).NPC.netUpdate = true;
			}
			if (((ModNPC)this).NPC.target == Main.myPlayer)
			{
				ThoriumWorld.FakeWaterCandles++;
			}
			Lighting.AddLight(((Entity)((ModNPC)this).NPC).Center, 0.15f, 0.35f, 0.6f);
			if (distanceSQ < 50625f)
			{
				((ModNPC)this).NPC.chaseable = true;
				AIState = AIMode.Angry;
				if (ShootTimer > 0 && (ShootTimer >= 60 || ShootTimer % 20 == 0))
				{
					if (ShootTimer >= 60)
					{
						ShootTimer = -120;
					}
					if (!player.dead && Collision.CanHit(((Entity)((ModNPC)this).NPC).Center, 0, 0, ((Entity)player).Center, 0, 0) && Main.netMode != 1)
					{
						IEntitySource source_FromAI = ((Entity)((ModNPC)this).NPC).GetSource_FromAI((string)null);
						float speed = 5f;
						Vector2 velocity = Utils.SafeNormalize(((Entity)player).Center - ((Entity)((ModNPC)this).NPC).Center, -Vector2.UnitY) * speed;
						Projectile.NewProjectile(source_FromAI, ((Entity)((ModNPC)this).NPC).Center, velocity, ModContent.ProjectileType<PotWaterBolt>(), 25, 0f, Main.myPlayer, 0f, 0f, 0f);
					}
				}
			}
			else
			{
				AIState = AIMode.Mad;
			}
		}
		else
		{
			((ModNPC)this).NPC.chaseable = false;
			if (ShootTimer > 0)
			{
				ShootTimer = 0;
			}
			if (AIState != AIMode.Idle)
			{
				((ModNPC)this).NPC.netUpdate = true;
			}
			AIState = AIMode.Idle;
			((ModNPC)this).NPC.TargetClosest(true);
		}
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		if (((ModNPC)this).NPC.life <= 0)
		{
			SoundEngine.PlaySound(ref SoundID.Shatter, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
			for (int k = 0; k < 8; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 155, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 1f);
			}
			for (int i = 0; i < 8; i++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 172, 0f, -2f, 0, default(Color), 1.2f);
			}
			IEntitySource source_Death = ((Entity)((ModNPC)this).NPC).GetSource_Death((string)null);
			Gore.NewGore(source_Death, ((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).velocity, 201, 1f);
			Gore.NewGore(source_Death, ((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).velocity, 202, 1f);
		}
		else
		{
			for (int j = 0; (double)j < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; j++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 172, (float)hit.HitDirection, -1f, 0, default(Color), 1f);
			}
		}
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected O, but got Unknown
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(1508, 1, 1, 2));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<GhostlyGrapple>(), 35, 1, 1));
		((NPCLoot)(ref npcLoot)).Add((IItemDropRule)new DropBasedOnExpertMode(ItemDropRule.Common(891, 100, 1, 1), ItemDropRule.Common(891, 50, 1, 1)));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(327, 35, 1, 1));
	}

	public override void OnKill()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (Utils.NextBool(Main.rand, 192))
		{
			Projectile.NewProjectile(((Entity)((ModNPC)this).NPC).GetSource_Death((string)null), ((Entity)((ModNPC)this).NPC).Center, new Vector2(0f, -12f), 518, 0, 0f, Main.myPlayer, 0f, 0f, 0f);
		}
	}
}
