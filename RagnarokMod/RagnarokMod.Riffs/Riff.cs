using CalamityMod;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Empowerments;

namespace RagnarokMod.Riffs;

public abstract class Riff : ModType
{
	public byte RiffType { get; internal set; }

	public virtual float Range => 1000f;

	public virtual int CooldownTicks => 300;

	public EmpowermentPool Empowerments { get; } = new EmpowermentPool();

	public EmpowermentList TooltipList { get; private set; }

	protected override void Register()
	{
		RiffLoader.AddRiff(this);
	}

	public override void SetupContent()
	{
		TooltipList = EmpowermentList.CreateList(0);
		((ModType)this).SetStaticDefaults();
	}

	public void OnStart(Player bardPlayer, Player target)
	{
		CalamityUtils.AddCooldown(bardPlayer, RiffLoader.RiffCooldown.ID, CooldownTicks, true);
		SafeOnStart(bardPlayer, target);
	}

	public void OnEnd(Player bardPlayer, Player target)
	{
		SafeOnEnd(bardPlayer, target);
	}

	public void Update(Player bardPlayer, Player target)
	{
		SafeUpdate(bardPlayer, target);
	}

	public virtual void SafeOnStart(Player bardPlayer, Player target)
	{
	}

	public virtual void SafeOnEnd(Player bardPlayer, Player target)
	{
	}

	public virtual void SafeUpdate(Player bardPlayer, Player target)
	{
	}
}
