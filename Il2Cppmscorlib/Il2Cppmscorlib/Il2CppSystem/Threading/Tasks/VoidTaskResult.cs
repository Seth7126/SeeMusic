using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Threading.Tasks
{
	// Token: 0x02000312 RID: 786
	[StructLayout(2)]
	public struct VoidTaskResult
	{
		// Token: 0x060025B1 RID: 9649 RVA: 0x000D7D52 File Offset: 0x000D5F52
		// Note: this type is marked as 'beforefieldinit'.
		static VoidTaskResult()
		{
			Il2CppClassPointerStore<VoidTaskResult>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading.Tasks", "VoidTaskResult");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VoidTaskResult>.NativeClassPtr);
		}

		// Token: 0x060025B2 RID: 9650 RVA: 0x000D7D77 File Offset: 0x000D5F77
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<VoidTaskResult>.NativeClassPtr, ref this));
		}
	}
}
