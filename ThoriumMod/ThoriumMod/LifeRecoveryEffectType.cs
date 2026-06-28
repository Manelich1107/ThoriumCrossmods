namespace ThoriumMod;

/// <summary>
/// Enum representing "buff-like" life recovery effects that have a customizable duration. This is NOT for "infinite" duration!
/// <para>Applied through <seealso cref="M:ThoriumMod.ThoriumPlayer.SetLifeRecoveryEffect(ThoriumMod.LifeRecoveryEffectType,System.Int16,System.Boolean)" /></para>
/// <para>Each type has a defined amount in <seealso cref="M:ThoriumMod.LifeRecoveryEffectTypeHelper.UpdateSingleEffect(ThoriumMod.ThoriumPlayer,ThoriumMod.LifeRecoveryEffectType,Terraria.Ref{System.Int16},System.Int32@)" /></para>
/// <para>The same type can be used by many sources so they do not stack between eachother (Generic or Petal for example)</para>
/// </summary>
public enum LifeRecoveryEffectType : byte
{
	None,
	AuraStaff,
	AloeLeaf,
	Generic,
	MedicalBag,
	EqualizerBase,
	Equalizer,
	Petal,
	CellReconstructor
}
