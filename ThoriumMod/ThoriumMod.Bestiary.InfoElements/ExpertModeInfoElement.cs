namespace ThoriumMod.Bestiary.InfoElements;

public class ExpertModeInfoElement : InfoElementBase<ExpertModeInfoElement>
{
	public ExpertModeInfoElement()
	{
		base.ImagePath = "ThoriumMod/Bestiary/InfoElements/ExpertModeInfoElementIcon";
		base.NameText = InfoElementBase<ExpertModeInfoElement>.GetLocalization("ExpertModeInfoElement");
	}
}
