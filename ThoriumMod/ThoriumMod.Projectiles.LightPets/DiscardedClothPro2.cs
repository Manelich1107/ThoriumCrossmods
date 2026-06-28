using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.LightPets;

public class DiscardedClothPro2 : ModProjectile
{
	public bool rotateSwap;

	public const int GlowFrameCount = 4;

	public int glowFrameCounter;

	public int glowFrame;

	public float glowRotation;

	public Vector2 rotVec = new Vector2(0f, 40f);

	public float rot;

	public ref float RotIndex => ref ((ModProjectile)this).Projectile.ai[0];

	public int ParentIdentity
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

	public int ParentIndex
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

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 1;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 20;
		((Entity)((ModProjectile)this).Projectile).height = 20;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 60;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.netImportant = true;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		Texture2D value = ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Back", (AssetRequestMode)2).Value;
		Rectangle frame = Utils.Frame(value, 1, 4, 0, glowFrame, 0, 0);
		Vector2 drawOrigin = Utils.Size(frame) / 2f;
		Vector2 drawPos = ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition;
		Main.EntitySpriteDraw(value, drawPos, (Rectangle?)frame, new Color(255, 255, 255, 0) * 0.25f * ((ModProjectile)this).Projectile.Opacity, glowRotation, drawOrigin, 0.65f, (SpriteEffects)0, 0f);
		Main.EntitySpriteDraw(value, drawPos, (Rectangle?)frame, new Color(255, 255, 255, 0) * 0.45f * ((ModProjectile)this).Projectile.Opacity, 0f - glowRotation, drawOrigin, 0.55f, (SpriteEffects)0, 0f);
		return true;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		return new Color(255, 255, 255, 200) * 1f;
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
				ParentIdentity = parent.identity;
			}
		}
	}

	public override void AI()
	{
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		if (ParentIdentity <= -1 || ParentIdentity > Main.maxProjectiles)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		Projectile parent = null;
		if (ParentIndex <= -1 && ProjectileHelper.NetGetProjectile(((ModProjectile)this).Projectile.owner, ParentIdentity, ModContent.ProjectileType<DiscardedClothPro>(), out var index) != null)
		{
			ParentIndex = index;
		}
		if (ParentIndex > -1 && ParentIndex <= Main.maxProjectiles)
		{
			parent = Main.projectile[ParentIndex];
		}
		if (parent == null)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		parent = Main.projectile[ParentIndex];
		if (!((Entity)parent).active || parent.type != ModContent.ProjectileType<DiscardedClothPro>())
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		((ModProjectile)this).Projectile.timeLeft = 6;
		rot += 0.025f;
		((Entity)((ModProjectile)this).Projectile).Center = ((Entity)parent).Center + Utils.RotatedBy(rotVec, (double)(rot + RotIndex * ((float)Math.PI / 3f)), default(Vector2));
		glowRotation += 0.05f;
		glowFrameCounter++;
		if (glowFrameCounter > 10)
		{
			glowFrameCounter = 0;
			glowFrame++;
			if (glowFrame >= 4)
			{
				glowFrame = 0;
			}
		}
		float flux = 0f;
		if (((ModProjectile)this).Projectile.rotation > 0.1f || ((ModProjectile)this).Projectile.rotation < -0.1f)
		{
			flux = 0.001f * (1f - Math.Abs(((ModProjectile)this).Projectile.rotation));
		}
		if (!rotateSwap)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.rotation += 0.01f - flux;
			if (((ModProjectile)this).Projectile.rotation > 0.2f)
			{
				rotateSwap = true;
			}
		}
		else
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.rotation -= 0.01f - flux;
			if (((ModProjectile)this).Projectile.rotation < -0.2f)
			{
				rotateSwap = false;
			}
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		for (int k = 0; k < 8; k++)
		{
			Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, 10, 10, 174, Utils.NextFloat(Main.rand, -2f, 2f), Utils.NextFloat(Main.rand, -2f, 2f), 0, default(Color), 1f).noGravity = true;
		}
	}
}
