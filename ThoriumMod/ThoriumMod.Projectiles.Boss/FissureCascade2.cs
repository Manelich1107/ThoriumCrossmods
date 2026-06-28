using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.NPCs.BossMini;

namespace ThoriumMod.Projectiles.Boss;

public class FissureCascade2 : ModProjectile
{
	public override string Texture => "ThoriumMod/Empty";

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 30;
		((Entity)((ModProjectile)this).Projectile).height = 30;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.timeLeft = 20;
	}

	public override void AI()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		for (int k = 0; k < 15; k++)
		{
			int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).Center, 8, 8, 173, Utils.NextFloat(Main.rand, -2f, 2f), Utils.NextFloat(Main.rand, 1f, 3f), 0, default(Color), 1.25f);
			Main.dust[dust].noGravity = true;
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref SoundID.Item48, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			NPC.NewNPC(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), (int)((Entity)((ModProjectile)this).Projectile).Center.X, (int)((Entity)((ModProjectile)this).Projectile).Center.Y - 6, ModContent.NPCType<BurstingMaggot>(), 0, 0f, 0f, 0f, 0f, 255);
		}
	}
}
