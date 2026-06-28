using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Pets;

public class GlassShardPro : ModProjectile
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static CustomAnimationCode _003C0_003E__Float;
	}

	private Vector2 fakePos;

	private Vector2 preFakePosRelative;

	public const int suitablePositionCheckTimerMax = 30;

	public int suitablePositionCheckTimer;

	private const int fakeCooldownMax = 3600;

	private int fakeCooldown = 1800;

	private const int fakeTimerMax = 720;

	private int fakeTimer = -1;

	public const float fadeInDuration = 10f;

	public const float fadeOutDuration = 10f;

	public Vector2 FakePosPending
	{
		get
		{
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			return new Vector2(((ModProjectile)this).Projectile.ai[0], ((ModProjectile)this).Projectile.ai[1]);
		}
		set
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			((ModProjectile)this).Projectile.ai[0] = value.X;
			((ModProjectile)this).Projectile.ai[1] = value.Y;
		}
	}

	public int FakeItemType { get; private set; }

	public bool FakeOngoing => fakeTimer != -1;

	public override void SetStaticDefaults()
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected O, but got Unknown
		Main.projFrames[((ModProjectile)this).Projectile.type] = 1;
		Main.projPet[((ModProjectile)this).Projectile.type] = true;
		SettingsForCharacterPreview[] characterPreviewAnimations = Sets.CharacterPreviewAnimations;
		int type = ((ModProjectile)this).Projectile.type;
		SettingsForCharacterPreview obj = Sets.SimpleLoop(0, 0, 1, false).WithOffset(-2f, -12f).WithSpriteDirection(1);
		object obj2 = _003C_003EO._003C0_003E__Float;
		if (obj2 == null)
		{
			CustomAnimationCode val = CharacterPreview.Float;
			_003C_003EO._003C0_003E__Float = val;
			obj2 = (object)val;
		}
		characterPreviewAnimations[type] = obj.WithCode((CustomAnimationCode)obj2);
	}

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.CloneDefaults(380);
		((Entity)((ModProjectile)this).Projectile).width = 38;
		((Entity)((ModProjectile)this).Projectile).height = 38;
		((ModProjectile)this).Projectile.aiStyle = -1;
	}

	public override void SendExtraAI(BinaryWriter writer)
	{
		writer.Write7BitEncodedInt(FakeItemType);
	}

	public override void ReceiveExtraAI(BinaryReader reader)
	{
		FakeItemType = reader.Read7BitEncodedInt();
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		if (FakeOngoing)
		{
			Vector2 itemSize = ((Entity)ContentSamples.ItemsByType[FakeItemType]).Size;
			Vector2 itemTopLeft = fakePos + new Vector2(0f, 0f - itemSize.Y);
			Color color = Lighting.GetColor((int)(itemTopLeft.X + itemSize.X / 2f) / 16, (int)(itemTopLeft.Y + itemSize.Y / 2f) / 16);
			float fakeStartProgression = Utils.Clamp<float>((float)fakeTimer / 10f, 0f, 1f);
			float fakeEndProgression = Utils.Clamp<float>((float)(720 - fakeTimer) / 10f, 0f, 1f);
			if ((float)fakeTimer <= 10f)
			{
				color *= fakeStartProgression;
			}
			if ((float)(720 - fakeTimer) <= 10f)
			{
				color *= fakeEndProgression;
			}
			Main.instance.LoadItem(FakeItemType);
			ItemHelper.BasicInWorldDraw(Main.spriteBatch, FakeItemType, itemTopLeft + new Vector2(0f, 2f), itemSize, TextureAssets.Item[FakeItemType].Value, color, 0f, 1f);
		}
		if (FakeOngoing && !((float)fakeTimer < 10f))
		{
			return (float)(720 - fakeTimer) < 10f;
		}
		return true;
	}

	public override void AI()
	{
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		ThoriumPlayer modPlayer = player.GetThoriumPlayer();
		if (player.dead)
		{
			modPlayer.petGlassShard = false;
		}
		if (modPlayer.petGlassShard)
		{
			((ModProjectile)this).Projectile.timeLeft = 2;
		}
		HandleFakeCooldown();
		HandleFake();
		if (!FakeOngoing)
		{
			ProjectileExtras.ZephyrfishAI(((ModProjectile)this).Projectile, null, 1f, 1f, random: true, 0);
			if (((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)player).Center) > 1000000f)
			{
				((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center;
			}
		}
		else
		{
			HandlePlayersNearFake();
			if (((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)player).Center) > 1440000f)
			{
				StopFakeAndAppear();
				((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center;
			}
		}
		((ModProjectile)this).Projectile.spriteDirection = 1;
	}

	private void HandlePlayersNearFake()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		Rectangle fakeItemBounds = GetFakeItemBounds();
		Vector2 boundsCenter = Utils.ToVector2(((Rectangle)(ref fakeItemBounds)).Center);
		for (int i = 0; i < 255; i++)
		{
			Player other = Main.player[i];
			if (((Entity)other).active && !other.dead && ((Entity)other).DistanceSQ(boundsCenter) < 1600f)
			{
				SoundEngine.PlaySound(ref SoundID.Item28, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
				for (int k = 0; k < 15; k++)
				{
					Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, 10, 10, 15, Utils.NextFloat(Main.rand, -5f, 5f), Utils.NextFloat(Main.rand, -5f, 5f), 175, default(Color), 2f).noGravity = true;
				}
				Vector2 oldProjCenter = ((Entity)((ModProjectile)this).Projectile).Center;
				StopFakeAndAppear();
				((Entity)((ModProjectile)this).Projectile).Center = oldProjCenter;
				((ModProjectile)this).Projectile.NetSync();
				break;
			}
		}
	}

	public Rectangle GetFakeItemBounds()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		Vector2 itemSize = ((Entity)ContentSamples.ItemsByType[FakeItemType]).Size;
		Vector2 itemTopLeft = fakePos + new Vector2(0f, 0f - itemSize.Y);
		return new Rectangle((int)itemTopLeft.X, (int)itemTopLeft.Y, (int)itemSize.X, (int)itemSize.Y);
	}

	private void HandleFakeCooldown()
	{
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer != ((ModProjectile)this).Projectile.owner || Main.netMode == 2)
		{
			return;
		}
		if (Main.player[((ModProjectile)this).Projectile.owner].afkCounter > 0)
		{
			fakeCooldown += 3;
		}
		else
		{
			fakeCooldown++;
		}
		if (fakeCooldown < 3600 || !CheckNearbyNPCForLoot(out var itemType))
		{
			return;
		}
		if (suitablePositionCheckTimer > 0)
		{
			suitablePositionCheckTimer--;
			return;
		}
		suitablePositionCheckTimer = 30;
		if (CheckNearbySpaceForItem(itemType, out var bottomLeftPosition))
		{
			FakeItemType = itemType;
			fakeCooldown = 0;
			FakePosPending = bottomLeftPosition;
			((ModProjectile)this).Projectile.NetSync();
		}
	}

	private bool CheckNearbyNPCForLoot(out int itemType)
	{
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		itemType = 0;
		if (Main.myPlayer != ((ModProjectile)this).Projectile.owner || Main.netMode == 2)
		{
			return false;
		}
		HashSet<DropRateInfo> chancesBelowThreshold = new HashSet<DropRateInfo>();
		float chanceThreshold = 0.05f;
		DropRateInfoChainFeed ratesInfo = default(DropRateInfoChainFeed);
		for (int i = 0; i < Main.maxNPCs; i++)
		{
			NPC npc = Main.npc[i];
			if (!((Entity)npc).active || npc.friendly || npc.CountsAsACritter || !(((Entity)npc).DistanceSQ(((Entity)Main.player[((ModProjectile)this).Projectile.owner]).Center) < 4000000f))
			{
				continue;
			}
			int npcId = npc.netID;
			if (Main.BestiaryDB.FindEntryByNPCID(npcId) == null)
			{
				continue;
			}
			List<IItemDropRule> rulesForNPCID = Main.ItemDropsDB.GetRulesForNPCID(npcId, false);
			List<DropRateInfo> dropInfos = new List<DropRateInfo>();
			((DropRateInfoChainFeed)(ref ratesInfo))._002Ector(1f);
			foreach (IItemDropRule item in rulesForNPCID)
			{
				item.ReportDroprates(dropInfos, ratesInfo);
			}
			foreach (DropRateInfo dropInfo in dropInfos)
			{
				if ((ContentSamples.ItemsByType[dropInfo.itemId].maxStack == 1 || (dropInfo.stackMin == dropInfo.stackMax && dropInfo.stackMin == 1)) && dropInfo.dropRate <= chanceThreshold)
				{
					chancesBelowThreshold.Add(dropInfo);
				}
			}
		}
		if (chancesBelowThreshold.Count > 0)
		{
			itemType = Utils.Next<DropRateInfo>(Main.rand, (IList<DropRateInfo>)chancesBelowThreshold.ToList()).itemId;
		}
		return itemType > 0;
	}

	public bool CheckNearbySpaceForItem(int itemType, out Vector2 bottomLeftPosition)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		bottomLeftPosition = Vector2.Zero;
		if (Main.myPlayer != ((ModProjectile)this).Projectile.owner || Main.netMode == 2)
		{
			return false;
		}
		int attempts = 0;
		int minX = Math.Max(0, (int)Main.screenPosition.X / 16);
		int maxX = Math.Min(Main.maxTilesX, minX + Main.screenWidth / 16);
		int minY = Math.Max(0, (int)Main.screenPosition.Y / 16);
		int maxY = Math.Min(Main.maxTilesY, minY + Main.screenHeight / 16);
		while (attempts < 100 && bottomLeftPosition == Vector2.Zero)
		{
			attempts++;
			int x = Main.rand.Next(minX, maxX);
			int y = Main.rand.Next(minY, maxY);
			Tile tile = ((Tilemap)(ref Main.tile))[x, y];
			if (((Tile)(ref tile)).HasTile && MiscHelper.SolidTile(x, y))
			{
				continue;
			}
			Color light = Lighting.GetColor(x, y);
			if ((((Color)(ref light)).R + ((Color)(ref light)).G + ((Color)(ref light)).B) / 3 < 30)
			{
				continue;
			}
			Vector2 itemSize = ((Entity)ContentSamples.ItemsByType[itemType]).Size;
			if (!Sets.ItemNoGravity[itemType])
			{
				bool foundSolid = false;
				while (y < maxY)
				{
					y++;
					tile = ((Tilemap)(ref Main.tile))[x, y];
					if (((Tile)(ref tile)).HasTile && MiscHelper.SolidOrSolidTopTile(x, y))
					{
						foundSolid = true;
						break;
					}
				}
				if (!foundSolid)
				{
					continue;
				}
			}
			bool badCoords = false;
			for (int i = x; i < x + (int)((itemSize.X - 1f) / 16f); i++)
			{
				for (int j = y - 1; j >= y - (int)((itemSize.Y - 1f) / 16f) - 1; j--)
				{
					if (WorldGen.InWorld(i, j, 0))
					{
						tile = ((Tilemap)(ref Main.tile))[i, j];
						if (((Tile)(ref tile)).HasTile && MiscHelper.SolidTile(i, j))
						{
							badCoords = true;
							break;
						}
					}
				}
				if (badCoords)
				{
					break;
				}
			}
			if (!badCoords)
			{
				bottomLeftPosition = Utils.ToWorldCoordinates(new Point(x, y), 0f, -1f);
			}
		}
		return bottomLeftPosition != Vector2.Zero;
	}

	private void HandleFake()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (FakePosPending != Vector2.Zero)
		{
			fakePos = FakePosPending;
			preFakePosRelative = ((Entity)((ModProjectile)this).Projectile).Center - ((Entity)player).Center;
			FakePosPending = Vector2.Zero;
			fakeTimer = 0;
		}
		if (!FakeOngoing)
		{
			return;
		}
		fakeTimer++;
		float fakeStartProgression = 1f - Utils.Clamp<float>((float)fakeTimer / 10f, 0f, 1f);
		float fakeEndProgression = 1f - Utils.Clamp<float>((float)(720 - fakeTimer) / 10f, 0f, 1f);
		if ((float)fakeTimer <= 10f)
		{
			((ModProjectile)this).Projectile.Opacity = fakeStartProgression;
		}
		if ((float)(720 - fakeTimer) < 10f)
		{
			((ModProjectile)this).Projectile.Opacity = fakeEndProgression;
			if (preFakePosRelative != Vector2.Zero)
			{
				((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center + preFakePosRelative;
				preFakePosRelative = Vector2.Zero;
			}
		}
		if (fakePos != Vector2.Zero && (float)fakeTimer > 10f && (float)(720 - fakeTimer) >= 10f)
		{
			((Entity)((ModProjectile)this).Projectile).BottomLeft = fakePos;
			Projectile projectile = ((ModProjectile)this).Projectile;
			((Entity)projectile).velocity = ((Entity)projectile).velocity * 0f;
		}
		if (fakeTimer > 720)
		{
			StopFakeAndAppear();
		}
	}

	private void StopFakeAndAppear()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		fakeTimer = -1;
		fakePos = Vector2.Zero;
		FakeItemType = 0;
		fakeCooldown = 0;
		((ModProjectile)this).Projectile.Opacity = 1f;
		if (preFakePosRelative != Vector2.Zero)
		{
			((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center + preFakePosRelative;
			preFakePosRelative = Vector2.Zero;
		}
	}
}
