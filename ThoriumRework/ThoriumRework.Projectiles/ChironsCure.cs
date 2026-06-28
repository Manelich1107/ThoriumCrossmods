using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Drawing;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Buffs.Healer;
using ThoriumMod.Projectiles.Healer;
using ThoriumMod.Utilities;

namespace ThoriumRework.Projectiles;

public class ChironsCure : ModProjectile
{
	public override string Texture => "ThoriumMod/Empty";

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<CompatConfig>().extraItems;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 18;
		((Entity)((ModProjectile)this).Projectile).height = 18;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.friendly = true;
	}

	public override void AI()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0304: Unknown result type (might be due to invalid IL or missing references)
		//IL_031a: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.owner == Main.myPlayer)
		{
			Enumerator<Player> enumerator = Main.ActivePlayers.GetEnumerator();
			while (enumerator.MoveNext())
			{
				Player player = enumerator.Current;
				if (((Entity)player).whoAmI != ((ModProjectile)this).Projectile.owner)
				{
					Rectangle hitbox = ((Entity)((ModProjectile)this).Projectile).Hitbox;
					if (((Rectangle)(ref hitbox)).Intersects(((Entity)player).Hitbox) && Main.player[((ModProjectile)this).Projectile.owner].team == player.team)
					{
						((ModProjectile)this).Projectile.ai[0] = ((Entity)player).whoAmI + 1;
						NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
						break;
					}
				}
			}
		}
		if (((ModProjectile)this).Projectile.ai[0] > 0f)
		{
			Player player2 = Main.player[(int)((ModProjectile)this).Projectile.ai[0] - 1];
			if (((ModProjectile)this).Projectile.owner == Main.myPlayer)
			{
				NetMessage.SendData(27, -1, -1, (NetworkText)null, Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_OnHit((Entity)(object)player2, (string)null), ((Entity)player2).Center, Vector2.Zero, ModContent.ProjectileType<Heal>(), 0, 0f, ((ModProjectile)this).Projectile.owner, 7f, (float)((Entity)player2).whoAmI, 0f), 0f, 0f, 0f, 0, 0, 0);
			}
			PlayerHelper.GetThoriumPlayer(player2).SetLifeRecoveryEffect((LifeRecoveryEffectType)3, (short)180, true);
			player2.AddBuff(ModContent.BuffType<QuickRecovery>(), 180, true, false);
			player2.ClearBuff(20);
			player2.ClearBuff(22);
			player2.ClearBuff(23);
			player2.ClearBuff(30);
			player2.ClearBuff(31);
			player2.ClearBuff(32);
			player2.ClearBuff(33);
			player2.ClearBuff(35);
			((ModProjectile)this).Projectile.Kill();
		}
		else
		{
			if (((ModProjectile)this).Projectile.timeLeft <= 0)
			{
				return;
			}
			for (int i = -1; i < 1; i++)
			{
				ParticleOrchestraSettings val = new ParticleOrchestraSettings
				{
					PositionInWorld = ((Entity)((ModProjectile)this).Projectile).Center + Utils.RotatedBy(Vector2.UnitY, (double)Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity), default(Vector2)) * (float)i * (float)Math.Sin((float)Math.PI * (float)((ModProjectile)this).Projectile.timeLeft / 6f) * 6f,
					MovementVector = Utils.RotatedBy(((Entity)((ModProjectile)this).Projectile).velocity, (double)((float)i * (float)Math.Cos((float)Math.PI * (float)((ModProjectile)this).Projectile.timeLeft / 6f) * ((float)Math.PI / 4f) * -0.2f), default(Vector2)) * 0.01f
				};
				Color val2;
				if (((ModProjectile)this).Projectile.ai[2] != 0f)
				{
					Color gold = Color.Gold;
					((Color)(ref gold)).A = 0;
					val2 = gold;
				}
				else
				{
					val2 = NPC.AI_121_QueenSlime_GetDustColor();
				}
				val.UniqueInfoPiece = (byte)(Main.rgbToHsl(val2).X * 255f);
				ParticleOrchestrator.RequestParticleSpawn(true, (ParticleOrchestraType)17, val, (int?)null);
			}
		}
	}
}
