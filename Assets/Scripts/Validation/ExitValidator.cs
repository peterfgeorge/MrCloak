using System.Linq;
using MrCloak.Elements;
using MrCloak.Overworld;
using MrCloak.Validation;
using Sirenix.OdinInspector.Editor.Validation;
using SceneExtensions = MrCloak.Utilities.Extensions.SceneExtensions;

[assembly: RegisterValidator(typeof(ExitValidator))]
namespace MrCloak.Validation
{

    public class ExitValidator : SceneValidator
    {
        protected override void Validate(ValidationResult result)
        {
            var exits = FindAllComponentsInSceneOfType<Exit>(includeInactive: true);
            var node = OverworldNode.GetNodeFor(SceneExtensions.FilteredPath(ValidatedScene.Path));
            if (node != null)
            {
                var exitData = exits.Select(exit => new ExitData(){targetScene = exit.node.scene, exitId = exit.id}).ToList();
                if(!node.leadsTo.SequenceEqual(exitData))
                    result.AddError("Exit data is not up to date").WithFix("Update exits", () => node.leadsTo = exitData);
            }
        }
    }
}