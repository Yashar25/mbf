using System.Reflection;

namespace Scratch_Catch.Infrastructure {
    public static class AssemblyReference {
        public static readonly Assembly Assembly = typeof(AssemblyReference).Assembly;
    }
}
