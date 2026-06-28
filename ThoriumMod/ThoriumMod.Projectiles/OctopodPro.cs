using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.Enums;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.WorldBuilding;

namespace ThoriumMod.Projectiles;

/// <summary>
/// Base projectile for any weapon using a Sleepy Octopod-style weapon (aiStyle = 140).
/// </summary>
public abstract class OctopodPro : ThoriumProjectile
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static TileActionAttempt _003C0_003E__CutTiles;
	}

	/// <summary>
	/// The dust type spawned when the weapon is ready to create the shockwave.
	/// </summary>
	public int dustType = 55;

	/// <summary>
	/// The scale of the fully-spun weapon's dust.
	/// </summary>
	public float dustScale = 1f;

	/// <summary>
	/// Whether the fully-spun weapon's dust should not produce light.
	/// </summary>
	public bool dustNoLight;

	/// <summary>
	/// The shockwave projectile spawned when the weapon is spun fully and hitting a tile.
	/// </summary>
	public int shockwaveProjectile = 698;

	/// <summary>
	/// The horizontal offset for the spawned shockwave projectile.
	/// </summary>
	public float shockwaveXOffset = 20f;

	/// <summary>
	/// The vertical offset for the spawned shockwave projectile.
	/// </summary>
	public float shockwaveYOffset = -60f;

	/// <summary>
	/// The damage multiplier for the shockwave projectile spawned by the weapon.
	/// </summary>
	public float shockwaveDamageMultiplier = 2f;

	public sealed override void SetStaticDefaults()
	{
		Sets.DontAttachHideToAlpha[((ModProjectile)this).Projectile.type] = true;
		Sets.HeldProjDoesNotUsePlayerGfxOffY[((ModProjectile)this).Projectile.type] = true;
		SafeSetStaticDefaults();
	}

	/// <summary>
	/// Use this instead of SetStaticDefaults
	/// </summary>
	public virtual void SafeSetStaticDefaults()
	{
	}

	public sealed override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 16;
		((Entity)((ModProjectile)this).Projectile).height = 16;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.hide = true;
		((ModProjectile)this).Projectile.ownerHitCheck = true;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Melee;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 12;
		dustType = 55;
		dustScale = 1f;
		dustNoLight = false;
		shockwaveProjectile = 698;
		shockwaveXOffset = 20f;
		shockwaveYOffset = -60f;
		shockwaveDamageMultiplier = 2f;
		SafeSetDefaults();
	}

	/// <summary>
	/// Use this instead of SetDefaults
	/// </summary>
	public virtual void SafeSetDefaults()
	{
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		Vector2 drawPos = ((Entity)((ModProjectile)this).Projectile).position + new Vector2((float)((Entity)((ModProjectile)this).Projectile).width, (float)((Entity)((ModProjectile)this).Projectile).height) / 2f + Vector2.UnitY * ((ModProjectile)this).Projectile.gfxOffY - Main.screenPosition;
		Texture2D texture = TextureAssets.Projectile[((ModProjectile)this).Projectile.type].Value;
		Color color = ((ModProjectile)this).Projectile.GetAlpha(lightColor);
		Vector2 origin = new Vector2((float)texture.Width, (float)texture.Height) / 2f;
		Rectangle frame = Utils.Frame(texture, 1, Main.projFrames[((ModProjectile)this).Projectile.type], 0, ((ModProjectile)this).Projectile.frame, 0, 0);
		Main.EntitySpriteDraw(texture, drawPos, (Rectangle?)frame, color, ((ModProjectile)this).Projectile.rotation, origin, ((ModProjectile)this).Projectile.scale, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection <= 0), 0f);
		return false;
	}

	public sealed override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.ai[0] >= 42f)
		{
			((ModProjectile)this).Projectile.localAI[1] = 1f;
		}
		SafeOnHitNPC(target, hit, damageDone);
	}

	/// <summary>
	/// Use this instead of OnHitNPC
	/// </summary>
	public virtual void SafeOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
	}

	public override void CutTiles()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Expected O, but got Unknown
		float num5 = 40f;
		float f = ((ModProjectile)this).Projectile.rotation - (float)Math.PI / 4f * (float)Math.Sign(((Entity)((ModProjectile)this).Projectile).velocity.X);
		DelegateMethods.tilecut_0 = (TileCuttingContext)2;
		Vector2 val = ((Entity)((ModProjectile)this).Projectile).Center + Utils.ToRotationVector2(f) * (0f - num5);
		Vector2 val2 = ((Entity)((ModProjectile)this).Projectile).Center + Utils.ToRotationVector2(f) * num5;
		float num6 = (float)((Entity)((ModProjectile)this).Projectile).width * ((ModProjectile)this).Projectile.scale;
		object obj = _003C_003EO._003C0_003E__CutTiles;
		if (obj == null)
		{
			TileActionAttempt val3 = DelegateMethods.CutTiles;
			_003C_003EO._003C0_003E__CutTiles = val3;
			obj = (object)val3;
		}
		Utils.PlotTileLine(val, val2, num6, (TileActionAttempt)obj);
	}

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		float f = ((ModProjectile)this).Projectile.rotation - (float)Math.PI / 4f * (float)Math.Sign(((Entity)((ModProjectile)this).Projectile).velocity.X);
		float collisionPoint2 = 0f;
		float num = 50f;
		return Collision.CheckAABBvLineCollision(Utils.TopLeft(targetHitbox), Utils.Size(targetHitbox), ((Entity)((ModProjectile)this).Projectile).Center + Utils.ToRotationVector2(f) * (0f - num), ((Entity)((ModProjectile)this).Projectile).Center + Utils.ToRotationVector2(f) * num, 23f * ((ModProjectile)this).Projectile.scale, ref collisionPoint2);
	}

	public sealed override void AI()
	{
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_031e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0324: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0341: Unknown result type (might be due to invalid IL or missing references)
		//IL_034b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0352: Unknown result type (might be due to invalid IL or missing references)
		//IL_035c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0361: Unknown result type (might be due to invalid IL or missing references)
		//IL_0366: Unknown result type (might be due to invalid IL or missing references)
		//IL_0377: Unknown result type (might be due to invalid IL or missing references)
		//IL_037e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0383: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03db: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0600: Unknown result type (might be due to invalid IL or missing references)
		//IL_0605: Unknown result type (might be due to invalid IL or missing references)
		//IL_0543: Unknown result type (might be due to invalid IL or missing references)
		//IL_0556: Unknown result type (might be due to invalid IL or missing references)
		//IL_055b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0560: Unknown result type (might be due to invalid IL or missing references)
		//IL_059c: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_050e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0510: Unknown result type (might be due to invalid IL or missing references)
		//IL_0516: Unknown result type (might be due to invalid IL or missing references)
		//IL_0523: Unknown result type (might be due to invalid IL or missing references)
		//IL_0529: Expected O, but got Unknown
		//IL_052e: Expected O, but got Unknown
		//IL_0447: Unknown result type (might be due to invalid IL or missing references)
		//IL_044e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0453: Unknown result type (might be due to invalid IL or missing references)
		//IL_047e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0484: Unknown result type (might be due to invalid IL or missing references)
		//IL_0492: Unknown result type (might be due to invalid IL or missing references)
		//IL_049c: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c5: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.alpha > 0)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.alpha -= 85;
			if (((ModProjectile)this).Projectile.alpha <= 0)
			{
				((ModProjectile)this).Projectile.alpha = 0;
			}
		}
		float num = 50f;
		float num2 = 2f;
		int num4 = (int)((float)((ModProjectile)this).Projectile.damage * shockwaveDamageMultiplier);
		int num5 = Math.Sign(((Entity)((ModProjectile)this).Projectile).velocity.X);
		float num6 = ((ModProjectile)this).Projectile.ai[0] / num;
		float scaleFactor = 20f;
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		Vector2 value = player.RotatedRelativePoint(player.MountedCenter, false, true);
		Vector2 vector = Vector2.Zero;
		if (player.dead)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		((Entity)((ModProjectile)this).Projectile).velocity = new Vector2((float)num5, 0f);
		if (((ModProjectile)this).Projectile.ai[0] == 0f)
		{
			((ModProjectile)this).Projectile.rotation = Utils.ToRotation(new Vector2((float)num5, 0f - player.gravDir)) + -(float)Math.PI / 4f + (float)Math.PI;
			if (((Entity)((ModProjectile)this).Projectile).velocity.X < 0f)
			{
				Projectile projectile2 = ((ModProjectile)this).Projectile;
				projectile2.rotation -= (float)Math.PI / 2f;
			}
		}
		((ModProjectile)this).Projectile.ai[0] += 1f;
		Projectile projectile3 = ((ModProjectile)this).Projectile;
		projectile3.rotation += (float)Math.PI * 2f * num2 / num * (float)num5;
		bool flag = ((ModProjectile)this).Projectile.ai[0] == (float)(int)(num / 2f);
		if (((ModProjectile)this).Projectile.ai[0] >= num || (flag && !player.controlUseItem))
		{
			((ModProjectile)this).Projectile.Kill();
			player.reuseDelay = 10;
		}
		else if (flag)
		{
			Vector2 mouseWorld = Main.MouseWorld;
			int num8 = ((((Entity)player).DirectionTo(mouseWorld).X > 0f) ? 1 : (-1));
			if ((float)num8 != ((Entity)((ModProjectile)this).Projectile).velocity.X)
			{
				player.ChangeDir(num8);
				((Entity)((ModProjectile)this).Projectile).velocity = new Vector2((float)num8, 0f);
				((ModProjectile)this).Projectile.netUpdate = true;
				Projectile projectile4 = ((ModProjectile)this).Projectile;
				projectile4.rotation -= (float)Math.PI;
			}
		}
		float num9 = ((ModProjectile)this).Projectile.rotation - (float)Math.PI / 4f * (float)num5;
		vector = Utils.ToRotationVector2(num9 + ((num5 == -1) ? ((float)Math.PI) : 0f)) * (((ModProjectile)this).Projectile.ai[0] / num) * scaleFactor;
		Vector2 vector2 = ((Entity)((ModProjectile)this).Projectile).Center + Utils.ToRotationVector2(num9 + ((num5 == -1) ? ((float)Math.PI) : 0f)) * 30f;
		if (Utils.NextBool(Main.rand, 2))
		{
			Dust dust = Dust.NewDustDirect(vector2 - new Vector2(5f), 10, 10, 31, ((Entity)player).velocity.X, ((Entity)player).velocity.Y, 150, default(Color), 1f);
			dust.velocity = ((Entity)((ModProjectile)this).Projectile).DirectionTo(dust.position) * 0.1f + dust.velocity * 0.1f;
		}
		if (num6 >= 0.75f)
		{
			Dust dust2 = Dust.NewDustDirect(vector2 - new Vector2(5f), 10, 10, dustType, ((Entity)player).velocity.X, ((Entity)player).velocity.Y, 50, default(Color), 1f);
			dust2.velocity = ((Entity)((ModProjectile)this).Projectile).DirectionTo(dust2.position) * 0.1f + dust2.velocity * 0.1f;
			dust2.noGravity = true;
			dust2.scale = dustScale;
		}
		if (((ModProjectile)this).Projectile.ai[0] >= num - 8f && ((ModProjectile)this).Projectile.ai[0] < num - 2f)
		{
			for (int i = 0; i < 5; i++)
			{
				Dust obj = Dust.NewDustDirect(vector2 - new Vector2(5f), 10, 10, dustType, ((Entity)player).velocity.X, ((Entity)player).velocity.Y, 50, default(Color), 1f);
				obj.velocity *= 1.2f;
				obj.noGravity = true;
				obj.scale = dustScale + 0.1f;
			}
		}
		if (((ModProjectile)this).Projectile.ai[0] == num - 3f && ((ModProjectile)this).Projectile.owner == Main.myPlayer)
		{
			Point val = default(Point);
			if (((ModProjectile)this).Projectile.localAI[1] == 1f || WorldUtils.Find(Utils.ToTileCoordinates(vector2), Searches.Chain((GenSearch)new Down(4), (GenCondition[])(object)new GenCondition[1] { (GenCondition)new IsSolid() }), ref val))
			{
				Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), vector2 + new Vector2((float)(int)((float)num5 * shockwaveXOffset), shockwaveYOffset), Vector2.Zero, shockwaveProjectile, num4, 0f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
				SoundEngine.PlaySound(ref SoundID.DD2_MonkStaffGroundImpact, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
			}
			else
			{
				SoundEngine.PlaySound(ref SoundID.DD2_MonkStaffGroundMiss, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
			}
		}
		((Entity)((ModProjectile)this).Projectile).position = value - ((Entity)((ModProjectile)this).Projectile).Size / 2f;
		Projectile projectile5 = ((ModProjectile)this).Projectile;
		((Entity)projectile5).position = ((Entity)projectile5).position + vector;
		((ModProjectile)this).Projectile.spriteDirection = ((Entity)((ModProjectile)this).Projectile).direction;
		((ModProjectile)this).Projectile.gfxOffY = player.gfxOffY;
		((ModProjectile)this).Projectile.timeLeft = 2;
		player.ChangeDir(((Entity)((ModProjectile)this).Projectile).direction);
		player.heldProj = ((Entity)((ModProjectile)this).Projectile).whoAmI;
		player.itemTime = 2;
		player.itemAnimation = 2;
		player.itemRotation = MathHelper.WrapAngle(((ModProjectile)this).Projectile.rotation);
		SafeAI();
	}

	/// <summary>
	/// Use this instead of AI
	/// </summary>
	public virtual void SafeAI()
	{
	}

	public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
	{
		behindNPCsAndTiles.Add(index);
	}
}
