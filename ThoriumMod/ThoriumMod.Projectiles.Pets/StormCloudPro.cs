using System;
using System.IO;
using System.Runtime.CompilerServices;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Pets;

public class StormCloudPro : ModProjectile
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static CustomAnimationCode _003C0_003E__Float;
	}

	public const int afkThresholdMax = 600;

	public const int wateringCooldownMax = 900;

	public int wateringCooldown = 900;

	public const float rounds = 2.5f;

	public const short wateringTimerMax = 360;

	public short wateringTimer;

	public const int suitableWateringAreaCheckTimerMax = 30;

	public int suitableWateringAreaCheckTimer;

	public int rotationDir = 1;

	public const int circleTileHeight = 1;

	public const int circleTileWidth = 8;

	public const float circleHeight = 12.8f;

	public const float circleWidth = 128f;

	public Vector2 WateringCenter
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

	public bool InWateringState => WateringCenter != Vector2.Zero;

	public bool InWateringAnimation => wateringTimer > 0;

	public override void SetStaticDefaults()
	{
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Expected O, but got Unknown
		Main.projFrames[((ModProjectile)this).Projectile.type] = 4;
		Main.projPet[((ModProjectile)this).Projectile.type] = true;
		SettingsForCharacterPreview[] characterPreviewAnimations = Sets.CharacterPreviewAnimations;
		int type = ((ModProjectile)this).Projectile.type;
		SettingsForCharacterPreview obj = Sets.SimpleLoop(0, Main.projFrames[((ModProjectile)this).Projectile.type], 8, false).WithOffset(-2f, -16f);
		int? num = 7;
		SettingsForCharacterPreview obj2 = obj.WhenSelected((int?)null, (int?)null, num, (bool?)null).WithSpriteDirection(1);
		object obj3 = _003C_003EO._003C0_003E__Float;
		if (obj3 == null)
		{
			CustomAnimationCode val = CharacterPreview.Float;
			_003C_003EO._003C0_003E__Float = val;
			obj3 = (object)val;
		}
		characterPreviewAnimations[type] = obj2.WithCode((CustomAnimationCode)obj3);
	}

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.CloneDefaults(380);
		((Entity)((ModProjectile)this).Projectile).width = 40;
		((Entity)((ModProjectile)this).Projectile).height = 34;
		((ModProjectile)this).Projectile.aiStyle = -1;
	}

	public override void SendExtraAI(BinaryWriter writer)
	{
		writer.Write(wateringTimer);
		writer.Write(rotationDir > 0);
	}

	public override void ReceiveExtraAI(BinaryReader reader)
	{
		wateringTimer = reader.ReadInt16();
		rotationDir = Utils.ToDirectionInt(reader.ReadBoolean());
	}

	public override void AI()
	{
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		ThoriumPlayer modPlayer = player.GetThoriumPlayer();
		if (player.dead && !InWateringState)
		{
			modPlayer.petStormCloud = false;
		}
		if (modPlayer.petStormCloud)
		{
			((ModProjectile)this).Projectile.timeLeft = 2;
		}
		CheckWateringAnimation();
		if (InWateringState)
		{
			DoWateringAnimation();
			if (((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)player).Center) > 1000000f)
			{
				CancelWateringAnimation();
				((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center;
			}
			return;
		}
		ProjectileExtras.ZephyrfishAI(((ModProjectile)this).Projectile, null, 1f, 1f, random: true, 0);
		((ModProjectile)this).Projectile.rotation = 0f;
		Projectile projectile = ((ModProjectile)this).Projectile;
		((Entity)projectile).velocity = ((Entity)projectile).velocity * 0.98f;
		if (((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)player).Center) > 1000000f)
		{
			((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center;
		}
	}

	private void CancelWateringAnimation()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		wateringTimer = 0;
		WateringCenter = Vector2.Zero;
		wateringCooldown = 900;
		((ModProjectile)this).Projectile.netUpdate = true;
	}

	private void CheckWateringAnimation()
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		if (wateringTimer > 0)
		{
			return;
		}
		if (wateringCooldown > 0)
		{
			wateringCooldown--;
			return;
		}
		if (suitableWateringAreaCheckTimer > 0)
		{
			suitableWateringAreaCheckTimer--;
		}
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner && player.afkCounter > 600 && suitableWateringAreaCheckTimer == 0)
		{
			suitableWateringAreaCheckTimer = 30;
			if (TryFindSuitableWateringCenter(((Entity)player).position, out var center))
			{
				wateringTimer = 360;
				rotationDir = -Math.Sign(center.X - ((Entity)((ModProjectile)this).Projectile).Center.X);
				WateringCenter = center;
				((ModProjectile)this).Projectile.netUpdate = true;
			}
		}
	}

	private void DoWateringAnimation()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		int inertia = 6;
		Vector2 rotating = default(Vector2);
		((Vector2)(ref rotating))._002Ector(0f, 6.4f);
		if (wateringTimer == 360)
		{
			Vector2 startPosition = WateringCenter + rotating;
			if (((Entity)((ModProjectile)this).Projectile).DistanceSQ(startPosition) > 100f)
			{
				Vector2 directionTo = startPosition - ((Entity)((ModProjectile)this).Projectile).Center;
				((Vector2)(ref directionTo)).Normalize();
				directionTo *= 4f;
				((Entity)((ModProjectile)this).Projectile).velocity = (((Entity)((ModProjectile)this).Projectile).velocity * ((float)inertia - 1f) + directionTo) / (float)inertia;
				return;
			}
		}
		wateringTimer--;
		if (wateringTimer == 0)
		{
			CancelWateringAnimation();
			return;
		}
		float factor = (float)(360 - wateringTimer) / 360f;
		rotating = Utils.RotatedBy(rotating, (double)((float)rotationDir * factor * 2.5f * ((float)Math.PI * 2f)), default(Vector2));
		rotating.X *= 10f;
		Vector2 finalPos = WateringCenter + rotating;
		((Entity)((ModProjectile)this).Projectile).Center = finalPos;
		((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Zero;
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner && wateringTimer % 5 == 0 && !((Entity)((ModProjectile)this).Projectile).wet)
		{
			Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), ((Entity)((ModProjectile)this).Projectile).BottomLeft + new Vector2((float)Main.rand.Next(3, ((Entity)((ModProjectile)this).Projectile).width - 3), 0f), Vector2.UnitY * 5f, ModContent.ProjectileType<StormCloudProRain>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
		}
	}

	public static bool TryFindSuitableWateringCenter(Vector2 origin, out Vector2 center)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		Point topLeft = Utils.ToTileCoordinates(origin);
		Rectangle scanArea = default(Rectangle);
		((Rectangle)(ref scanArea))._002Ector(topLeft.X, topLeft.Y, 2, 3);
		((Rectangle)(ref scanArea)).Inflate(12, 5);
		Point? goodSpot = null;
		Point? betterSpot = null;
		int tries = 0;
		while (tries < 1000)
		{
			tries++;
			int i = Main.rand.Next(((Rectangle)(ref scanArea)).Left, ((Rectangle)(ref scanArea)).Right);
			int j = Main.rand.Next(((Rectangle)(ref scanArea)).Top, ((Rectangle)(ref scanArea)).Bottom);
			if (!WorldGen.InWorld(i, j, 0))
			{
				continue;
			}
			if (MiscHelper.SolidTile(Framing.GetTileSafely(i, j)))
			{
				j -= Math.Min(5, j - ((Rectangle)(ref scanArea)).Top);
				if (!WorldGen.InWorld(i, j, 0) || MiscHelper.SolidTile(Framing.GetTileSafely(i, j)))
				{
					continue;
				}
			}
			bool enoughBelow = true;
			bool hasGrassBelow = false;
			bool hasSolidTileBelow = false;
			for (int m = 1; m < scanArea.Height; m++)
			{
				int mj = j + m;
				Tile tileBelow;
				if (m < 5)
				{
					if (mj > ((Rectangle)(ref scanArea)).Bottom || !WorldGen.InWorld(i, mj, 0))
					{
						enoughBelow = false;
						break;
					}
					tileBelow = Framing.GetTileSafely(i, mj);
					if (MiscHelper.SolidTile(tileBelow))
					{
						enoughBelow = false;
						break;
					}
				}
				if (!WorldGen.InWorld(i, mj, 0))
				{
					break;
				}
				tileBelow = Framing.GetTileSafely(i, mj);
				int tileType = ((Tile)(ref tileBelow)).TileType;
				if (MiscHelper.SolidTile(tileBelow))
				{
					hasSolidTileBelow = true;
					if (Sets.Grass[tileType] || Sets.GrassSpecial[tileType] || tileType == 60)
					{
						hasGrassBelow = true;
					}
					break;
				}
			}
			if (!hasSolidTileBelow || !enoughBelow)
			{
				continue;
			}
			bool enoughRight = true;
			for (int n = 0; n < 8; n++)
			{
				int ni = i + n;
				if (ni > ((Rectangle)(ref scanArea)).Right || !WorldGen.InWorld(ni, j, 0))
				{
					enoughRight = false;
					break;
				}
				Tile tileRight = Framing.GetTileSafely(ni, j);
				if (MiscHelper.SolidTile(tileRight) || ((Tile)(ref tileRight)).LiquidAmount > 0)
				{
					enoughRight = false;
					break;
				}
			}
			if (enoughRight)
			{
				goodSpot = new Point(i + 4, j);
				if (hasGrassBelow)
				{
					betterSpot = goodSpot;
					break;
				}
			}
		}
		center = Utils.ToWorldCoordinates((Point)(((_003F?)betterSpot) ?? ((_003F?)goodSpot) ?? Point.Zero), 0f, 0f);
		return center != Vector2.Zero;
	}

	public override void PostAI()
	{
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.frameCounter++;
		if (InWateringAnimation)
		{
			if (((ModProjectile)this).Projectile.frameCounter > 8)
			{
				Projectile projectile2 = ((ModProjectile)this).Projectile;
				projectile2.frame++;
				((ModProjectile)this).Projectile.frameCounter = 0;
			}
			if (((ModProjectile)this).Projectile.frame <= 2 || ((ModProjectile)this).Projectile.frame >= Main.projFrames[((ModProjectile)this).Projectile.type])
			{
				((ModProjectile)this).Projectile.frame = 2;
			}
		}
		else
		{
			if (((ModProjectile)this).Projectile.frameCounter > 8)
			{
				Projectile projectile3 = ((ModProjectile)this).Projectile;
				projectile3.frame++;
				((ModProjectile)this).Projectile.frameCounter = 0;
			}
			if (((ModProjectile)this).Projectile.frame >= Main.projFrames[((ModProjectile)this).Projectile.type])
			{
				((ModProjectile)this).Projectile.frame = 0;
			}
		}
	}
}
