using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace MiniEngine.Core;

// Looks like pointless boilerplate, but moving 'throw' out of hot-path getters lets the JIT
// inline them and keeps error-handling code out of the CPU's L1 instruction cache (~2-10ns saved per call).
// Rule of thumb: Use this in Update/Render loops; use regular 'throw new' everywhere else.
// However, this is just pointless but technically could save some performance in hot-path code.

// Not yet been used
// You can also create exceptions for yourself with the completely same pattern as is the first one

public static class Throw
{
    [DoesNotReturn]
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static void KeyNotFound(string message)
        => throw new KeyNotFoundException(message);
}