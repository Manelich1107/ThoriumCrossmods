using System;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles;

public class ZephyrsGripPro : BaseHook
{
	private bool hasValidHatchlingTilePos;

	private bool spawned;

	/// <summary>
	/// If the hook would reach a solid tile the moment it spawns, it cannot spawn a hatchling ever
	/// </summary>
	private bool cannotSpawnHatchling;

	private float distanceToPlayer;

	private bool hatchlingSpawned;

	public Point HatchlingTilePos { get; private set; } = Point.Zero;

	public bool HasHatchlingTilePos => HatchlingTilePos != Point.Zero;

	public int HatchlingDuration { get; private set; }

	public override void SafeSetStaticDefaults()
	{
		Sets.SingleGrappleHook[((ModProjectile)this).Type] = true;
	}

	public override void SetHookDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 18;
		((Entity)((ModProjectile)this).Projectile).height = 18;
	}

	public override float GrappleRange()
	{
		return 150f;
	}

	public override void GrapplePullSpeed(Player player, ref float speed)
	{
		speed = ((player.ownedProjectileCounts[ModContent.ProjectileType<ZephyrsGripHatchlingPro>()] > 0) ? 8f : 9.5f);
	}

	public override void NumGrappleHooks(Player player, ref int numHooks)
	{
		numHooks = 1;
	}

	public override void SendExtraAI(BinaryWriter writer)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		BitsByte flags = default(BitsByte);
		((BitsByte)(ref flags))[0] = cannotSpawnHatchling;
		((BitsByte)(ref flags))[1] = hasValidHatchlingTilePos;
		writer.Write(BitsByte.op_Implicit(flags));
		if (hasValidHatchlingTilePos)
		{
			writer.Write7BitEncodedInt(HatchlingTilePos.X);
			writer.Write7BitEncodedInt(HatchlingTilePos.Y);
		}
	}

	public override void ReceiveExtraAI(BinaryReader reader)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		BitsByte flags = BitsByte.op_Implicit(reader.ReadByte());
		cannotSpawnHatchling = ((BitsByte)(ref flags))[0];
		hasValidHatchlingTilePos = ((BitsByte)(ref flags))[1];
		if (hasValidHatchlingTilePos)
		{
			int x = reader.Read7BitEncodedInt();
			int y = reader.Read7BitEncodedInt();
			HatchlingTilePos = new Point(x, y);
		}
	}

	public override void AI()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		SetHatchlingPos(player);
		SpawnHatchling(player);
		if (base.OldState == 0 && base.State == 1 && hasValidHatchlingTilePos)
		{
			base.State = 0;
			HatchlingTilePos = Utils.ToTileCoordinates(((Entity)((ModProjectile)this).Projectile).Center);
		}
		if (!cannotSpawnHatchling && base.State == 2)
		{
			int hatchlingCount = player.ownedProjectileCounts[ModContent.ProjectileType<ZephyrsGripHatchlingPro>()];
			if (!hatchlingSpawned && hatchlingCount > 0)
			{
				hatchlingSpawned = true;
			}
			float distSQ = ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)player).Center);
			if (hatchlingSpawned && ((distanceToPlayer != 0f && distSQ >= distanceToPlayer - 1f) || hatchlingCount == 0))
			{
				base.State = 1;
			}
			distanceToPlayer = distSQ;
		}
		if (!cannotSpawnHatchling && hatchlingSpawned && base.State == 2)
		{
			((ModProjectile)this).Projectile.rotation = 0f;
			((ModProjectile)this).DrawOriginOffsetY = -10;
			if (base.OldState == 0)
			{
				for (int i = 0; i < 10; i++)
				{
					Dust obj = Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position + new Vector2(0f, (float)((ModProjectile)this).DrawOriginOffsetY), ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 57, Utils.NextFloat(Main.rand, -3f, 3f), Utils.NextFloat(Main.rand, -3f, 3f), 0, default(Color), 1.2f);
					obj.noGravity = true;
					obj.noLight = (obj.noLightEmittence = true);
				}
			}
		}
		else
		{
			((ModProjectile)this).DrawOriginOffsetY = 0;
		}
	}

	private void SpawnHatchling(Player player)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner && !cannotSpawnHatchling && base.State == 0 && HasHatchlingTilePos && !hasValidHatchlingTilePos)
		{
			hasValidHatchlingTilePos = HatchlingPosAbovePlayer(player);
			if (hasValidHatchlingTilePos && player.GetThoriumPlayer().zephyrsGripCanSpawnHatchling)
			{
				((ModProjectile)this).Projectile.netUpdate = true;
				Vector2 hatchlingPos = Utils.ToWorldCoordinates(HatchlingTilePos, 8f, 8f);
				float angleFactor = Math.Abs(0f - Utils.AngleTo(player.MountedCenter, hatchlingPos) - (float)Math.PI / 2f) / ((float)Math.PI / 2f);
				angleFactor = Utils.Remap(angleFactor, 0f, 1f, 0.25f, 0.75f, true);
				HatchlingDuration = (int)(60f * angleFactor);
				Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), hatchlingPos, Vector2.Zero, ModContent.ProjectileType<ZephyrsGripHatchlingPro>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
			}
		}
	}

	public override bool? GrappleCanLatchOnTo(Player player, int x, int y)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		if (hasValidHatchlingTilePos && HatchlingTilePos == new Point(x, y))
		{
			return true;
		}
		return ((ModProjectile)this).GrappleCanLatchOnTo(player, x, y);
	}

	private bool HatchlingPosAbovePlayer(Player player)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (HasHatchlingTilePos)
		{
			return (float)HatchlingTilePos.Y < ((Entity)player).Center.Y / 16f;
		}
		return false;
	}

	private void SetHatchlingPos(Player player)
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer != ((ModProjectile)this).Projectile.owner || cannotSpawnHatchling || base.State != 0)
		{
			return;
		}
		if (!spawned)
		{
			spawned = true;
			if (!player.GetThoriumPlayer().zephyrsGripCanSpawnHatchling || ((Entity)((ModProjectile)this).Projectile).velocity == Vector2.Zero)
			{
				((ModProjectile)this).Projectile.netUpdate = true;
				cannotSpawnHatchling = true;
				return;
			}
		}
		Vector2 direction = Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity);
		if (DoesGrappleLatchToAnythingInRange(player, direction, ((ModProjectile)this).GrappleRange(), out var distanceTravelled))
		{
			if (!HasHatchlingTilePos)
			{
				((ModProjectile)this).Projectile.netUpdate = true;
				cannotSpawnHatchling = true;
			}
			return;
		}
		Point hatchlingTilePos = HatchlingTilePos;
		HatchlingTilePos = Utils.ToTileCoordinates(((Entity)((ModProjectile)this).Projectile).Center + direction * distanceTravelled);
		if (hatchlingTilePos != HatchlingTilePos)
		{
			((ModProjectile)this).Projectile.netUpdate = true;
		}
	}

	public override bool? CanUseGrapple(Player player)
	{
		if (player.ownedProjectileCounts[((ModProjectile)this).Projectile.type] > 0 && player.ownedProjectileCounts[ModContent.ProjectileType<ZephyrsGripHatchlingPro>()] > 0)
		{
			return false;
		}
		return ((ModProjectile)this).CanUseGrapple(player);
	}

	public override void OnKill(int timeLeft)
	{
		Main.player[((ModProjectile)this).Projectile.owner].GetThoriumPlayer().zephyrsGripCanSpawnHatchling = false;
	}

	public override void PostDraw(Color lightColor)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = ModContent.Request<Texture2D>(ChainTexture, (AssetRequestMode)2).Value;
		Texture2D texture2 = ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Effect", (AssetRequestMode)2).Value;
		Vector2 position = ((Entity)((ModProjectile)this).Projectile).Center;
		Vector2 mountedCenter = Main.player[((ModProjectile)this).Projectile.owner].MountedCenter;
		Vector2 toGrapple = mountedCenter - position;
		if (!Utils.HasNaNs(position) && !Utils.HasNaNs(toGrapple))
		{
			float step = texture.Height;
			float rotation = Utils.ToRotation(toGrapple) - (float)Math.PI / 2f;
			while (((Vector2)(ref toGrapple)).Length() >= step + 1f)
			{
				position += Vector2.Normalize(toGrapple) * step;
				toGrapple = mountedCenter - position;
				Main.EntitySpriteDraw(texture, position - Main.screenPosition, (Rectangle?)null, Color.White * ((ModProjectile)this).Projectile.Opacity, rotation, Utils.Size(texture) * 0.5f, 1f, (SpriteEffects)0, 0f);
			}
			ProjectileExtras.DrawLikeVanilla(((ModProjectile)this).Projectile, Color.White * ((ModProjectile)this).Projectile.Opacity, texture2);
		}
	}
}
