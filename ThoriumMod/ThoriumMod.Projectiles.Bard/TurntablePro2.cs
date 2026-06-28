using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Graphics.Shaders;
using Terraria.ModLoader;
using ThoriumMod.Buffs;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Bard;

public class TurntablePro2 : BardProjectile
{
	public override string Texture => "ThoriumMod/Empty";

	public override BardInstrumentType InstrumentType => BardInstrumentType.Electronic;

	public override void SetStaticDefaults()
	{
		((ModType)this).SetStaticDefaults();
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 20;
		((Entity)((ModProjectile)this).Projectile).height = 20;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.timeLeft = 120;
		((ModProjectile)this).Projectile.extraUpdates = 1;
	}

	public override void BardOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.AddBuff(ModContent.BuffType<Charmed>(), 120, false);
	}

	public override void BardModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		((HitModifiers)(ref modifiers)).HitDirectionOverride = ((!(((Entity)target).Center.X < ((Entity)player).Center.X)) ? 1 : (-1));
	}

	public override void AI()
	{
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		int shaderType = 1;
		if (((ModProjectile)this).Projectile.ai[1] > 17f)
		{
			shaderType = 37;
		}
		else if (((ModProjectile)this).Projectile.ai[1] > 14f)
		{
			shaderType = 33;
		}
		else if (((ModProjectile)this).Projectile.ai[1] > 11f)
		{
			shaderType = 0;
		}
		else if (((ModProjectile)this).Projectile.ai[1] > 8f)
		{
			shaderType = 14;
		}
		else if (((ModProjectile)this).Projectile.ai[1] > 5f)
		{
			shaderType = 10;
		}
		else if (((ModProjectile)this).Projectile.ai[1] > 2f)
		{
			shaderType = 6;
		}
		if (((ModProjectile)this).Projectile.ai[0] > 0f)
		{
			for (int num452 = 0; num452 < 3; num452++)
			{
				Vector2 vector36 = ((Entity)((ModProjectile)this).Projectile).Center;
				vector36 -= ((Entity)((ModProjectile)this).Projectile).velocity * ((float)num452 * 0.25f);
				int num453 = Dust.NewDust(vector36, 2, 2, 92, 0f, 0f, 0, default(Color), 1f);
				Main.dust[num453].shader = GameShaders.Armor.GetSecondaryShader(shaderType, Main.LocalPlayer);
				Main.dust[num453].noGravity = true;
				Main.dust[num453].position = vector36;
				Dust obj = Main.dust[num453];
				obj.velocity *= 0.2f;
			}
		}
		else if (((ModProjectile)this).Projectile.ai[0] <= 0f && ((Entity)(object)((ModProjectile)this).Projectile).IsOnStandableGround())
		{
			((ModProjectile)this).Projectile.ai[0] += 1f;
			((ModProjectile)this).Projectile.extraUpdates = 2;
			((ModProjectile)this).Projectile.timeLeft = 60;
			float scale = ((!(((ModProjectile)this).Projectile.ai[1] > 7f)) ? (1f + 0.1f * (2f * (14f - ((ModProjectile)this).Projectile.ai[1]))) : (1f + 0.1f * (2f * ((ModProjectile)this).Projectile.ai[1])));
			((Entity)((ModProjectile)this).Projectile).velocity.Y = 0f - 5f / scale;
			for (int k = 0; k < 10; k++)
			{
				int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).Center, 10, 10, 92, Utils.NextFloat(Main.rand, -2f, 2f), Utils.NextFloat(Main.rand, -2f, 2f), 0, default(Color), 1f);
				Main.dust[dust].shader = GameShaders.Armor.GetSecondaryShader(shaderType, Main.LocalPlayer);
				Main.dust[dust].noGravity = true;
			}
		}
	}
}
