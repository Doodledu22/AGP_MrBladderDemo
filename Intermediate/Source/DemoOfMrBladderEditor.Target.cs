using UnrealBuildTool;

public class DemoOfMrBladderEditorTarget : TargetRules
{
	public DemoOfMrBladderEditorTarget(TargetInfo Target) : base(Target)
	{
		DefaultBuildSettings = BuildSettingsVersion.Latest;
		IncludeOrderVersion = EngineIncludeOrderVersion.Latest;
		Type = TargetType.Editor;
		ExtraModuleNames.Add("DemoOfMrBladder");
	}
}
