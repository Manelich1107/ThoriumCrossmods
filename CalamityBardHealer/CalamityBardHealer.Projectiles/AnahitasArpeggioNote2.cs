using System;
using System.Collections.Generic;
using CalamityMod;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace CalamityBardHealer.Projectiles;

public class AnahitasArpeggioNote2 : AnahitasArpeggioNote
{
	public override string Texture => "CalamityMod/Projectiles/Magic/AnahitasArpeggioNote";

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<BalanceConfig>().convertItems;
	}

	public override void AI()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		List<int> similar = new List<int>();
		Enumerator<Projectile> enumerator = Main.ActiveProjectiles.GetEnumerator();
		while (enumerator.MoveNext())
		{
			Projectile projectile = enumerator.Current;
			if (projectile.type == ((ModProjectile)this).Type && projectile.owner == ((Entity)player).whoAmI)
			{
				similar.Add(((Entity)projectile).whoAmI);
			}
		}
		int count = player.ownedProjectileCounts[((ModProjectile)this).Type];
		if (((ModProjectile)this).Projectile.ai[0] != (float)count)
		{
			((ModProjectile)this).Projectile.ai[1] = 60f;
		}
		((ModProjectile)this).Projectile.ai[0] = count;
		Vector2 hoverPos = CalamityUtils.Calamity(player).mouseWorld + Utils.ToRotationVector2((float)player.miscCounter / 300f * ((float)Math.PI * 2f) + ((((ModProjectile)this).Projectile.ai[0] < 2f) ? 1f : ((float)similar.IndexOf(((Entity)((ModProjectile)this).Projectile).whoAmI) / ((ModProjectile)this).Projectile.ai[0])) * ((float)Math.PI * 2f)) * 64f;
		((Entity)((ModProjectile)this).Projectile).Center = Vector2.Lerp(hoverPos, ((Entity)((ModProjectile)this).Projectile).Center, ((ModProjectile)this).Projectile.ai[1] / 60f);
		if (((ModProjectile)this).Projectile.ai[1] > 0f)
		{
			((ModProjectile)this).Projectile.ai[1] -= 1f;
		}
		Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, 0f, 0f, 1.2f);
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		return false;
	}
}
