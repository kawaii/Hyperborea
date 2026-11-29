using FFXIVClientStructs.FFXIV.Common.Math;
using System;
using System.Collections.Generic;
using System.Text;
using Vector3 = FFXIVClientStructs.FFXIV.Common.Math.Vector3;

namespace Hyperborea.Data;

[StructLayout(LayoutKind.Explicit, Size = 0x40)]
public unsafe struct ZoneClientPingPacket
{
    [FieldOffset(0x00)] public uint Opcode;
    [FieldOffset(0x08)] public ulong TotalSize;
    [FieldOffset(0x20)] public uint LocalTimeMs;
    [FieldOffset(0x24)] public uint LatencyMs;
    [FieldOffset(0x28)] public uint Unknown;
    [FieldOffset(0x2C)] public Vector3 Position;
    [FieldOffset(0x38)] public float Rotation;
}
