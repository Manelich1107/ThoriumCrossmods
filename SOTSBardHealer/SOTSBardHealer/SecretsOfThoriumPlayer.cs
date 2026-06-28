using Microsoft.Xna.Framework;
using SOTS;
using SOTS.Projectiles.Base;
using SOTS.Void;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Empowerments;
using ThoriumMod.Items.HealerItems;
using ThoriumMod.Utilities;

namespace SOTSBardHealer;

public class SecretsOfThoriumPlayer : ModPlayer
{
	public bool HypersonicTuner;

	public bool SubsonicTuner;

	public int SubspaceBoostersMode = -1;

	public float CritInspirationsteal;

	public float maxCritInspirationstealPerSecond;

	public float maxCritInspirationstealPerSecondTimer;

	public override void ResetEffects()
	{
		HypersonicTuner = false;
		SubsonicTuner = false;
		SubspaceBoostersMode = -1;
		CritInspirationsteal = 0f;
	}

	public override void ModifyShootStats(Item item, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
	{
		if (HypersonicTuner && PlayerHelper.GetThoriumPlayer(((ModPlayer)this).Player).bardResource < PlayerHelper.GetThoriumPlayer(((ModPlayer)this).Player).bardResourceMax2)
		{
			VoidPlayer modPlayer = ((ModPlayer)this).Player.GetModPlayer<VoidPlayer>();
			modPlayer.voidMeter -= (float)(PlayerHelper.GetThoriumPlayer(((ModPlayer)this).Player).bardResourceMax2 - PlayerHelper.GetThoriumPlayer(((ModPlayer)this).Player).bardResource);
			PlayerHelper.GetThoriumPlayer(((ModPlayer)this).Player).bardResource = PlayerHelper.GetThoriumPlayer(((ModPlayer)this).Player).bardResourceMax2;
		}
	}

	public override void UpdateEquips()
	{
		int voidGainFromSoulEssence = 0;
		if (((ModPlayer)this).Player.GetModPlayer<SOTSPlayer>().HarvestersScythe)
		{
			voidGainFromSoulEssence++;
		}
		if (((ModPlayer)this).Player.HeldItem.ModItem is VoidHybrid && ((ModPlayer)this).Player.HeldItem.ModItem is ScytheItem)
		{
			voidGainFromSoulEssence++;
		}
		if (voidGainFromSoulEssence != 0 && PlayerHelper.GetThoriumPlayer(((ModPlayer)this).Player).soulEssence >= 5)
		{
			int voidHeal = (1 + PlayerHelper.GetThoriumPlayer(((ModPlayer)this).Player).healBonus) * (voidGainFromSoulEssence + 1);
			VoidPlayer modPlayer = ((ModPlayer)this).Player.GetModPlayer<VoidPlayer>();
			modPlayer.voidMeter += (float)voidHeal;
			VoidPlayer.VoidEffect(((ModPlayer)this).Player, voidHeal, false, true);
		}
	}

	public override void PostUpdate()
	{
		maxCritInspirationstealPerSecond = 2f + (float)PlayerHelper.GetThoriumPlayer(((ModPlayer)this).Player).bardResourceMax2 * 0.2f;
		maxCritInspirationstealPerSecondTimer += (2f + CritInspirationsteal / 3f) / 60f;
		if (maxCritInspirationstealPerSecondTimer > maxCritInspirationstealPerSecond)
		{
			maxCritInspirationstealPerSecondTimer = maxCritInspirationstealPerSecond;
		}
	}

	public override void PostUpdateEquips()
	{
		if (PlayerHelper.GetThoriumPlayer(((ModPlayer)this).Player).GetEmpTimer<ResourceMaximum>().timer > 0)
		{
			VoidPlayer modPlayer = ((ModPlayer)this).Player.GetModPlayer<VoidPlayer>();
			modPlayer.voidMeterMax2 += PlayerHelper.GetThoriumPlayer(((ModPlayer)this).Player).GetEmpTimer<ResourceMaximum>().level * 20;
		}
		if (PlayerHelper.GetThoriumPlayer(((ModPlayer)this).Player).GetEmpTimer<ResourceRegen>().timer > 0)
		{
			VoidPlayer modPlayer2 = ((ModPlayer)this).Player.GetModPlayer<VoidPlayer>();
			modPlayer2.flatVoidRegen += (float)(int)PlayerHelper.GetThoriumPlayer(((ModPlayer)this).Player).GetEmpTimer<ResourceRegen>().level;
		}
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		if (!(CritInspirationsteal <= 0f) && !(maxCritInspirationstealPerSecondTimer <= 0f))
		{
			maxCritInspirationstealPerSecondTimer -= CritInspirationsteal;
			if (Main.myPlayer == ((Entity)((ModPlayer)this).Player).whoAmI)
			{
				Projectile.NewProjectile(((Entity)((ModPlayer)this).Player).GetSource_OnHit((Entity)(object)target, (string)null), ((Entity)target).Center, Vector2.Zero, ModContent.ProjectileType<HealProj>(), 3, 0f, ((Entity)((ModPlayer)this).Player).whoAmI, CritInspirationsteal, 10f, 0f);
			}
		}
	}
}
