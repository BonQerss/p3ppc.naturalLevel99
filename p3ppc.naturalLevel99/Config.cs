using System.ComponentModel;
using p3ppc.naturalLevel99.Template.Configuration;

namespace p3ppc.naturalLevel99.Configuration;

public sealed class Config : Configurable<Config>
{
    [DisplayName("Debug Logging")]
    [Description("Logs extra details to the Reloaded console.")]
    [DefaultValue(false)]
    public bool DebugEnabled { get; set; } = false;
}

public sealed class ConfiguratorMixin : ConfiguratorMixinBase
{
}
