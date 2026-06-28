using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.Misc;

namespace ThoriumMod.NPCs;

public class GoldDuckFlying : ModNPC
{
	public override LocalizedText DisplayName => ((ModNPC)ModContent.GetInstance<GoldDuck>()).DisplayName;

	public override void SetStaticDefaults()
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 15;
		Main.npcCatchable[((ModNPC)this).NPC.type] = true;
		Sets.CountsAsCritter[((ModNPC)this).NPC.type] = true;
		Sets.ShimmerTransformToNPC[((ModNPC)this).Type] = 677;
		Sets.TakesDamageFromHostilesWithoutBeingFriendly[((ModNPC)this).NPC.type] = true;
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.Hide = true;
		nPCBestiaryDrawOffset[type] = value;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][31] = true;
	}

	public override void SetDefaults()
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		((ModNPC)this).NPC.lifeMax = 5;
		((ModNPC)this).NPC.damage = 0;
		((ModNPC)this).NPC.defense = 0;
		((Entity)((ModNPC)this).NPC).width = 28;
		((Entity)((ModNPC)this).NPC).height = 22;
		((ModNPC)this).NPC.aiStyle = -1;
		((ModNPC)this).NPC.rarity = 3;
		((ModNPC)this).NPC.catchItem = (short)ModContent.ItemType<global::ThoriumMod.Items.Misc.GoldDuck>();
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit1;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath1;
		((ModNPC)this).AnimationType = 363;
	}

	public override void AI()
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0300: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_034b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0350: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_032c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0395: Unknown result type (might be due to invalid IL or missing references)
		//IL_039a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0372: Unknown result type (might be due to invalid IL or missing references)
		//IL_0377: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03be: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c38: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c3d: Unknown result type (might be due to invalid IL or missing references)
		//IL_044d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c71: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c76: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c56: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c5b: Unknown result type (might be due to invalid IL or missing references)
		//IL_047f: Unknown result type (might be due to invalid IL or missing references)
		if (Main.netMode != 2 && Main.dayTime && Utils.NextBool(Main.rand, 200))
		{
			SoundEngine.PlaySound(ref SoundID.Duck, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
		}
		if (Utils.NextBool(Main.rand, 150))
		{
			int dust = Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 269, 0f, 0f, 150, default(Color), 1.2f);
			Main.dust[dust].noGravity = true;
			Main.dust[dust].scale = 1.2f;
		}
		((ModNPC)this).NPC.noGravity = true;
		Tile val;
		int num976;
		int num977;
		if (((ModNPC)this).NPC.ai[0] == 0f)
		{
			((ModNPC)this).NPC.noGravity = false;
			int direction3 = ((Entity)((ModNPC)this).NPC).direction;
			int target = ((ModNPC)this).NPC.target;
			((ModNPC)this).NPC.TargetClosest(true);
			if (target >= 0 && direction3 != 0)
			{
				((Entity)((ModNPC)this).NPC).direction = direction3;
			}
			if (((Entity)((ModNPC)this).NPC).wet)
			{
				float num975 = 2f;
				((Entity)((ModNPC)this).NPC).velocity.X = (((Entity)((ModNPC)this).NPC).velocity.X * 19f + num975 * (float)((Entity)((ModNPC)this).NPC).direction) / 20f;
				num976 = (int)(((Entity)((ModNPC)this).NPC).Center.X + (float)((((Entity)((ModNPC)this).NPC).width / 2 + 8) * ((Entity)((ModNPC)this).NPC).direction)) / 16;
				num977 = (int)(((Entity)((ModNPC)this).NPC).Center.Y / 16f);
				int j4 = (int)(((Entity)((ModNPC)this).NPC).position.Y / 16f);
				int num978 = (int)((((Entity)((ModNPC)this).NPC).position.Y + (float)((Entity)((ModNPC)this).NPC).height) / 16f);
				if (!WorldGen.SolidTile(num976, num977, false) && !WorldGen.SolidTile(num976, j4, false) && !WorldGen.SolidTile(num976, num978, false))
				{
					val = ((Tilemap)(ref Main.tile))[num976, num978];
					if (((Tile)(ref val)).LiquidAmount != 0)
					{
						goto IL_0245;
					}
				}
				NPC nPC = ((ModNPC)this).NPC;
				((Entity)nPC).direction = ((Entity)nPC).direction * -1;
				goto IL_0245;
			}
			goto IL_04b4;
		}
		if (Main.player[((ModNPC)this).NPC.target].dead)
		{
			return;
		}
		bool flag60 = false;
		((ModNPC)this).NPC.ai[1] += 1f;
		if (((ModNPC)this).NPC.ai[1] >= 300f)
		{
			flag60 = true;
		}
		if (flag60)
		{
			if (((Entity)((ModNPC)this).NPC).velocity.Y == 0f || ((ModNPC)this).NPC.collideY || ((Entity)((ModNPC)this).NPC).wet)
			{
				((Entity)((ModNPC)this).NPC).velocity.X = 0f;
				((Entity)((ModNPC)this).NPC).velocity.Y = 0f;
				((ModNPC)this).NPC.ai[0] = 0f;
				((ModNPC)this).NPC.ai[1] = 0f;
				if (Main.netMode != 1)
				{
					if (!((Entity)((ModNPC)this).NPC).wet)
					{
						int direction4 = ((Entity)((ModNPC)this).NPC).direction;
						((ModNPC)this).NPC.Transform(ModContent.NPCType<GoldDuck>());
						((ModNPC)this).NPC.TargetClosest(true);
						((Entity)((ModNPC)this).NPC).direction = direction4;
						((ModNPC)this).NPC.ai[0] = 0f;
						((ModNPC)this).NPC.ai[1] = 200 + Main.rand.Next(200);
					}
					((ModNPC)this).NPC.netUpdate = true;
				}
			}
			else
			{
				((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X * 0.98f;
				((Entity)((ModNPC)this).NPC).velocity.Y = ((Entity)((ModNPC)this).NPC).velocity.Y + 0.1f;
				if (((Entity)((ModNPC)this).NPC).velocity.Y > 2f)
				{
					((Entity)((ModNPC)this).NPC).velocity.Y = 2f;
				}
			}
			return;
		}
		if (((ModNPC)this).NPC.collideX)
		{
			NPC nPC2 = ((ModNPC)this).NPC;
			((Entity)nPC2).direction = ((Entity)nPC2).direction * -1;
			((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).oldVelocity.X * -0.5f;
			if (((Entity)((ModNPC)this).NPC).direction == -1 && ((Entity)((ModNPC)this).NPC).velocity.X > 0f && ((Entity)((ModNPC)this).NPC).velocity.X < 2f)
			{
				((Entity)((ModNPC)this).NPC).velocity.X = 2f;
			}
			if (((Entity)((ModNPC)this).NPC).direction == 1 && ((Entity)((ModNPC)this).NPC).velocity.X < 0f && ((Entity)((ModNPC)this).NPC).velocity.X > -2f)
			{
				((Entity)((ModNPC)this).NPC).velocity.X = -2f;
			}
		}
		if (((ModNPC)this).NPC.collideY)
		{
			((Entity)((ModNPC)this).NPC).velocity.Y = ((Entity)((ModNPC)this).NPC).oldVelocity.Y * -0.5f;
			if (((Entity)((ModNPC)this).NPC).velocity.Y > 0f && ((Entity)((ModNPC)this).NPC).velocity.Y < 1f)
			{
				((Entity)((ModNPC)this).NPC).velocity.Y = 1f;
			}
			if (((Entity)((ModNPC)this).NPC).velocity.Y < 0f && ((Entity)((ModNPC)this).NPC).velocity.Y > -1f)
			{
				((Entity)((ModNPC)this).NPC).velocity.Y = -1f;
			}
		}
		if (((Entity)((ModNPC)this).NPC).direction == -1 && ((Entity)((ModNPC)this).NPC).velocity.X > -3f)
		{
			((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X - 0.1f;
			if (((Entity)((ModNPC)this).NPC).velocity.X > 3f)
			{
				((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X - 0.1f;
			}
			else if (((Entity)((ModNPC)this).NPC).velocity.X > 0f)
			{
				((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X - 0.05f;
			}
			if (((Entity)((ModNPC)this).NPC).velocity.X < -3f)
			{
				((Entity)((ModNPC)this).NPC).velocity.X = -3f;
			}
		}
		else if (((Entity)((ModNPC)this).NPC).direction == 1 && ((Entity)((ModNPC)this).NPC).velocity.X < 3f)
		{
			((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X + 0.1f;
			if (((Entity)((ModNPC)this).NPC).velocity.X < -3f)
			{
				((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X + 0.1f;
			}
			else if (((Entity)((ModNPC)this).NPC).velocity.X < 0f)
			{
				((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X + 0.05f;
			}
			if (((Entity)((ModNPC)this).NPC).velocity.X > 3f)
			{
				((Entity)((ModNPC)this).NPC).velocity.X = 3f;
			}
		}
		int num980 = (int)((((Entity)((ModNPC)this).NPC).position.X + (float)(((Entity)((ModNPC)this).NPC).width / 2)) / 16f) + ((Entity)((ModNPC)this).NPC).direction;
		int num981 = (int)((((Entity)((ModNPC)this).NPC).position.Y + (float)((Entity)((ModNPC)this).NPC).height) / 16f);
		bool flag61 = true;
		int num982 = 15;
		bool flag62 = false;
		int num983 = num981;
		while (num983 < num981 + num982)
		{
			val = ((Tilemap)(ref Main.tile))[num980, num983];
			if (((Tile)(ref val)).HasUnactuatedTile)
			{
				bool[] tileSolid = Main.tileSolid;
				val = ((Tilemap)(ref Main.tile))[num980, num983];
				if (tileSolid[((Tile)(ref val)).TileType])
				{
					goto IL_0c83;
				}
			}
			val = ((Tilemap)(ref Main.tile))[num980, num983];
			if (((Tile)(ref val)).LiquidAmount <= 0)
			{
				num983++;
				continue;
			}
			goto IL_0c83;
			IL_0c83:
			if (num983 < num981 + 5)
			{
				flag62 = true;
			}
			flag61 = false;
			break;
		}
		if (flag61)
		{
			((Entity)((ModNPC)this).NPC).velocity.Y = ((Entity)((ModNPC)this).NPC).velocity.Y + 0.1f;
		}
		else
		{
			((Entity)((ModNPC)this).NPC).velocity.Y = ((Entity)((ModNPC)this).NPC).velocity.Y - 0.1f;
		}
		if (flag62)
		{
			((Entity)((ModNPC)this).NPC).velocity.Y = ((Entity)((ModNPC)this).NPC).velocity.Y - 0.2f;
		}
		if (((Entity)((ModNPC)this).NPC).velocity.Y > 3f)
		{
			((Entity)((ModNPC)this).NPC).velocity.Y = 3f;
		}
		if (((Entity)((ModNPC)this).NPC).velocity.Y < -4f)
		{
			((Entity)((ModNPC)this).NPC).velocity.Y = -4f;
		}
		return;
		IL_04b4:
		if (Main.netMode == 1)
		{
			return;
		}
		if (!((Entity)((ModNPC)this).NPC).wet)
		{
			((ModNPC)this).NPC.ai[0] = 1f;
			((ModNPC)this).NPC.netUpdate = true;
			((Entity)((ModNPC)this).NPC).direction = -((Entity)((ModNPC)this).NPC).direction;
			return;
		}
		Rectangle rectangle7 = default(Rectangle);
		((Rectangle)(ref rectangle7))._002Ector((int)((Entity)Main.player[((ModNPC)this).NPC.target]).position.X, (int)((Entity)Main.player[((ModNPC)this).NPC.target]).position.Y, ((Entity)Main.player[((ModNPC)this).NPC.target]).width, ((Entity)Main.player[((ModNPC)this).NPC.target]).height);
		Rectangle rectangle8 = default(Rectangle);
		((Rectangle)(ref rectangle8))._002Ector((int)((Entity)((ModNPC)this).NPC).position.X - 100, (int)((Entity)((ModNPC)this).NPC).position.Y - 100, ((Entity)((ModNPC)this).NPC).width + 200, ((Entity)((ModNPC)this).NPC).height + 200);
		if (((Rectangle)(ref rectangle8)).Intersects(rectangle7) || ((ModNPC)this).NPC.life < ((ModNPC)this).NPC.lifeMax)
		{
			((ModNPC)this).NPC.ai[0] = 1f;
			((Entity)((ModNPC)this).NPC).velocity.Y = ((Entity)((ModNPC)this).NPC).velocity.Y - 6f;
			((ModNPC)this).NPC.netUpdate = true;
			((Entity)((ModNPC)this).NPC).direction = -((Entity)((ModNPC)this).NPC).direction;
		}
		return;
		IL_0245:
		((ModNPC)this).NPC.spriteDirection = ((Entity)((ModNPC)this).NPC).direction;
		if (((Entity)((ModNPC)this).NPC).velocity.Y > 0f)
		{
			((Entity)((ModNPC)this).NPC).velocity.Y = ((Entity)((ModNPC)this).NPC).velocity.Y * 0.5f;
		}
		((ModNPC)this).NPC.noGravity = true;
		num976 = (int)(((Entity)((ModNPC)this).NPC).Center.X / 16f);
		num977 = (int)(((Entity)((ModNPC)this).NPC).Center.Y / 16f);
		float num984 = ((Entity)((ModNPC)this).NPC).position.Y + (float)((Entity)((ModNPC)this).NPC).height;
		val = ((Tilemap)(ref Main.tile))[num976, num977 - 1];
		if (((Tile)(ref val)).LiquidAmount > 0)
		{
			num984 = num977 * 16;
			float num985 = num984;
			val = ((Tilemap)(ref Main.tile))[num976, num977 - 1];
			num984 = num985 - (float)(((Tile)(ref val)).LiquidAmount / 16);
		}
		else
		{
			val = ((Tilemap)(ref Main.tile))[num976, num977];
			if (((Tile)(ref val)).LiquidAmount > 0)
			{
				num984 = (num977 + 1) * 16;
				float num986 = num984;
				val = ((Tilemap)(ref Main.tile))[num976, num977];
				num984 = num986 - (float)(((Tile)(ref val)).LiquidAmount / 16);
			}
			else
			{
				val = ((Tilemap)(ref Main.tile))[num976, num977 + 1];
				if (((Tile)(ref val)).LiquidAmount > 0)
				{
					num984 = (num977 + 2) * 16;
					float num987 = num984;
					val = ((Tilemap)(ref Main.tile))[num976, num977 + 1];
					num984 = num987 - (float)(((Tile)(ref val)).LiquidAmount / 16);
				}
			}
		}
		num984 -= 6f;
		if (((Entity)((ModNPC)this).NPC).Center.Y > num984)
		{
			((Entity)((ModNPC)this).NPC).velocity.Y = ((Entity)((ModNPC)this).NPC).velocity.Y - 0.1f;
			if (((Entity)((ModNPC)this).NPC).velocity.Y < -8f)
			{
				((Entity)((ModNPC)this).NPC).velocity.Y = -8f;
			}
			if (((Entity)((ModNPC)this).NPC).Center.Y + ((Entity)((ModNPC)this).NPC).velocity.Y < num984)
			{
				((Entity)((ModNPC)this).NPC).velocity.Y = num984 - ((Entity)((ModNPC)this).NPC).Center.Y;
			}
		}
		else
		{
			((Entity)((ModNPC)this).NPC).velocity.Y = num984 - ((Entity)((ModNPC)this).NPC).Center.Y;
		}
		goto IL_04b4;
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 20; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 57, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 0.8f);
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 5, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 0.8f);
			}
		}
		else
		{
			for (int i = 0; (double)i < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; i++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 5, (float)hit.HitDirection, -1f, 0, default(Color), 0.6f);
			}
		}
	}
}
