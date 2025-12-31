using UnrealBuildTool;

public class DemoOfMrBladderServerTarget : TargetRules
{
	public DemoOfMrBladderServerTarget(TargetInfo Target) : base(Target)
	{
		DefaultBuildSettings = BuildSettingsVersion.Latest;
		IncludeOrderVersion = EngineIncludeOrderVersion.Latest;
		Type = TargetType.Server;
		ExtraModuleNames.Add("DemoOfMrBladder");
	}
}
