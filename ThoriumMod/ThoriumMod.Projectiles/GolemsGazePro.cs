using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class GolemsGazePro : ModProjectile
{
	public override void SetStaticDefaults()
	{
		Sets.HeldProjDoesNotUsePlayerGfxOffY[((ModProjectile)this).Projectile.type] = true;
	}

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.CloneDefaults(547);
		((Entity)((ModProjectile)this).Projectile).width = 16;
		((Entity)((ModProjectile)this).Projectile).height = 16;
		((ModProjectile)this).Projectile.scale = 1f;
	}

	public override bool PreAI()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, 0.25f, 0.25f, 0.1f);
		ProjectileExtras.YoyoAI(((Entity)((ModProjectile)this).Projectile).whoAmI, 25f, 275f, 18f, 0.25f, delegate
		{
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.frameCounter++;
			if (((ModProjectile)this).Projectile.frameCounter >= 20)
			{
				((ModProjectile)this).Projectile.frameCounter = 0;
				if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
				{
					int num = -1;
					float num2 = 360000f;
					for (int i = 0; i < Main.maxNPCs; i++)
					{
						NPC val = Main.npc[i];
						if (val.CanBeChasedBy((object)null, false))
						{
							float num3 = ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)val).Center);
							if (num3 < num2 && Collision.CanHit(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, ((Entity)val).position, ((Entity)val).width, ((Entity)val).height))
							{
								num2 = num3;
								num = i;
							}
						}
					}
					if (num != -1)
					{
						IEntitySource source_FromThis = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
						Vector2 val2 = ((Entity)Main.npc[num]).Center - ((Entity)((ModProjectile)this).Projectile).Center;
						float num4 = 10f;
						float num5 = ((Vector2)(ref val2)).Length();
						if (num5 > num4)
						{
							num5 = num4 / num5;
							val2 *= num5;
						}
						Projectile.NewProjectile(source_FromThis, ((Entity)((ModProjectile)this).Projectile).Center, val2, ModContent.ProjectileType<GolemsGazePro2>(), (int)((float)((ModProjectile)this).Projectile.damage * 0.5f), ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
					}
				}
			}
		});
		return false;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		ProjectileExtras.DrawString(((Entity)((ModProjectile)this).Projectile).whoAmI);
		return true;
	}

	public override void PostDraw(Color lightColor)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		ProjectileExtras.DrawLikeVanilla(((ModProjectile)this).Projectile, Color.White * 0.5f * ((ModProjectile)this).Projectile.Opacity, ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Glowmask", (AssetRequestMode)2).Value);
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		return false;
	}
}
