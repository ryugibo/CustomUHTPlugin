// Copyright ryugibo. All Rights Reserved.

using UnrealBuildTool;

public class CustomUHTPlugin : ModuleRules
{
    public CustomUHTPlugin(ReadOnlyTargetRules Target) : base(Target)
    {
        PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;

        PrivateDependencyModuleNames.AddRange(
            [
                "Core",
                "CoreUObject"
            ]);
    }
}
