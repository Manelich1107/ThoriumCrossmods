using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod;

namespace SOTSBardHealer;

public class HealProjPatch : GlobalProjectile
{
	public override bool AppliesToEntity(Projectile projectile, bool lateInstatiation)
	{
		ModProjectile modProjectile = projectile.ModProjectile;
		if (((modProjectile != null) ? ((ModType)modProjectile).Mod.Name : null) == "SOTS")
		{
			ModProjectile modProjectile2 = projectile.ModProjectile;
			return ((modProjectile2 != null) ? ((ModType)modProjectile2).Name : null) == "HealProj";
		}
		return false;
	}

	public override bool PreAI(Projectile projectile)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		if (projectile.ai[1] == 10f)
		{
			Player player = Main.player[projectile.owner];
			if (projectile.timeLeft < 720)
			{
				projectile.localAI[0] += 1f;
				Dust obj = Dust.NewDustDirect(((Entity)projectile).Center - new Vector2(5f), 0, 0, 140, 0f, 0f, 0, default(Color), 1f);
				obj.noGravity = true;
				obj.velocity *= 0.05f;
				obj.color = new Color(100, 120, 110, 0);
				obj.scale = obj.scale * 0.5f + 0.6f;
				obj.alpha = 100;
				Vector2 toPlayer = ((Entity)player).Center - ((Entity)projectile).Center;
				float bonusSpeed = 1f + projectile.localAI[0] / 360f;
				projectile.extraUpdates = 2;
				float finalSpeed = 5.5f * bonusSpeed;
				((Entity)projectile).velocity = finalSpeed * Utils.SafeNormalize(toPlayer, Vector2.Zero);
				if (((Vector2)(ref toPlayer)).Length() >= 20f || projectile.ai[0] <= 0f)
				{
					return false;
				}
				player.GetModPlayer<ThoriumPlayer>().HealInspiration((int)projectile.ai[0], false);
				projectile.Kill();
			}
			return false;
		}
		return true;
	}
}
