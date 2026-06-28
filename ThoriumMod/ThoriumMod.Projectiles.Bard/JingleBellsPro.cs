using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Bard;

public class JingleBellsPro : BardProjectile
{
	public override BardInstrumentType InstrumentType => BardInstrumentType.Percussion;

	public override void SetStaticDefaults()
	{
		Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] = 10;
		Sets.TrailingMode[((ModProjectile)this).Projectile.type] = 0;
		Main.projFrames[((ModProjectile)this).Projectile.type] = 2;
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 10;
		((Entity)((ModProjectile)this).Projectile).height = 10;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.timeLeft = 240;
		forwardRotation = true;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture2D = TextureAssets.Projectile[((ModProjectile)this).Projectile.type].Value;
		Rectangle frame = Utils.Frame(texture2D, 1, Main.projFrames[((ModProjectile)this).Projectile.type], 0, ((ModProjectile)this).Projectile.frame, 0, 0);
		Vector2 drawOrigin = default(Vector2);
		((Vector2)(ref drawOrigin))._002Ector((float)texture2D.Width * 0.5f, (float)((Entity)((ModProjectile)this).Projectile).height * 0.5f);
		for (int k = ((ModProjectile)this).Projectile.oldPos.Length - 1; k > 0; k--)
		{
			Vector2 drawPos = ((ModProjectile)this).Projectile.oldPos[k] - Main.screenPosition + drawOrigin + new Vector2(0f, ((ModProjectile)this).Projectile.gfxOffY);
			Color color = ((ModProjectile)this).Projectile.GetAlpha(Color.White * (0.1f + 0.01f * (float)((ModProjectile)this).Projectile.timeLeft)) * ((float)(((ModProjectile)this).Projectile.oldPos.Length - k) / (float)((ModProjectile)this).Projectile.oldPos.Length);
			Main.EntitySpriteDraw(texture2D, drawPos, (Rectangle?)frame, color, ((ModProjectile)this).Projectile.rotation, drawOrigin, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		}
		return true;
	}

	public override void ModifyDamageHitbox(ref Rectangle hitbox)
	{
		if (((ModProjectile)this).Projectile.ai[1] > 0f)
		{
			((Rectangle)(ref hitbox)).Inflate(8, 8);
		}
	}

	public override void BardOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.ai[1] > 0f)
		{
			target.AddBuff(44, 300, false);
			for (int k = 0; k < 15; k++)
			{
				Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 92, (float)Main.rand.Next(-4, 5), (float)Main.rand.Next(-4, 5), 0, default(Color), 1.25f).noGravity = true;
			}
		}
	}

	public override void BardModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.ai[1] > 0f)
		{
			ref StatModifier sourceDamage = ref modifiers.SourceDamage;
			sourceDamage += 1f;
		}
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return Color.White * (0.25f + 0.01f * (float)((ModProjectile)this).Projectile.timeLeft);
	}

	public override void AI()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		Projectile projectile = ((ModProjectile)this).Projectile;
		((Entity)projectile).velocity = ((Entity)projectile).velocity * 0.99f;
		int dustType = 87;
		float scale = 1f;
		if (((ModProjectile)this).Projectile.ai[1] > 0f)
		{
			((ModProjectile)this).Projectile.frame = 1;
			dustType = 92;
			scale = 1.75f;
		}
		else
		{
			((ModProjectile)this).Projectile.frame = 0;
			for (int i = 0; i < Main.maxProjectiles; i++)
			{
				Projectile ice = Main.projectile[i];
				if (((Entity)ice).active && ice.owner == ((ModProjectile)this).Projectile.owner && ice.type == ModContent.ProjectileType<JingleBellsPro2>() && ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)ice).Center) < 900f)
				{
					((ModProjectile)this).Projectile.ai[1] = 1f;
					for (int k = 0; k < 10; k++)
					{
						Dust.NewDustDirect(((Entity)ice).Center, 10, 10, 88, (float)Main.rand.Next(-3, 4), (float)Main.rand.Next(-3, 4), 0, default(Color), 1f).noGravity = true;
					}
					SoundEngine.PlaySound(ref SoundID.Item9, (Vector2?)((Entity)ice).position, (SoundUpdateCallback)null);
					((ModProjectile)this).Projectile.extraUpdates = 1;
					break;
				}
			}
		}
		int numDusts = 3;
		for (int j = 0; j < numDusts; j++)
		{
			Vector2 offset = ((Entity)((ModProjectile)this).Projectile).velocity / (float)numDusts * (float)j;
			Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center - offset, dustType, (Vector2?)Vector2.Zero, 0, default(Color), scale).noGravity = true;
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.ai[1] > 0f)
		{
			for (int k = 0; k < 10; k++)
			{
				Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 92, (float)Main.rand.Next(-4, 5), (float)Main.rand.Next(-4, 5), 0, default(Color), 1.35f).noGravity = true;
			}
		}
		else
		{
			for (int i = 0; i < 10; i++)
			{
				Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 87, (float)Main.rand.Next(-4, 5), (float)Main.rand.Next(-4, 5), 0, default(Color), 1.25f).noGravity = true;
			}
		}
	}
}
