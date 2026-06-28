using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.Graphics.Shaders;
using Terraria.ModLoader;
using ThoriumMod.Buffs;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Bard;

public class MarchingBandSetPro : BardProjectile
{
	public float pulse;

	public float pulse2;

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 7;
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 32;
		((Entity)((ModProjectile)this).Projectile).height = 32;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 600;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.netImportant = true;
		((ModProjectile)this).Projectile.usesIDStaticNPCImmunity = true;
		((ModProjectile)this).Projectile.idStaticNPCHitCooldown = 12;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return Color.White * 0.8f;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		Texture2D value = TextureAssets.Projectile[((ModProjectile)this).Projectile.type].Value;
		Rectangle frame = Utils.Frame(value, 1, Main.projFrames[((ModProjectile)this).Projectile.type], 0, ((ModProjectile)this).Projectile.frame, 0, 0);
		Vector2 drawOrigin = default(Vector2);
		((Vector2)(ref drawOrigin))._002Ector((float)((Entity)((ModProjectile)this).Projectile).width * 0.5f, (float)((Entity)((ModProjectile)this).Projectile).height * 0.5f);
		Main.EntitySpriteDraw(value, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)frame, Color.White * 0.45f, ((ModProjectile)this).Projectile.rotation, drawOrigin, 1.1f + pulse, (SpriteEffects)0, 0f);
		return true;
	}

	public override void BardOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.AddBuff(ModContent.BuffType<Stunned>(), 30, false);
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
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_031d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03be: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03da: Unknown result type (might be due to invalid IL or missing references)
		//IL_03df: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		ThoriumPlayer modPlayer = player.GetThoriumPlayer();
		((ModProjectile)this).Projectile.frame = (int)(((ModProjectile)this).Projectile.ai[1] - 1f);
		((ModProjectile)this).Projectile.ai[0] += 1f;
		if (!(((ModProjectile)this).Projectile.ai[0] > 30f))
		{
			return;
		}
		if (((ModProjectile)this).Projectile.ai[1] == 1f)
		{
			modPlayer.setMarchingBand_1 = ((Entity)((ModProjectile)this).Projectile).Center;
		}
		else if (((ModProjectile)this).Projectile.ai[1] == 2f)
		{
			modPlayer.setMarchingBand_2 = ((Entity)((ModProjectile)this).Projectile).Center;
		}
		else if (((ModProjectile)this).Projectile.ai[1] == 3f)
		{
			modPlayer.setMarchingBand_3 = ((Entity)((ModProjectile)this).Projectile).Center;
		}
		else if (((ModProjectile)this).Projectile.ai[1] == 4f)
		{
			modPlayer.setMarchingBand_4 = ((Entity)((ModProjectile)this).Projectile).Center;
		}
		else if (((ModProjectile)this).Projectile.ai[1] == 5f)
		{
			modPlayer.setMarchingBand_5 = ((Entity)((ModProjectile)this).Projectile).Center;
		}
		else if (((ModProjectile)this).Projectile.ai[1] == 6f)
		{
			modPlayer.setMarchingBand_6 = ((Entity)((ModProjectile)this).Projectile).Center;
		}
		else if (((ModProjectile)this).Projectile.ai[1] == 7f)
		{
			modPlayer.setMarchingBand_7 = ((Entity)((ModProjectile)this).Projectile).Center;
		}
		if (pulse2 == 0f)
		{
			pulse += 0.04f;
			if ((double)pulse >= 0.4)
			{
				pulse2 = 1f;
			}
		}
		else if (pulse2 == 1f)
		{
			pulse -= 0.04f;
			if (pulse <= 0f)
			{
				pulse2 = 0f;
			}
		}
		Vector2 targetPos = ((Entity)player).Center;
		float speed = 5f;
		if (((ModProjectile)this).Projectile.ai[1] > 1f)
		{
			if (((ModProjectile)this).Projectile.ai[1] == 2f)
			{
				targetPos = modPlayer.setMarchingBand_1;
			}
			else if (((ModProjectile)this).Projectile.ai[1] == 3f)
			{
				targetPos = modPlayer.setMarchingBand_2;
			}
			else if (((ModProjectile)this).Projectile.ai[1] == 4f)
			{
				targetPos = modPlayer.setMarchingBand_3;
			}
			else if (((ModProjectile)this).Projectile.ai[1] == 5f)
			{
				targetPos = modPlayer.setMarchingBand_4;
			}
			else if (((ModProjectile)this).Projectile.ai[1] == 6f)
			{
				targetPos = modPlayer.setMarchingBand_5;
			}
			else if (((ModProjectile)this).Projectile.ai[1] == 7f)
			{
				targetPos = modPlayer.setMarchingBand_6;
			}
		}
		if (!modPlayer.setMarchingBand.Active || modPlayer.OutOfCombat || player.dead)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		((ModProjectile)this).Projectile.timeLeft = 60;
		float distSQ = ((Entity)((ModProjectile)this).Projectile).DistanceSQ(targetPos);
		if (distSQ > 4000000f)
		{
			((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center;
		}
		else if (distSQ > 2250000f)
		{
			speed = 10f;
			((ModProjectile)this).Projectile.extraUpdates = 5;
		}
		else if (distSQ > 360000f)
		{
			speed = 8f;
			((ModProjectile)this).Projectile.extraUpdates = 3;
		}
		else if (distSQ > 160000f)
		{
			speed = 8f;
			((ModProjectile)this).Projectile.extraUpdates = 2;
		}
		else if (distSQ > 40000f)
		{
			speed = 3f;
			((ModProjectile)this).Projectile.extraUpdates = 1;
		}
		else
		{
			speed = 5f;
			((ModProjectile)this).Projectile.extraUpdates = 0;
		}
		Vector2 directionTo = ((Entity)((ModProjectile)this).Projectile).DirectionTo(targetPos);
		float inertia = 20f;
		((Entity)((ModProjectile)this).Projectile).velocity = (((Entity)((ModProjectile)this).Projectile).velocity * inertia + directionTo * speed) / (inertia + 1f);
	}

	public override void OnKill(int timeLeft)
	{
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.netUpdate = true;
		int dustColor = 90;
		int shadeColor = 0;
		if (((ModProjectile)this).Projectile.ai[1] == 2f)
		{
			shadeColor = 6;
		}
		if (((ModProjectile)this).Projectile.ai[1] == 3f)
		{
			dustColor = 87;
		}
		if (((ModProjectile)this).Projectile.ai[1] == 4f)
		{
			dustColor = 89;
		}
		if (((ModProjectile)this).Projectile.ai[1] == 5f)
		{
			dustColor = 92;
		}
		if (((ModProjectile)this).Projectile.ai[1] == 6f)
		{
			dustColor = 88;
		}
		if (((ModProjectile)this).Projectile.ai[1] == 7f)
		{
			dustColor = 86;
		}
		for (int k = 0; k < 10; k++)
		{
			Dust obj = Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).Center, 10, 10, dustColor, Utils.NextFloat(Main.rand, -3f, 3f), Utils.NextFloat(Main.rand, -3f, 3f), 75, default(Color), 1.15f);
			obj.shader = GameShaders.Armor.GetSecondaryShader(shadeColor, Main.LocalPlayer);
			obj.noGravity = true;
		}
	}
}
