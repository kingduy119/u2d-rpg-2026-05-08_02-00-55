


using VContainer;
using VContainer.Unity;

public class AutheSceneLS : LifetimeScope
{
    protected override void Configure(IContainerBuilder builder)
    {
        builder.RegisterComponentInHierarchy<FormCreateNameView>();
    }
}