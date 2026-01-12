using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.IO.Pipes
{
	// Token: 0x02000367 RID: 871
	[StructLayout(2)]
	public struct VoidResult
	{
		// Token: 0x06001CCD RID: 7373 RVA: 0x000A1C51 File Offset: 0x0009FE51
		// Note: this type is marked as 'beforefieldinit'.
		static VoidResult()
		{
			Il2CppClassPointerStore<VoidResult>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.IO.Pipes", "VoidResult");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VoidResult>.NativeClassPtr);
		}

		// Token: 0x06001CCE RID: 7374 RVA: 0x000A1C76 File Offset: 0x0009FE76
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<VoidResult>.NativeClassPtr, ref this));
		}
	}
}
