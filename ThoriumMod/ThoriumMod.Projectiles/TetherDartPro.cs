using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles;

public class TetherDartPro : ThoriumProjectile
{
	public const int tetherFrameCount = 4;

	public int tetherFrame;

	public int MainIdentity
	{
		get
		{
			return (int)((ModProjectile)this).Projectile.ai[0] - 1;
		}
		set
		{
			((ModProjectile)this).Projectile.ai[0] = value + 1;
		}
	}

	public bool IsSecondary
	{
		get
		{
			if (MainIdentity > -1)
			{
				return MainIdentity < Main.maxProjectiles;
			}
			return false;
		}
	}

	public int SecondaryIdentity
	{
		get
		{
			return (int)((ModProjectile)this).Projectile.ai[1] - 1;
		}
		set
		{
			((ModProjectile)this).Projectile.ai[1] = value + 1;
		}
	}

	public bool IsMain
	{
		get
		{
			if (SecondaryIdentity > -1)
			{
				return SecondaryIdentity < Main.maxProjectiles;
			}
			return false;
		}
	}

	public int MainIndex
	{
		get
		{
			return (int)((ModProjectile)this).Projectile.localAI[0] - 1;
		}
		set
		{
			((ModProjectile)this).Projectile.localAI[0] = value + 1;
		}
	}

	public bool HasMainIndex
	{
		get
		{
			if (MainIndex > -1)
			{
				return MainIndex < Main.maxProjectiles;
			}
			return false;
		}
	}

	public int SecondaryIndex
	{
		get
		{
			return (int)((ModProjectile)this).Projectile.localAI[1] - 1;
		}
		set
		{
			((ModProjectile)this).Projectile.localAI[1] = value + 1;
		}
	}

	public bool HasSecondaryIndex
	{
		get
		{
			if (SecondaryIndex > -1)
			{
				return SecondaryIndex < Main.maxProjectiles;
			}
			return false;
		}
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 14;
		((Entity)((ModProjectile)this).Projectile).height = 14;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Ranged;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 180;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 5;
		forwardRotation = true;
	}

	public override void ModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
		((ModProjectile)this).Projectile.damage = (int)((double)((ModProjectile)this).Projectile.damage * 0.95);
	}

	public override void OnSpawn(IEntitySource source)
	{
		EntitySource_Parent parentSource = (EntitySource_Parent)(object)((source is EntitySource_Parent) ? source : null);
		if (parentSource != null)
		{
			Entity entity = parentSource.Entity;
			Projectile parent = (Projectile)(object)((entity is Projectile) ? entity : null);
			if (parent != null)
			{
				((ModProjectile)this).Projectile.scale = parent.scale;
				((Entity)((ModProjectile)this).Projectile).width = ((Entity)parent).width;
				((Entity)((ModProjectile)this).Projectile).height = ((Entity)parent).height;
				MainIdentity = parent.identity;
			}
		}
	}

	public override void AI()
	{
		SpawnSecondaryDart();
		if (!HandleSecondaryDart() && Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner && !IsSecondary && !IsMain)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.frameCounter++;
		if (((ModProjectile)this).Projectile.frameCounter > 6)
		{
			tetherFrame++;
			if (tetherFrame >= 4)
			{
				tetherFrame = 0;
			}
		}
	}

	private void SpawnSecondaryDart()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer != ((ModProjectile)this).Projectile.owner || IsSecondary || IsMain)
		{
			return;
		}
		float rotation = MathHelper.ToRadians(5f);
		Vector2 position = ((Entity)((ModProjectile)this).Projectile).Center;
		Vector2 initialVel = ((Entity)((ModProjectile)this).Projectile).velocity;
		for (int i = 0; i < 2; i++)
		{
			bool first = i == 0;
			Vector2 perturbedSpeed = Utils.RotatedBy(initialVel, (double)(rotation * (float)Utils.ToDirectionInt(first)), default(Vector2));
			if (!first)
			{
				((Entity)((ModProjectile)this).Projectile).velocity = perturbedSpeed;
				((ModProjectile)this).Projectile.NetSync();
				continue;
			}
			IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
			SecondaryIndex = Projectile.NewProjectile(source, position, perturbedSpeed, ModContent.ProjectileType<TetherDartPro>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
			if (HasSecondaryIndex)
			{
				Projectile secondaryProj = Main.projectile[SecondaryIndex];
				if (secondaryProj != null)
				{
					SecondaryIdentity = secondaryProj.identity;
				}
			}
		}
	}

	private bool HandleSecondaryDart()
	{
		if (IsSecondary)
		{
			Projectile parent = null;
			if (MainIndex <= -1 && ProjectileHelper.NetGetProjectile(((ModProjectile)this).Projectile.owner, MainIdentity, ((ModProjectile)this).Projectile.type, out var index) != null)
			{
				MainIndex = index;
			}
			if (HasMainIndex)
			{
				parent = Main.projectile[MainIndex];
			}
			if (parent == null)
			{
				return false;
			}
			parent = Main.projectile[MainIndex];
			if (!((Entity)parent).active || parent.type != ((ModProjectile)this).Projectile.type)
			{
				return false;
			}
		}
		return true;
	}

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (HasMainIndex && Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			Projectile baseProjectile = Main.projectile[MainIndex];
			float point = 0f;
			if (Collision.CheckAABBvLineCollision(Utils.TopLeft(targetHitbox), Utils.Size(targetHitbox), ((Entity)((ModProjectile)this).Projectile).Center, ((Entity)baseProjectile).Center, 14f, ref point))
			{
				return true;
			}
		}
		return false;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		if (HasMainIndex)
		{
			Texture2D texture = ModContent.Request<Texture2D>("ThoriumMod/Projectiles/TetherDartPro_Chain", (AssetRequestMode)2).Value;
			Vector2 position = ((Entity)((ModProjectile)this).Projectile).Center;
			Vector2 mountedCenter = ((Entity)Main.projectile[MainIndex]).Center;
			Rectangle frame = Utils.Frame(texture, 1, 4, 0, tetherFrame, 0, 0);
			frame.Y += 14 * tetherFrame;
			Vector2 origin = default(Vector2);
			((Vector2)(ref origin))._002Ector((float)texture.Width * 0.2f, (float)texture.Height * 0.2f);
			float num1 = 7f;
			Vector2 vector2_4 = mountedCenter - position;
			float rotation = (float)Math.Atan2(vector2_4.Y, vector2_4.X) - 1.57f;
			bool flag = true;
			if (float.IsNaN(position.X) && float.IsNaN(position.Y))
			{
				flag = false;
			}
			if (float.IsNaN(vector2_4.X) && float.IsNaN(vector2_4.Y))
			{
				flag = false;
			}
			while (flag)
			{
				if ((double)((Vector2)(ref vector2_4)).Length() < (double)num1 + 1.0)
				{
					flag = false;
					continue;
				}
				Vector2 vector2_5 = vector2_4;
				((Vector2)(ref vector2_5)).Normalize();
				position += vector2_5 * num1;
				vector2_4 = mountedCenter - position;
				Main.EntitySpriteDraw(texture, position - Main.screenPosition, (Rectangle?)frame, new Color(255, 255, 255, 0) * 0.75f, rotation, origin, 1f, (SpriteEffects)0, 0f);
			}
		}
		return true;
	}

	public override void PostDraw(Color lightColor)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		ProjectileExtras.DrawLikeVanilla(((ModProjectile)this).Projectile, Color.White * ((ModProjectile)this).Projectile.Opacity, ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Glowmask", (AssetRequestMode)2).Value);
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref SoundID.Item10, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		for (int k = 0; k < 10; k++)
		{
			Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 11, Utils.NextFloat(Main.rand, -3f, 3f), Utils.NextFloat(Main.rand, -3f, 3f), 75, default(Color), 1f).noGravity = true;
		}
		for (int i = 0; i < 6; i++)
		{
			Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 90, Utils.NextFloat(Main.rand, -2f, 2f), Utils.NextFloat(Main.rand, -2f, 2f), 0, default(Color), 1f).noGravity = true;
		}
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		Collision.HitTiles(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).velocity, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height);
		return true;
	}
}
