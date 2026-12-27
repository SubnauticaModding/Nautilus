using System;

namespace Nautilus.Utility.ThunderkitUtilities;

[Obsolete("ThunderkitUtilities will be removed in a future Nautilus update", true)]
internal enum GeneralSetMode
{
    SingleObject,
    AllChildObjects,
    AllChildObjectsIncludeInactive,
}

[Obsolete("ThunderkitUtilities will be removed in a future Nautilus update", true)]
internal enum MaterialSetMode
{
    SingleObject,
    AllChildObjects,
    AllChildObjectsIncludeInactive,
    AllChildGraphics
}
