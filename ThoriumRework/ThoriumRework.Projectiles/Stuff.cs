using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumRework.Projectiles;

public class Stuff : ModProjectile
{
	public override string Texture => "ThoriumMod/Empty";

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<ReworkTogglesConfig>().scout;
	}

	public override void SetDefaults()
	{
		Mod calamity = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity) && ModContent.GetInstance<CompatConfig>().defenseDamage)
		{
			calamity.Call(new object[3]
			{
				"SetDefenseDamageProjectile",
				((ModProjectile)this).Projectile,
				true
			});
		}
		((Entity)((ModProjectile)this).Projectile).width = 15;
		((Entity)((ModProjectile)this).Projectile).height = 15;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = true;
		((ModProjectile)this).Projectile.friendly = false;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.timeLeft = 180;
		((ModProjectile)this).Projectile.alpha = 255;
	}

	public override void AI()
	{
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.frame = (int)((ModProjectile)this).Projectile.ai[1];
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.rotation += ((Entity)((ModProjectile)this).Projectile).velocity.X / 15f;
		if (((ModProjectile)this).Projectile.timeLeft < 5)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.alpha += 51;
		}
		else if (((ModProjectile)this).Projectile.alpha > 0)
		{
			Projectile projectile3 = ((ModProjectile)this).Projectile;
			projectile3.alpha -= 51;
		}
		if (((ModProjectile)this).Projectile.ai[0] != 0f)
		{
			NPC npc = Main.npc[(int)((ModProjectile)this).Projectile.ai[0] - 1];
			Projectile projectile4 = ((ModProjectile)this).Projectile;
			((Entity)projectile4).position = ((Entity)projectile4).position + ((Entity)npc).velocity * ModContent.GetInstance<CompatConfig>().speedScale;
			Vector2 bottom = ((Entity)npc).Center;
			bottom.Y += ((ModProjectile)this).Projectile.ai[2];
			if (((Entity)((ModProjectile)this).Projectile).Distance(bottom) < 32f || !((Entity)npc).active)
			{
				((ModProjectile)this).Projectile.Kill();
			}
			else
			{
				((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Normalize(bottom - ((Entity)((ModProjectile)this).Projectile).Center) * (10f + (float)(int)(((Entity)npc).Distance(((Entity)((ModProjectile)this).Projectile).Center) / 480f) * 4f);
			}
			Projectile projectile5 = ((ModProjectile)this).Projectile;
			((Entity)projectile5).velocity = ((Entity)projectile5).velocity * 0.95f;
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		Projectile p = new Projectile();
		p.SetDefaults(968);
		p.ai = ((ModProjectile)this).Projectile.ai;
		p.alpha = ((ModProjectile)this).Projectile.alpha;
		p.frame = ((ModProjectile)this).Projectile.frame;
		p.oldPos = ((ModProjectile)this).Projectile.oldPos;
		p.localAI = ((ModProjectile)this).Projectile.localAI;
		p.timeLeft = ((ModProjectile)this).Projectile.timeLeft;
		p.rotation = ((ModProjectile)this).Projectile.rotation;
		((Entity)p).position = ((Entity)((ModProjectile)this).Projectile).position;
		((Entity)p).velocity = ((Entity)((ModProjectile)this).Projectile).velocity;
		((Entity)p).oldPosition = ((Entity)((ModProjectile)this).Projectile).oldPosition;
		((Entity)p).oldVelocity = ((Entity)((ModProjectile)this).Projectile).oldVelocity;
		Main.instance.DrawProjDirect(p);
		return false;
	}
}
