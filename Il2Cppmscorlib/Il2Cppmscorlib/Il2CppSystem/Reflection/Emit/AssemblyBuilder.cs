using System;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Reflection.Emit
{
	// Token: 0x02000643 RID: 1603
	public class AssemblyBuilder : Assembly
	{
		// Token: 0x06004B33 RID: 19251 RVA: 0x001972C5 File Offset: 0x001954C5
		// Note: this type is marked as 'beforefieldinit'.
		static AssemblyBuilder()
		{
			Il2CppClassPointerStore<AssemblyBuilder>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Reflection.Emit", "AssemblyBuilder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AssemblyBuilder>.NativeClassPtr);
		}

		// Token: 0x06004B34 RID: 19252 RVA: 0x0018E338 File Offset: 0x0018C538
		public AssemblyBuilder(IntPtr pointer)
			: base(pointer)
		{
		}
	}
}
