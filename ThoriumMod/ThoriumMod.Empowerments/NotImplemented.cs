namespace ThoriumMod.Empowerments;

public sealed class NotImplemented : Empowerment
{
	protected override void Register()
	{
		base.Register();
		EmpowermentLoader.NotImplementedType = base.EmpowermentType;
	}
}
