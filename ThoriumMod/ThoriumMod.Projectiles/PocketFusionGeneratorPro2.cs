using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class PocketFusionGeneratorPro2 : ThoriumProjectile
{
	public float rotate;

	public bool pulseShift;

	public float pulseAmount;

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 8;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 46;
		((Entity)((ModProjectile)this).Projectile).height = 58;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 300;
		fadeOutTime = 30;
		fadeOutSpeed = 5;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return new Color(255, 255, 255, 150) * (1f * ((ModProjectile)this).Projectile.Opacity);
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		Color color = new Color(255, 255, 255, 50) * (0.5f * (0.005f * (float)((ModProjectile)this).Projectile.timeLeft));
		Texture2D value = ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Effect", (AssetRequestMode)2).Value;
		Vector2 origin = Utils.Size(value) / 2f;
		Main.EntitySpriteDraw(value, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, color * (0.2f + pulseAmount * 2f), rotate, origin, 1f, (SpriteEffects)0, 0f);
		Main.EntitySpriteDraw(value, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, color * (0.5f - pulseAmount * 2f), 0f - rotate, origin, 1f, (SpriteEffects)1, 0f);
		return true;
	}

	public override void AI()
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			((ModProjectile)this).Projectile.ai[1] += 1f;
			if (((ModProjectile)this).Projectile.ai[1] >= 0f)
			{
				float maxDistSQ = 90000f;
				int index = -1;
				for (int i = 0; i < Main.maxNPCs; i++)
				{
					NPC npc = Main.npc[i];
					if (npc.CanBeChasedBy((object)null, false))
					{
						float distSQ = ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)npc).Center);
						if (distSQ < maxDistSQ && Collision.CanHit(((Entity)((ModProjectile)this).Projectile).Center, 1, 1, ((Entity)npc).Center, 1, 1))
						{
							maxDistSQ = distSQ;
							index = i;
						}
					}
				}
				if (index != -1)
				{
					IEntitySource source_FromThis = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
					Vector2 vector = ((Entity)Main.npc[index]).Center - ((Entity)((ModProjectile)this).Projectile).Center;
					float speed = 15f;
					float mag = ((Vector2)(ref vector)).Length();
					if (mag > speed)
					{
						mag = speed / mag;
						vector *= mag;
					}
					Projectile.NewProjectile(source_FromThis, ((Entity)((ModProjectile)this).Projectile).Center, vector, ModContent.ProjectileType<PocketFusionGeneratorPro3>(), ((ModProjectile)this).Projectile.damage, 1f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
					((ModProjectile)this).Projectile.ai[1] = -10f;
				}
			}
		}
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.rotation += 0.01f;
		rotate += 0.065f;
		if (!pulseShift)
		{
			pulseAmount += 0.0025f;
			if (pulseAmount >= 0.15f)
			{
				pulseShift = true;
			}
		}
		else if (pulseShift)
		{
			pulseAmount -= 0.0025f;
			if (pulseAmount <= 0f)
			{
				pulseShift = false;
			}
		}
		Projectile projectile2 = ((ModProjectile)this).Projectile;
		projectile2.frameCounter++;
		if (((ModProjectile)this).Projectile.frameCounter > 4)
		{
			Projectile projectile3 = ((ModProjectile)this).Projectile;
			projectile3.frame++;
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
		if (((ModProjectile)this).Projectile.frame >= 8)
		{
			((ModProjectile)this).Projectile.frame = 0;
		}
	}
}
