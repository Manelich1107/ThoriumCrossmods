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
using ThoriumMod.Items.Banners;
using ThoriumMod.Items.NPCItems;
using ThoriumMod.ModSupport.ModSupportModules;
using ThoriumMod.Projectiles.Enemy;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs;

public class BoneFlayer : ModNPC
{
	public int counting;

	public int counter;

	public override void SetStaticDefaults()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 4;
		Sets.Skeletons[((ModNPC)this).NPC.type] = true;
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.Position = new Vector2(0f, 14f);
		value.PortraitPositionYOverride = 14f;
		value.Velocity = 2f;
		value.Direction = -1;
		nPCBestiaryDrawOffset[type] = value;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][31] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][24] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][153] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][20] = true;
		SpiritReforgedSupport.RegisterUndeadNPC(((ModNPC)this).Type, new UndeadNPCInfo(((ModNPC)this).Type, excludeDeathAnim: false));
	}

	public override void SetDefaults()
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		((ModNPC)this).NPC.lifeMax = 300;
		((ModNPC)this).NPC.damage = 40;
		((ModNPC)this).NPC.defense = 10;
		((ModNPC)this).NPC.knockBackResist = 0.3f;
		((Entity)((ModNPC)this).NPC).width = 82;
		((Entity)((ModNPC)this).NPC).height = 50;
		((ModNPC)this).NPC.aiStyle = -1;
		((ModNPC)this).NPC.noGravity = true;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit3;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath1;
		((ModNPC)this).NPC.lavaImmune = true;
		((ModNPC)this).Banner = ((ModNPC)this).NPC.type;
		((ModNPC)this).BannerItem = ModContent.ItemType<BoneFlayerBanner>();
		((ModNPC)this).NPC.value = Item.buyPrice(0, 0, 4, 0);
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[1] { (IBestiaryInfoElement)Biomes.TheUnderworld });
	}

	public override void PostDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = ((ModType)this).Mod.Assets.Request<Texture2D>("NPCs/BoneFlayer_Effect", (AssetRequestMode)2).Value;
		SpriteEffects effects = (SpriteEffects)(((ModNPC)this).NPC.spriteDirection >= 0);
		Vector2 drawPosition = ((Entity)((ModNPC)this).NPC).Center - screenPos;
		Vector2 drawOrigin = default(Vector2);
		((Vector2)(ref drawOrigin))._002Ector((float)(texture.Width / 2), (float)(texture.Height / 2 / Main.npcFrameCount[((ModNPC)this).NPC.type] + 13));
		Color color = new Color(255, 255, 255, 0) * (((ModNPC)this).NPC.ai[3] * 0.003f);
		spriteBatch.Draw(texture, drawPosition, (Rectangle?)((ModNPC)this).NPC.frame, color, ((ModNPC)this).NPC.rotation, drawOrigin, ((ModNPC)this).NPC.scale, effects, 0f);
	}

	public override void FindFrame(int frameHeight)
	{
		NPC nPC = ((ModNPC)this).NPC;
		nPC.frameCounter += 1.0;
		if (((ModNPC)this).NPC.frameCounter > 6.0)
		{
			counter++;
			if (counter >= 4)
			{
				counter = 0;
			}
			((ModNPC)this).NPC.frameCounter = 0.0;
		}
		((ModNPC)this).NPC.frame.Y = counter * frameHeight;
	}

	public override float SpawnChance(NPCSpawnInfo spawnInfo)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		if (SpawnInfoUtils.DontDigUpStartingIsland(spawnInfo) || !Main.hardMode)
		{
			return 0f;
		}
		return SpawnCondition.Underworld.Chance * 0.05f;
	}

	public override bool? CanFallThroughPlatforms()
	{
		return true;
	}

	public override void AI()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0362: Unknown result type (might be due to invalid IL or missing references)
		//IL_036d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0372: Unknown result type (might be due to invalid IL or missing references)
		//IL_039b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04de: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0406: Unknown result type (might be due to invalid IL or missing references)
		//IL_0411: Unknown result type (might be due to invalid IL or missing references)
		//IL_0416: Unknown result type (might be due to invalid IL or missing references)
		//IL_0443: Unknown result type (might be due to invalid IL or missing references)
		//IL_0449: Unknown result type (might be due to invalid IL or missing references)
		//IL_0461: Unknown result type (might be due to invalid IL or missing references)
		//IL_046b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0470: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0501: Unknown result type (might be due to invalid IL or missing references)
		//IL_0508: Unknown result type (might be due to invalid IL or missing references)
		//IL_0518: Unknown result type (might be due to invalid IL or missing references)
		//IL_051d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0526: Unknown result type (might be due to invalid IL or missing references)
		//IL_0536: Unknown result type (might be due to invalid IL or missing references)
		//IL_0540: Unknown result type (might be due to invalid IL or missing references)
		//IL_0547: Unknown result type (might be due to invalid IL or missing references)
		NPCHelper.BatAI(((ModNPC)this).NPC, ((ModNPC)this).AIType);
		Player player = Main.player[((ModNPC)this).NPC.target];
		IEntitySource source = ((Entity)((ModNPC)this).NPC).GetSource_FromAI((string)null);
		((ModNPC)this).NPC.spriteDirection = Utils.ToDirectionInt(((Entity)player).Center.X > ((Entity)((ModNPC)this).NPC).Center.X);
		if (((ModNPC)this).NPC.ai[1] == 0f)
		{
			if (((Entity)player).position.X < ((Entity)((ModNPC)this).NPC).position.X && ((Entity)((ModNPC)this).NPC).velocity.X > -8f)
			{
				((Entity)((ModNPC)this).NPC).velocity.X -= 0.08f;
			}
			if (((Entity)player).position.X > ((Entity)((ModNPC)this).NPC).position.X && ((Entity)((ModNPC)this).NPC).velocity.X < 8f)
			{
				((Entity)((ModNPC)this).NPC).velocity.X += 0.08f;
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
		((ModNPC)this).NPC.ai[2] += 1f;
		if (!player.dead && ((ModNPC)this).NPC.ai[2] >= 120f && Collision.CanHit(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, ((Entity)player).position, ((Entity)player).width, ((Entity)player).height))
		{
			if (Main.netMode != 1)
			{
				Vector2 toPlayer = ((Entity)((ModNPC)this).NPC).DirectionTo(((Entity)player).Center);
				Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center, toPlayer * 15f, ModContent.ProjectileType<BoneFlayerBurst>(), 25, 0f, Main.myPlayer, 0f, 0f, 0f);
			}
			((ModNPC)this).NPC.ai[2] = 0f;
		}
		((ModNPC)this).NPC.ai[3] += 1f;
		if (((ModNPC)this).NPC.ai[3] > 300f)
		{
			((ModNPC)this).NPC.ai[2] = 0f;
			for (int k = 0; k < 1; k++)
			{
				int num234 = Dust.NewDust(new Vector2(((Entity)((ModNPC)this).NPC).position.X, ((Entity)((ModNPC)this).NPC).position.Y) - ((Entity)((ModNPC)this).NPC).velocity, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 6, 0f, 0f, 0, default(Color), 1.5f);
				Dust obj = Main.dust[num234];
				obj.velocity *= 0.25f;
				obj.noGravity = true;
			}
			for (int l = 0; l < 1; l++)
			{
				int num235 = Dust.NewDust(new Vector2(((Entity)((ModNPC)this).NPC).position.X, ((Entity)((ModNPC)this).NPC).position.Y) - ((Entity)((ModNPC)this).NPC).velocity, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 174, 0f, 0f, 0, default(Color), 1f);
				Dust obj2 = Main.dust[num235];
				obj2.velocity *= 0f;
				obj2.noGravity = true;
			}
		}
		if (player.dead || !(((ModNPC)this).NPC.ai[3] > 360f))
		{
			return;
		}
		SoundEngine.PlaySound(ref SoundID.Zombie38, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
		if (Main.netMode != 1)
		{
			Vector2 toPlayer2 = ((Entity)((ModNPC)this).NPC).DirectionTo(((Entity)player).Center) * 8f;
			int numberProjectiles = 5;
			for (int i = 0; i < numberProjectiles; i++)
			{
				Vector2 perturbedSpeed = Utils.RotatedByRandom(new Vector2(toPlayer2.X, toPlayer2.Y), (double)MathHelper.ToRadians(20f));
				int firePro = Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y, perturbedSpeed.X, perturbedSpeed.Y, 400, 20, 0f, Main.myPlayer, 0f, 0f, 0f);
				Projectile obj3 = Main.projectile[firePro];
				obj3.hostile = true;
				obj3.friendly = false;
			}
		}
		((ModNPC)this).NPC.ai[2] = 0f;
		((ModNPC)this).NPC.ai[3] = 0f;
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		if (Main.netMode == 2)
		{
			return;
		}
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 25; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 6, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 1.6f);
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 6, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 2.2f);
			}
			IEntitySource source = ((Entity)((ModNPC)this).NPC).GetSource_Death((string)null);
			Gore.NewGore(source, ((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("BoneFlayerGore1").Type, 1f);
			Gore.NewGore(source, ((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("BoneFlayerGore2").Type, 1f);
			for (int i = 0; i < 2; i++)
			{
				Gore.NewGore(source, ((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("BoneFlayerGore3").Type, 1f);
			}
		}
		else
		{
			for (int j = 0; (double)j < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; j++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 6, (float)hit.HitDirection, -1f, 0, default(Color), 0.6f);
			}
		}
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot)
	{
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<BoneFlayerTail>(), 15, 1, 1));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(4025, 30, 1, 1));
	}
}
