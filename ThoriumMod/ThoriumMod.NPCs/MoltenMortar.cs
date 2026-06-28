using System;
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
using Terraria.ModLoader.Utilities;
using ThoriumMod.Bestiary.Sorting;
using ThoriumMod.Items.Banners;
using ThoriumMod.Items.Consumable;
using ThoriumMod.Items.SummonItems;
using ThoriumMod.Projectiles.Enemy;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs;

public class MoltenMortar : ModNPC
{
	public int counter;

	public bool ready;

	public override void SetStaticDefaults()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 5;
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.Position = new Vector2(6f, 0f);
		value.Velocity = 1f;
		value.Direction = 1;
		nPCBestiaryDrawOffset[type] = value;
		BestiarySortingSystem.SetCriterion(((ModNPC)this).NPC.type, new SortAfterCriterion(ModContent.NPCType<BoneFlayer>()));
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][31] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][24] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][153] = true;
	}

	public override void SetDefaults()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModNPC)this).NPC).width = 76;
		((Entity)((ModNPC)this).NPC).height = 36;
		((ModNPC)this).NPC.damage = 50;
		((ModNPC)this).NPC.defense = 26;
		((ModNPC)this).NPC.lifeMax = 400;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit7;
		((ModNPC)this).NPC.scale = 1f;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath27;
		((ModNPC)this).NPC.value = Item.buyPrice(0, 0, 5, 0);
		((ModNPC)this).NPC.knockBackResist = 0.3f;
		((ModNPC)this).NPC.aiStyle = 3;
		((ModNPC)this).NPC.lavaImmune = true;
		((ModNPC)this).Banner = ((ModNPC)this).NPC.type;
		((ModNPC)this).BannerItem = ModContent.ItemType<MoltenMortarBanner>();
		((ModNPC)this).AIType = 67;
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[1] { (IBestiaryInfoElement)Biomes.TheUnderworld });
	}

	public override void PostDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		SpriteEffects effects = (SpriteEffects)(((ModNPC)this).NPC.spriteDirection >= 0);
		spriteBatch.Draw(((ModType)this).Mod.Assets.Request<Texture2D>("NPCs/MoltenMortar_Effect", (AssetRequestMode)2).Value, ((Entity)((ModNPC)this).NPC).position - screenPos, (Rectangle?)((ModNPC)this).NPC.frame, Color.White, 0f, Vector2.Zero, 1f, effects, 0f);
	}

	public override void FindFrame(int frameHeight)
	{
		if (ready)
		{
			counter = 4;
		}
		else if ((((Entity)((ModNPC)this).NPC).velocity.X > 0f || ((Entity)((ModNPC)this).NPC).velocity.X < 0f) && ((Entity)((ModNPC)this).NPC).velocity.Y == 0f)
		{
			NPC nPC = ((ModNPC)this).NPC;
			nPC.frameCounter += 1.0;
			if (((ModNPC)this).NPC.frameCounter > 8.0)
			{
				counter++;
				if (counter >= 4)
				{
					counter = 0;
				}
				((ModNPC)this).NPC.frameCounter = 0.0;
			}
		}
		else
		{
			counter = 0;
		}
		((ModNPC)this).NPC.frame.Y = counter * frameHeight;
	}

	public override void AI()
	{
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0336: Unknown result type (might be due to invalid IL or missing references)
		//IL_0346: Unknown result type (might be due to invalid IL or missing references)
		((ModNPC)this).NPC.TargetClosest(true);
		Player player = Main.player[((ModNPC)this).NPC.target];
		if (!ready)
		{
			((ModNPC)this).NPC.spriteDirection = Utils.ToDirectionInt(((Entity)((ModNPC)this).NPC).velocity.X < 0f);
			if (((Entity)((ModNPC)this).NPC).velocity.X > 0f || ((Entity)((ModNPC)this).NPC).velocity.X < 0f)
			{
				int num37 = Dust.NewDust(new Vector2(((Entity)((ModNPC)this).NPC).position.X - 2f, ((Entity)((ModNPC)this).NPC).position.Y + (float)((Entity)((ModNPC)this).NPC).height - 2f), ((Entity)((ModNPC)this).NPC).width - 16, 4, 6, 0f, 0f, 0, default(Color), 0.5f);
				Main.dust[num37].noGravity = true;
				Main.dust[num37].noLight = true;
				Main.dust[num37].fadeIn = 1.25f;
				Dust obj = Main.dust[num37];
				obj.velocity *= 0f;
			}
		}
		if (((Entity)((ModNPC)this).NPC).lavaWet)
		{
			((Entity)((ModNPC)this).NPC).velocity.Y -= 0.25f;
		}
		else if (!player.dead && ((Entity)player).active && ((Entity)((ModNPC)this).NPC).DistanceSQ(((Entity)player).Center) < 250000f)
		{
			if (Collision.CanHit(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, ((Entity)player).position, ((Entity)player).width, ((Entity)player).height))
			{
				float speedX = (((Entity)player).Center.X - ((Entity)((ModNPC)this).NPC).Center.X) * 0.02f;
				float speedY = 0f - (3.75f + Math.Abs(((Entity)player).Center.Y - ((Entity)((ModNPC)this).NPC).Center.Y) * 0.02f);
				counter = 4;
				((ModNPC)this).NPC.frameCounter = 0.0;
				ready = true;
				((ModNPC)this).NPC.ai[2] += 1f;
				if (((ModNPC)this).NPC.ai[2] % 15f == 0f && Main.netMode != 2)
				{
					Gore.NewGore(((Entity)((ModNPC)this).NPC).GetSource_FromAI((string)null), new Vector2(((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y - 4f), new Vector2(Utils.NextFloat(Main.rand, -0.75f, 0.75f), Utils.NextFloat(Main.rand, -0.75f, -0.25f)), ((ModType)this).Mod.Find<ModGore>("SmokeGore").Type, 0.75f);
				}
				if (((ModNPC)this).NPC.ai[2] >= 120f)
				{
					if (Main.netMode != 1)
					{
						Projectile.NewProjectile(((Entity)((ModNPC)this).NPC).GetSource_FromAI((string)null), ((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y - 14f, speedX, speedY, ModContent.ProjectileType<MortarHostile>(), 50, 0f, Main.myPlayer, 0f, 0f, 0f);
					}
					((ModNPC)this).NPC.ai[2] = 0f;
					((ModNPC)this).NPC.netUpdate = true;
				}
				((Entity)((ModNPC)this).NPC).velocity.X = 0f;
				((Entity)((ModNPC)this).NPC).velocity.Y += 1f;
			}
			else
			{
				ready = false;
				((ModNPC)this).NPC.ai[2] = 0f;
			}
		}
		else
		{
			ready = false;
			((ModNPC)this).NPC.ai[2] = 0f;
		}
	}

	public override float SpawnChance(NPCSpawnInfo spawnInfo)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		if (!SpawnInfoUtils.NoInvasion(spawnInfo) || SpawnInfoUtils.DontDigUpStartingIsland(spawnInfo) || !Main.hardMode)
		{
			return 0f;
		}
		return SpawnCondition.Underworld.Chance * 0.05f;
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		if (Main.netMode == 2)
		{
			return;
		}
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 14; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 6, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 2.5f);
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 174, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 1.25f);
			}
			IEntitySource source_Death = ((Entity)((ModNPC)this).NPC).GetSource_Death((string)null);
			Gore.NewGore(source_Death, ((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("MoltenMortarGore1").Type, 1f);
			Gore.NewGore(source_Death, ((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("MoltenMortarGore2").Type, 1f);
		}
		else
		{
			for (int i = 0; (double)i < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; i++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 6, (float)hit.HitDirection, -1f, 0, default(Color), 0.9f);
			}
		}
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot)
	{
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<MortarStaff>(), 20, 1, 1));
		if (ThoriumConfigServer.Instance.donatorOther.toggleMcBrimFries)
		{
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<McBrimWedges>(), 10, 1, 1));
		}
	}
}
