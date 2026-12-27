using p3ppc.naturalLevel99.Configuration;
using p3ppc.naturalLevel99.Template;
using System.Runtime.InteropServices;

namespace p3ppc.naturalLevel99;

public sealed unsafe class Mod : ModBase
{
    // The base HP/SP table has a row per level with an (HP, SP) pair for each of the 11 unit slots
    private const int Members = 11;
    private const int RowSize = Members * 4;

    public Mod(ModContext context)
    {
        if (!Utils.Initialise(context.Logger, context.Configuration, context.ModLoader))
        {
            return;
        }

        // Level 99's row, where the game jumps every party member straight to 999 HP and SP
        Utils.SigScan("6E 00 64 00 E7 03 E7 03 E7 03 E7 03 E7 03 E7 03 E7 03 E7 03 E7 03 E7 03 86 00 A3 00 E7 03 E7 03", "Level 99 HP/SP", address =>
        {
            ushort* level99 = (ushort*)address;
            ushort* level98 = (ushort*)(address - RowSize);
            ushort* level97 = (ushort*)(address - RowSize * 2);

            VirtualProtect(address, RowSize, 0x04, out uint old);
            for (int stat = 0; stat < Members * 2; stat++)
            {
                if (level99[stat] != 999)
                {
                    continue;
                }
                // Level 99 gives the same gain as the level before it did
                int gain = Math.Max(0, level98[stat] - level97[stat]);
                level99[stat] = (ushort)Math.Min(999, level98[stat] + gain);
            }
            VirtualProtect(address, RowSize, old, out _);
            Utils.Log("Level 99 now gives a normal HP and SP increase instead of 999.");
        });
    }

    public override void ConfigurationUpdated(Config configuration)
    {
        Utils.UpdateConfiguration(configuration);
    }

    [DllImport("kernel32.dll")]
    private static extern bool VirtualProtect(nint address, nuint size, uint protection, out uint oldProtection);

#pragma warning disable CS8618
    public Mod() { }
#pragma warning restore CS8618
}
