using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs;
using ThoriumRework.BossChanges;

namespace ThoriumRework.Projectiles;

public class BubbleBomb : ModProjectile
{
	public override string Texture => "ThoriumMod/Buffs/Bubbled_Texture";

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<ReworkTogglesConfig>().jelly;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 64;
		((Entity)((ModProjectile)this).Projectile).height = 64;
		((ModProjectile)this).Projectile.aiStyle = 0;
		((ModProjectile)this).Projectile.hostile = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.light = 0.25f;
		((ModProjectile)this).Projectile.timeLeft = 300;
	}

	public override void OnHitPlayer(Player target, HurtInfo info)
	{
		target.AddBuff(ModContent.BuffType<Bubbled>(), 30, true, false);
		((ModProjectile)this).Projectile.Kill();
	}

	public override void AI()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.localAI[0] == 0f)
		{
			((ModProjectile)this).Projectile.localAI[0] = 1f;
			SoundEngine.PlaySound(ref SoundID.Item17, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		}
		int dir = ((((Entity)((ModProjectile)this).Projectile).velocity.X > 0f) ? 1 : (-1));
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.rotation += (float)dir * 0.05f;
		((ModProjectile)this).Projectile.spriteDirection = dir;
		if (Utils.NextBool(Main.rand, 3))
		{
			int DustID = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 29, ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.2f, ((Entity)((ModProjectile)this).Projectile).velocity.Y * 0.2f, 100, default(Color), 0.75f);
			Main.dust[DustID].noGravity = true;
		}
		if (((ModProjectile)this).Projectile.ai[0] <= 0f)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			((Entity)projectile2).velocity = ((Entity)projectile2).velocity * 0.96f;
			if (Math.Abs(((Entity)((ModProjectile)this).Projectile).velocity.X) < 8f)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.X += Math.Sign(((Entity)((ModProjectile)this).Projectile).velocity.X);
			}
			((Entity)((ModProjectile)this).Projectile).velocity.Y += (float)Math.Sin((float)(((ModProjectile)this).Projectile.timeLeft / 30) * ((float)Math.PI / 2f)) * 0.5f;
		}
		else
		{
			NPC npc = Main.npc[(int)((ModProjectile)this).Projectile.ai[0] - 1];
			((Entity)((ModProjectile)this).Projectile).Center = QueenJellyfishRework.DrawTentacles(npc, null, ((Entity)npc).Center + Utils.RotatedBy(Vector2.UnitY, (double)npc.rotation, default(Vector2)) * npc.scale * 20f, Color.Transparent, null, 0f, (float)Math.Cos((0f - (npc.localAI[2] + npc.localAI[3])) / 3f), 0f) - ((Entity)((ModProjectile)this).Projectile).velocity;
			((Entity)((ModProjectile)this).Projectile).velocity = Utils.RotatedBy(Vector2.UnitY, (double)npc.rotation, default(Vector2)) * ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length();
			if (npc.ai[(int)((ModProjectile)this).Projectile.ai[1]] > ((ModProjectile)this).Projectile.ai[2])
			{
				((ModProjectile)this).Projectile.ai[0] = (((ModProjectile)this).Projectile.ai[1] = (((ModProjectile)this).Projectile.ai[2] = 0f));
			}
		}
	}

	public override bool CanHitPlayer(Player target)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.ai[0] == 0f)
		{
			if (((ModProjectile)this).CanHitPlayer(target))
			{
				return ((Entity)((ModProjectile)this).Projectile).Distance(target.MountedCenter) <= (float)((((Entity)((ModProjectile)this).Projectile).width + ((Entity)((ModProjectile)this).Projectile).height) / 4);
			}
			return false;
		}
		NPC npc = Main.npc[(int)((ModProjectile)this).Projectile.ai[0] - 1];
		return ((Entity)((ModProjectile)this).Projectile).Distance(target.MountedCenter) <= (float)((((Entity)((ModProjectile)this).Projectile).width + ((Entity)((ModProjectile)this).Projectile).height) / 4) * (npc.ai[(int)((ModProjectile)this).Projectile.ai[1]] % 120f / (20f + (((ModProjectile)this).Projectile.ai[2] - 20f) % 120f));
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2).Value;
		float scale = ((ModProjectile)this).Projectile.scale * 1.25f;
		if (((ModProjectile)this).Projectile.ai[0] > 0f)
		{
			scale *= Main.npc[(int)((ModProjectile)this).Projectile.ai[0] - 1].ai[(int)((ModProjectile)this).Projectile.ai[1]] % 120f / (20f + (((ModProjectile)this).Projectile.ai[2] - 20f) % 120f);
		}
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor * ((ModProjectile)this).Projectile.Opacity, ((ModProjectile)this).Projectile.rotation, Utils.Size(texture) * 0.5f, scale, (SpriteEffects)0, 0f);
		return false;
	}
}
