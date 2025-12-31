using UnrealBuildTool;

public class DemoOfMrBladderTarget : TargetRules
{
	public DemoOfMrBladderTarget(TargetInfo Target) : base(Target)
	{
		DefaultBuildSettings = BuildSettingsVersion.Latest;
		IncludeOrderVersion = EngineIncludeOrderVersion.Latest;
		Type = TargetType.Game;
		ExtraModuleNames.Add("DemoOfMrBladder");
	}
}
