using Redemption.Globals.Players;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Empowerments;

namespace RedemptionBardHealer;

public class ThordemptionPlayer : ModPlayer
{
	public override void PostUpdateEquips()
	{
		if (((ModPlayer)this).Player.GetModPlayer<ThoriumPlayer>().GetEmpTimer<Damage>().timer > 0)
		{
			int level = ((ModPlayer)this).Player.GetModPlayer<ThoriumPlayer>().GetEmpTimer<Damage>().level;
			for (int i = 0; i < 15; i++)
			{
				((ModPlayer)this).Player.GetModPlayer<BuffPlayer>().ElementalDamage[i] += (float)level * 0.05f;
			}
		}
		if (((ModPlayer)this).Player.GetModPlayer<ThoriumPlayer>().GetEmpTimer<DamageReduction>().timer > 0)
		{
			int level2 = ((ModPlayer)this).Player.GetModPlayer<ThoriumPlayer>().GetEmpTimer<DamageReduction>().level;
			for (int j = 0; j < 15; j++)
			{
				((ModPlayer)this).Player.GetModPlayer<BuffPlayer>().ElementalResistance[j] += (float)level2 * 0.04f;
			}
		}
		bool anyEnergy = (float)((ModPlayer)this).Player.GetModPlayer<EnergyPlayer>().energyMax > 0f;
		if (((ModPlayer)this).Player.GetModPlayer<ThoriumPlayer>().GetEmpTimer<ResourceMaximum>().timer > 0)
		{
			int level3 = ((ModPlayer)this).Player.GetModPlayer<ThoriumPlayer>().GetEmpTimer<ResourceMaximum>().level;
			if (anyEnergy)
			{
				EnergyPlayer modPlayer = ((ModPlayer)this).Player.GetModPlayer<EnergyPlayer>();
				modPlayer.energyMax += (int)((float)level3 * 0.05f * (float)((ModPlayer)this).Player.GetModPlayer<EnergyPlayer>().energyMax);
			}
			RitualistPlayer modPlayer2 = ((ModPlayer)this).Player.GetModPlayer<RitualistPlayer>();
			modPlayer2.SpiritGaugeMax += (float)level3 * 0.05f * ((ModPlayer)this).Player.GetModPlayer<RitualistPlayer>().SpiritGaugeMax;
		}
		if (((ModPlayer)this).Player.GetModPlayer<ThoriumPlayer>().GetEmpTimer<ResourceRegen>().timer > 0)
		{
			int level4 = ((ModPlayer)this).Player.GetModPlayer<ThoriumPlayer>().GetEmpTimer<ResourceRegen>().level;
			if (anyEnergy)
			{
				EnergyPlayer modPlayer3 = ((ModPlayer)this).Player.GetModPlayer<EnergyPlayer>();
				modPlayer3.energyRegen += level4 * 5;
			}
			RitualistPlayer modPlayer4 = ((ModPlayer)this).Player.GetModPlayer<RitualistPlayer>();
			modPlayer4.SpiritGaugeCDMax -= (float)level4 * 0.05f * ((ModPlayer)this).Player.GetModPlayer<RitualistPlayer>().SpiritGaugeCDMax;
		}
	}
}
