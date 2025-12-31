using UnrealBuildTool;

public class DemoOfMrBladderClientTarget : TargetRules
{
	public DemoOfMrBladderClientTarget(TargetInfo Target) : base(Target)
	{
		DefaultBuildSettings = BuildSettingsVersion.Latest;
		IncludeOrderVersion = EngineIncludeOrderVersion.Latest;
		Type = TargetType.Client;
		ExtraModuleNames.Add("DemoOfMrBladder");
	}
}
