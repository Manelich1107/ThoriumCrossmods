using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class TheJuggernautPro : FlailProBase
{
	private bool exploded;

	public override void SafeSetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 2;
		SetFlailStats(new FlailStats(13, 23f, 23f, 27f));
	}

	public override void SafeSetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 46;
		((Entity)((ModProjectile)this).Projectile).height = 46;
	}

	public override void SendExtraAI(BinaryWriter writer)
	{
		writer.Write(exploded);
	}

	public override void ReceiveExtraAI(BinaryReader reader)
	{
		exploded = reader.ReadBoolean();
	}

	public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
	{
		width = ((Entity)((ModProjectile)this).Projectile).width / 2;
		height = ((Entity)((ModProjectile)this).Projectile).height / 2;
		return true;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		if (hit.Crit && base.State == AIState.LaunchingForward && !exploded)
		{
			Player player = Main.player[((ModProjectile)this).Projectile.owner];
			SoundEngine.PlaySound(ref SoundID.Item14, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
			IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_OnHit((Entity)(object)target, (string)null);
			int goreType = ((ModType)this).Mod.Find<ModGore>("TheJuggernautPro_Chain").Type;
			for (int k = 0; k < 2; k++)
			{
				Gore.NewGore(source, ((Entity)((ModProjectile)this).Projectile).position, -((Entity)((ModProjectile)this).Projectile).velocity * 0.25f, goreType, 0.8f);
			}
			for (int l = 0; l < 2; l++)
			{
				Gore.NewGore(source, ((Entity)player).position, ((Entity)((ModProjectile)this).Projectile).velocity * 0.25f, goreType, 0.8f);
			}
			int projDamage = (int)((float)((ModProjectile)this).Projectile.damage * 1f * 2f);
			Projectile.NewProjectile(source, ((Entity)((ModProjectile)this).Projectile).Center, ((Entity)((ModProjectile)this).Projectile).velocity * 0.5f, ModContent.ProjectileType<TheJuggernautPro2>(), projDamage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
			exploded = true;
			((ModProjectile)this).Projectile.netUpdate = true;
		}
	}

	public override void SafeAI(Player player, bool doFastThrowDust)
	{
		((ModProjectile)this).Projectile.frame = (exploded ? 1 : 0);
	}
}
