#if NET48
// Polyfill: records e init-only setters en net48 no tienen este tipo en el BCL.
namespace System.Runtime.CompilerServices
{
    internal static class IsExternalInit { }
}
#endif
