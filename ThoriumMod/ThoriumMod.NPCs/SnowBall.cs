using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.Utilities;
using ThoriumMod.Items.Banners;
using ThoriumMod.Items.Icy;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs;

public class SnowBall : ModNPC
{
	private Vector2 origSize;

	private Vector2 SizeIncrease => new Vector2((float)(8 * (Stage - 1) + ((Stage > 3) ? 4 : 0)));

	public int Ai0
	{
		get
		{
			return (int)((ModNPC)this).NPC.ai[0];
		}
		set
		{
			((ModNPC)this).NPC.ai[0] = value;
		}
	}

	public int Stage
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

	public int OldStage
	{
		get
		{
			return (int)((ModNPC)this).NPC.ai[2];
		}
		set
		{
			((ModNPC)this).NPC.ai[2] = value;
		}
	}

	public int Ai3
	{
		get
		{
			return (int)((ModNPC)this).NPC.ai[3];
		}
		set
		{
			((ModNPC)this).NPC.ai[3] = value;
		}
	}

	public bool Spawned
	{
		get
		{
			return ((ModNPC)this).NPC.localAI[0] == 1f;
		}
		set
		{
			((ModNPC)this).NPC.localAI[0] = (value ? 1f : 0f);
		}
	}

	public float GrowthTimer
	{
		get
		{
			return ((ModNPC)this).NPC.localAI[3];
		}
		set
		{
			((ModNPC)this).NPC.localAI[3] = value;
		}
	}

	public override void SetStaticDefaults()
	{
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 8;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][31] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][20] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][44] = true;
	}

	public override void SetDefaults()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModNPC)this).NPC).Size = (origSize = new Vector2(22f));
		((ModNPC)this).NPC.damage = 8;
		((ModNPC)this).NPC.defense = 0;
		((ModNPC)this).NPC.lifeMax = 40;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit1;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath15;
		((ModNPC)this).NPC.value = Item.buyPrice(0, 0, 0, 90);
		((ModNPC)this).NPC.coldDamage = true;
		((ModNPC)this).NPC.knockBackResist = 0.2f;
		((ModNPC)this).NPC.aiStyle = -1;
		((ModNPC)this).NPC.scale = 1f;
		((ModNPC)this).Banner = ((ModNPC)this).NPC.type;
		((ModNPC)this).BannerItem = ModContent.ItemType<SnowballBanner>();
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[1] { (IBestiaryInfoElement)Biomes.Snow });
	}

	public override void FindFrame(int frameHeight)
	{
		((ModNPC)this).NPC.frame.Y = (Stage - 1) * frameHeight;
		if (((ModNPC)this).NPC.IsABestiaryIconDummy)
		{
			((ModNPC)this).NPC.frame.Y = 3 * frameHeight;
		}
	}

	public override bool? CanFallThroughPlatforms()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (((ModNPC)this).NPC.target >= 0 && ((ModNPC)this).NPC.target < 255 && ((Entity)Main.player[((ModNPC)this).NPC.target]).Top.Y > ((Entity)((ModNPC)this).NPC).Bottom.Y)
		{
			return true;
		}
		return null;
	}

	public override void AI()
	{
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0490: Unknown result type (might be due to invalid IL or missing references)
		//IL_049b: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_081b: Unknown result type (might be due to invalid IL or missing references)
		//IL_084e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0875: Unknown result type (might be due to invalid IL or missing references)
		//IL_087a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0882: Unknown result type (might be due to invalid IL or missing references)
		//IL_0887: Unknown result type (might be due to invalid IL or missing references)
		//IL_088f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0894: Unknown result type (might be due to invalid IL or missing references)
		//IL_089c: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_08be: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a65: Unknown result type (might be due to invalid IL or missing references)
		OldStage = Stage;
		if (!Spawned)
		{
			Spawned = true;
			((ModNPC)this).NPC.life = (int)((float)((ModNPC)this).NPC.lifeMax * 0.2f);
			((ModNPC)this).NPC.netUpdate = true;
		}
		Stage = Utils.Clamp<int>(8 * ((ModNPC)this).NPC.life / ((ModNPC)this).NPC.lifeMax + 1, 1, 8);
		if (OldStage != Stage)
		{
			((ModNPC)this).NPC.damage = (int)((float)((ModNPC)this).NPC.defDamage * ((float)(Stage - 1) / 3.5f + 1f));
			((Entity)((ModNPC)this).NPC).position = ((Entity)((ModNPC)this).NPC).Bottom;
			((Entity)((ModNPC)this).NPC).Size = origSize + SizeIncrease * new Vector2(0.6f, 0.75f);
			((Entity)((ModNPC)this).NPC).Bottom = ((Entity)((ModNPC)this).NPC).position;
			((ModNPC)this).NPC.netUpdate = true;
		}
		if (((ModNPC)this).NPC.justHit)
		{
			GrowthTimer = -90f;
		}
		else if (((ModNPC)this).NPC.life < ((ModNPC)this).NPC.lifeMax && ((Entity)((ModNPC)this).NPC).velocity.Y == 0f)
		{
			GrowthTimer += Math.Min(Math.Abs(((Entity)((ModNPC)this).NPC).velocity.X) * 0.33f, 1.5f);
			if (GrowthTimer >= 10f)
			{
				((ModNPC)this).NPC.life = Math.Min(((ModNPC)this).NPC.lifeMax, ((ModNPC)this).NPC.life + Math.Max(1, ((ModNPC)this).NPC.lifeMax / 100));
				GrowthTimer -= 10f;
			}
		}
		int num = 30;
		int num2 = 4;
		bool turningAround = false;
		bool flag3 = false;
		bool notMidAir = ((Entity)((ModNPC)this).NPC).velocity.Y == 0f;
		if (notMidAir && ((((Entity)((ModNPC)this).NPC).velocity.X > 0f && ((Entity)((ModNPC)this).NPC).direction < 0) || (((Entity)((ModNPC)this).NPC).velocity.X < 0f && ((Entity)((ModNPC)this).NPC).direction > 0)))
		{
			turningAround = true;
			Ai3++;
		}
		for (int i = 0; i < Main.maxNPCs; i++)
		{
			NPC other = Main.npc[i];
			if (i != ((Entity)((ModNPC)this).NPC).whoAmI && ((Entity)other).active && other.type == ((ModNPC)this).NPC.type && Math.Abs(((Entity)((ModNPC)this).NPC).position.X - ((Entity)other).position.X) + Math.Abs(((Entity)((ModNPC)this).NPC).position.Y - ((Entity)other).position.Y) < (float)((Entity)((ModNPC)this).NPC).width)
			{
				((Entity)((ModNPC)this).NPC).velocity.X += ((((Entity)((ModNPC)this).NPC).position.X < ((Entity)other).position.X) ? (-0.05f) : 0.05f);
				((Entity)((ModNPC)this).NPC).velocity.Y += ((((Entity)((ModNPC)this).NPC).position.Y < ((Entity)other).position.Y) ? (-0.05f) : 0.05f);
			}
		}
		if (notMidAir)
		{
			((Entity)((ModNPC)this).NPC).velocity.Y = 0f;
		}
		if (((Entity)((ModNPC)this).NPC).position.X == ((Entity)((ModNPC)this).NPC).oldPosition.X || Ai3 >= num || turningAround)
		{
			Ai3++;
			flag3 = true;
		}
		else if (Ai3 > 0)
		{
			Ai3--;
		}
		if (Ai3 > num * num2)
		{
			Ai3 = 0;
		}
		if (((ModNPC)this).NPC.justHit)
		{
			Ai3 = 0;
		}
		if (Ai3 == num)
		{
			((ModNPC)this).NPC.netUpdate = true;
		}
		if (((ModNPC)this).NPC.target < 0 || ((ModNPC)this).NPC.target >= 255)
		{
			((ModNPC)this).NPC.TargetClosest(true);
		}
		Player target = Main.player[((ModNPC)this).NPC.target];
		if (!flag3)
		{
			Vector2 val = ((Entity)target).Top - ((Entity)((ModNPC)this).NPC).Center;
			if (((Vector2)(ref val)).LengthSquared() < 40000f)
			{
				Ai3 = 0;
			}
		}
		if (Ai3 < num)
		{
			((ModNPC)this).NPC.TargetClosest(true);
			target = Main.player[((ModNPC)this).NPC.target];
		}
		else
		{
			if (((Entity)((ModNPC)this).NPC).velocity.X == 0f)
			{
				if (notMidAir)
				{
					Ai0++;
					if (Ai0 >= 2)
					{
						NPC nPC = ((ModNPC)this).NPC;
						((Entity)nPC).direction = ((Entity)nPC).direction * -1;
						((ModNPC)this).NPC.spriteDirection = ((Entity)((ModNPC)this).NPC).direction;
						Ai0 = 0;
					}
				}
			}
			else
			{
				Ai0 = 0;
			}
			((ModNPC)this).NPC.directionY = -1;
			if (((Entity)((ModNPC)this).NPC).direction == 0)
			{
				((Entity)((ModNPC)this).NPC).direction = 1;
			}
		}
		if (notMidAir || ((Entity)((ModNPC)this).NPC).wet || (((Entity)((ModNPC)this).NPC).velocity.X <= 0f && ((Entity)((ModNPC)this).NPC).direction < 0) || (((Entity)((ModNPC)this).NPC).velocity.X >= 0f && ((Entity)((ModNPC)this).NPC).direction > 0))
		{
			if (Math.Sign(((Entity)((ModNPC)this).NPC).velocity.X) != ((Entity)((ModNPC)this).NPC).direction)
			{
				((Entity)((ModNPC)this).NPC).velocity.X *= 0.98f;
			}
			float windSpeedAdd = 0f;
			if (target.ZoneSnow && Main.cloudAlpha > 0f)
			{
				windSpeedAdd = MathHelper.Lerp(0.6f, 1f, Math.Abs(Main.windSpeedTarget)) * (float)Math.Sign(Main.windSpeedTarget);
			}
			float maxSpeedX = 3.5f + windSpeedAdd * (float)((Entity)((ModNPC)this).NPC).direction * 2f;
			float accelX = 0.1f;
			if (((Entity)((ModNPC)this).NPC).velocity.X < 0f - maxSpeedX || ((Entity)((ModNPC)this).NPC).velocity.X > maxSpeedX)
			{
				if (((Entity)((ModNPC)this).NPC).velocity.Y == 0f)
				{
					NPC nPC2 = ((ModNPC)this).NPC;
					((Entity)nPC2).velocity = ((Entity)nPC2).velocity * 0.8f;
				}
			}
			else if (((Entity)((ModNPC)this).NPC).velocity.X < maxSpeedX && ((Entity)((ModNPC)this).NPC).direction == 1)
			{
				((Entity)((ModNPC)this).NPC).velocity.X += accelX;
				if (((Entity)((ModNPC)this).NPC).velocity.X > maxSpeedX)
				{
					((Entity)((ModNPC)this).NPC).velocity.X = maxSpeedX;
				}
			}
			else if (((Entity)((ModNPC)this).NPC).velocity.X > 0f - maxSpeedX && ((Entity)((ModNPC)this).NPC).direction == -1)
			{
				((Entity)((ModNPC)this).NPC).velocity.X -= accelX;
				if (((Entity)((ModNPC)this).NPC).velocity.X < 0f - maxSpeedX)
				{
					((Entity)((ModNPC)this).NPC).velocity.X = 0f - maxSpeedX;
				}
			}
		}
		if (((Entity)((ModNPC)this).NPC).velocity.Y >= 0f)
		{
			int num10 = 0;
			if (((Entity)((ModNPC)this).NPC).velocity.X < 0f)
			{
				num10 = -1;
			}
			else if (((Entity)((ModNPC)this).NPC).velocity.X > 0f)
			{
				num10 = 1;
			}
			Vector2 position = ((Entity)((ModNPC)this).NPC).position;
			position.X += ((Entity)((ModNPC)this).NPC).velocity.X;
			int num11 = (int)((position.X + (float)(((Entity)((ModNPC)this).NPC).width / 2) + (float)((((Entity)((ModNPC)this).NPC).width / 2 + 1) * num10)) / 16f);
			int num12 = (int)((position.Y + (float)((Entity)((ModNPC)this).NPC).height - 1f) / 16f);
			Tile tile1 = Framing.GetTileSafely(num11, num12);
			Tile tile2 = Framing.GetTileSafely(num11, num12 - 1);
			Tile tile3 = Framing.GetTileSafely(num11, num12 - 2);
			Tile tile4 = Framing.GetTileSafely(num11, num12 - 3);
			Tile tile5 = Framing.GetTileSafely(num11, num12 - 4);
			Tile tile6 = Framing.GetTileSafely(num11 - num10, num12 - 3);
			if ((float)(num11 * 16) < position.X + (float)((Entity)((ModNPC)this).NPC).width && (float)(num11 * 16 + 16) > position.X && ((((Tile)(ref tile1)).HasUnactuatedTile && !((Tile)(ref tile1)).TopSlope && !((Tile)(ref tile2)).TopSlope && Main.tileSolid[((Tile)(ref tile1)).TileType] && !Main.tileSolidTop[((Tile)(ref tile1)).TileType]) || (((Tile)(ref tile2)).IsHalfBlock && ((Tile)(ref tile2)).HasUnactuatedTile)) && (!((Tile)(ref tile2)).HasUnactuatedTile || !Main.tileSolid[((Tile)(ref tile2)).TileType] || Main.tileSolidTop[((Tile)(ref tile2)).TileType] || (((Tile)(ref tile2)).IsHalfBlock && (!((Tile)(ref tile5)).HasUnactuatedTile || !Main.tileSolid[((Tile)(ref tile5)).TileType] || Main.tileSolidTop[((Tile)(ref tile5)).TileType]))) && (!((Tile)(ref tile3)).HasUnactuatedTile || !Main.tileSolid[((Tile)(ref tile3)).TileType] || Main.tileSolidTop[((Tile)(ref tile3)).TileType]) && (!((Tile)(ref tile4)).HasUnactuatedTile || !Main.tileSolid[((Tile)(ref tile4)).TileType] || Main.tileSolidTop[((Tile)(ref tile4)).TileType]) && (!((Tile)(ref tile6)).HasUnactuatedTile || !Main.tileSolid[((Tile)(ref tile6)).TileType]))
			{
				float num13 = num12 * 16;
				if (((Tile)(ref tile1)).IsHalfBlock)
				{
					num13 += 8f;
				}
				if (((Tile)(ref tile2)).IsHalfBlock)
				{
					num13 -= 8f;
				}
				if (num13 < position.Y + (float)((Entity)((ModNPC)this).NPC).height)
				{
					float num14 = position.Y + (float)((Entity)((ModNPC)this).NPC).height - num13;
					if ((double)num14 <= 16.1)
					{
						NPC nPC3 = ((ModNPC)this).NPC;
						nPC3.gfxOffY += ((Entity)((ModNPC)this).NPC).position.Y + (float)((Entity)((ModNPC)this).NPC).height - num13;
						((Entity)((ModNPC)this).NPC).position.Y = num13 - (float)((Entity)((ModNPC)this).NPC).height;
						((ModNPC)this).NPC.stepSpeed = ((num14 < 9f) ? 1f : 2f);
					}
				}
			}
		}
		NPC nPC4 = ((ModNPC)this).NPC;
		nPC4.rotation += ((Entity)((ModNPC)this).NPC).velocity.X * 0.05f;
		((ModNPC)this).NPC.spriteDirection = ((Entity)((ModNPC)this).NPC).direction;
	}

	public override float SpawnChance(NPCSpawnInfo spawnInfo)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (!SpawnInfoUtils.NormalSpawn(spawnInfo) || (spawnInfo.SpawnTileType != 147 && spawnInfo.SpawnTileType != 161))
		{
			return 0f;
		}
		return SpawnCondition.OverworldDaySlime.Chance * 0.5f + SpawnCondition.OverworldDayRain.Chance * 0.2f + SpawnCondition.OverworldNightMonster.Chance * 0.1f;
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; (float)i < 5f * ((float)(Stage - 1) / 3.5f + 1f) * (float)((((ModNPC)this).NPC.life > 0) ? 1 : 3); i++)
		{
			Dust.NewDustDirect(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 176, (float)Main.rand.Next(-2, 3), (float)Main.rand.Next(-2, 3), 0, default(Color), 2f).noGravity = true;
		}
	}

	public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = TextureAssets.Npc[((ModNPC)this).NPC.type].Value;
		Texture2D texture2 = ModContent.Request<Texture2D>(((ModNPC)this).Texture + "_Eyes", (AssetRequestMode)2).Value;
		Rectangle frame = ((ModNPC)this).NPC.frame;
		float realSiseY = origSize.Y + SizeIncrease.Y;
		Vector2 origin = default(Vector2);
		((Vector2)(ref origin))._002Ector((float)(frame.Width / 2), (float)frame.Height - (realSiseY / 2f + 2f));
		SpriteEffects spriteEffects = (SpriteEffects)(((ModNPC)this).NPC.spriteDirection == 1);
		Vector2 offset = -screenPos + new Vector2((float)(((Entity)((ModNPC)this).NPC).width / 2), (float)((Entity)((ModNPC)this).NPC).height + ((float)(-frame.Height) + origin.Y + ((ModNPC)this).DrawOffsetY) * ((ModNPC)this).NPC.scale + 4f + ((ModNPC)this).NPC.gfxOffY + SizeIncrease.Y * 0.125f);
		Vector2 position = ((Entity)((ModNPC)this).NPC).position + offset;
		Color color = ((ModNPC)this).NPC.GetNPCColorTintedByBuffs(((ModNPC)this).NPC.GetAlpha(drawColor));
		spriteBatch.Draw(texture, position, (Rectangle?)frame, color, ((ModNPC)this).NPC.rotation, origin, ((ModNPC)this).NPC.scale, spriteEffects, 0f);
		spriteBatch.Draw(texture2, position, (Rectangle?)frame, color, 0f, origin, ((ModNPC)this).NPC.scale, spriteEffects, 0f);
		return false;
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot)
	{
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<IcyShard>(), 5, 1, 1));
	}
}
