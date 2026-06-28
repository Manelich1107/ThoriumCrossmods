using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Healer;

public class PoisonPricklerPro2 : ThoriumProjectile
{
	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 2;
	}

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((Entity)((ModProjectile)this).Projectile).width = 28;
		((Entity)((ModProjectile)this).Projectile).height = 28;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.scale = 1f;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Magic;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 300;
		((ModProjectile)this).Projectile.usesIDStaticNPCImmunity = true;
		((ModProjectile)this).Projectile.idStaticNPCHitCooldown = 20;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		if (Main.player[((ModProjectile)this).Projectile.owner].GetThoriumPlayer().darkAura)
		{
			target.AddBuff(70, 36, false);
		}
		else
		{
			target.AddBuff(20, 180, false);
		}
	}

	public virtual bool SpecialAI(Player player)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			Vector2 PC = ((Entity)((ModProjectile)this).Projectile).position + new Vector2((float)(((Entity)((ModProjectile)this).Projectile).width / 2), (float)(((Entity)((ModProjectile)this).Projectile).height / 2));
			int Projectile_Type = ((!(((ModProjectile)this).Projectile.ai[1] >= 3f)) ? ModContent.ProjectileType<PoisonPricklerPro2>() : ModContent.ProjectileType<PoisonPricklerPro3>());
			IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
			if ((int)((ModProjectile)this).Projectile.ai[1] % 3 == 0)
			{
				Vector2 MemoryUnit = default(Vector2);
				((Vector2)(ref MemoryUnit))._002Ector(((Entity)((ModProjectile)this).Projectile).velocity.X, ((Entity)((ModProjectile)this).Projectile).velocity.Y);
				float RotatoryAngle = (float)Math.PI / 8f * (float)Main.rand.NextDouble();
				((Entity)((ModProjectile)this).Projectile).velocity = RotateAboutOrigin(MemoryUnit, RotatoryAngle);
				int Projectile_Index = Projectile.NewProjectile(source, PC.X + ((Entity)((ModProjectile)this).Projectile).velocity.X, PC.Y + ((Entity)((ModProjectile)this).Projectile).velocity.Y, ((Entity)((ModProjectile)this).Projectile).velocity.X, ((Entity)((ModProjectile)this).Projectile).velocity.Y, Projectile_Type, ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
				Projectile obj = Main.projectile[Projectile_Index];
				obj.damage = ((ModProjectile)this).Projectile.damage;
				obj.ai[1] = ((ModProjectile)this).Projectile.ai[1] + 1f;
				NetMessage.SendData(27, -1, -1, (NetworkText)null, Projectile_Index, 0f, 0f, 0f, 0, 0, 0);
				RotatoryAngle = (float)Math.PI / 8f * (float)Main.rand.NextDouble();
				((Entity)((ModProjectile)this).Projectile).velocity = RotateAboutOrigin(MemoryUnit, 0f - RotatoryAngle);
				Projectile_Index = Projectile.NewProjectile(source, PC.X + ((Entity)((ModProjectile)this).Projectile).velocity.X, PC.Y + ((Entity)((ModProjectile)this).Projectile).velocity.Y, ((Entity)((ModProjectile)this).Projectile).velocity.X, ((Entity)((ModProjectile)this).Projectile).velocity.Y, Projectile_Type, ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
				Projectile obj2 = Main.projectile[Projectile_Index];
				obj2.damage = ((ModProjectile)this).Projectile.damage;
				obj2.ai[1] = ((ModProjectile)this).Projectile.ai[1] + 1f;
				NetMessage.SendData(27, -1, -1, (NetworkText)null, Projectile_Index, 0f, 0f, 0f, 0, 0, 0);
			}
			else
			{
				int Projectile_Index2 = Projectile.NewProjectile(source, PC.X + ((Entity)((ModProjectile)this).Projectile).velocity.X, PC.Y + ((Entity)((ModProjectile)this).Projectile).velocity.Y, ((Entity)((ModProjectile)this).Projectile).velocity.X, ((Entity)((ModProjectile)this).Projectile).velocity.Y, Projectile_Type, ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
				Projectile obj3 = Main.projectile[Projectile_Index2];
				obj3.damage = ((ModProjectile)this).Projectile.damage;
				obj3.ai[1] = ((ModProjectile)this).Projectile.ai[1] + 1f;
				NetMessage.SendData(27, -1, -1, (NetworkText)null, Projectile_Index2, 0f, 0f, 0f, 0, 0, 0);
			}
			return true;
		}
		return false;
	}

	public override void AI()
	{
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (player.GetThoriumPlayer().darkAura)
		{
			((ModProjectile)this).Projectile.frame = 1;
		}
		else
		{
			((ModProjectile)this).Projectile.frame = 0;
		}
		int dir = Utils.ToDirectionInt(((Entity)((ModProjectile)this).Projectile).velocity.X > 0f);
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.rotation += (float)dir * 0.25f;
		((ModProjectile)this).Projectile.spriteDirection = -dir;
		if (((ModProjectile)this).Projectile.ai[0] == 0f)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.alpha -= 50;
			if (((ModProjectile)this).Projectile.alpha <= 0)
			{
				((ModProjectile)this).Projectile.alpha = 0;
				((ModProjectile)this).Projectile.ai[0] = 1f;
				if (((ModProjectile)this).Projectile.ai[1] == 0f)
				{
					((ModProjectile)this).Projectile.ai[1] += 1f;
					Projectile projectile3 = ((ModProjectile)this).Projectile;
					((Entity)projectile3).position = ((Entity)projectile3).position + ((Entity)((ModProjectile)this).Projectile).velocity * 1f;
				}
				SpecialAI(player);
			}
			return;
		}
		int dustColor = ((!player.GetThoriumPlayer().darkAura) ? 93 : 52);
		if (((ModProjectile)this).Projectile.alpha < 170 && ((ModProjectile)this).Projectile.alpha + 5 >= 170)
		{
			for (int j = 0; j < 3; j++)
			{
				int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, dustColor, ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.025f, ((Entity)((ModProjectile)this).Projectile).velocity.Y * 0.025f, 200, default(Color), 1.25f);
				Main.dust[dust].noGravity = true;
			}
			int dust2 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, dustColor, 0f, 0f, 200, default(Color), 1f);
			Main.dust[dust2].noGravity = true;
		}
		Projectile projectile4 = ((ModProjectile)this).Projectile;
		projectile4.alpha += 8;
		if (((ModProjectile)this).Projectile.alpha >= 255)
		{
			((ModProjectile)this).Projectile.Kill();
		}
	}

	public Vector2 RotateAboutOrigin(Vector2 point, float rotation)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (rotation < 0f)
		{
			rotation += (float)Math.PI * 4f;
		}
		Vector2 u = point;
		if (u == Vector2.Zero)
		{
			return point;
		}
		float a = (float)Math.Atan2(u.Y, u.X);
		a += rotation;
		u = ((Vector2)(ref u)).Length() * new Vector2((float)Math.Cos(a), (float)Math.Sin(a));
		return u;
	}
}
