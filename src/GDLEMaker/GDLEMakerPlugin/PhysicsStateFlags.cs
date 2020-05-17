using System;

namespace GDLEMakerPlugin
{
    /// <summary>
    /// From C:\projects\gdlenhanced\Source\WeenieFactory.cpp
    /// </summary>
    [Flags]
    public enum PhysicsStateFlags
    {
        STATIC = (1 << 0), // 0x1
        UNUSED1 = (1 << 1), // 0x2
        ETHEREAL = (1 << 2), // 0x4
        REPORT_COLLISIONS = (1 << 3), // 0x8
        IGNORE_COLLISIONS = (1 << 4), // 0x10
        NODRAW = (1 << 5), // 0x20
        MISSILE = (1 << 6), // 0x40
        PUSHABLE = (1 << 7), // 0x80
        ALIGNPATH = (1 << 8), // 0x100
        PATHCLIPPED = (1 << 9), // 0x200
        GRAVITY = (1 << 10), // 0x400
        LIGHTING_ON = (1 << 11), // 0x800
        PARTICLE_EMITTER = (1 << 12), // 0x1000
        UNNUSED2 = (1 << 13), // 0x2000
        HIDDEN = (1 << 14), // 0x4000
        SCRIPTED_COLLISION = (1 << 15), // 0x8000
        HAS_PHYSICS_BSP = (1 << 16), // 0x10000
        INELASTIC = (1 << 17), // 0x20000 
        HAS_DEFAULT_ANIM = (1 << 18), // 0x40000
        HAS_DEFAULT_SCRIPT = (1 << 19), // 0x80000
        CLOAKED = (1 << 20), // 0x100000
        REPORT_COLLISIONS_AS_ENVIRONMENT = (1 << 21), // 0x200000
        EDGE_SLIDE = (1 << 22), // 0x400000
        SLEDDING = (1 << 23), // 0x800000
        FROZEN = (1 << 24) // 0x1000000
    };
}
