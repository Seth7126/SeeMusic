using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Il2CppMono
{
	// Token: 0x02000041 RID: 65
	[StructLayout(2)]
	public struct ValueTuple
	{
		// Token: 0x060000F0 RID: 240 RVA: 0x00007A54 File Offset: 0x00005C54
		// Note: this type is marked as 'beforefieldinit'.
		static ValueTuple()
		{
			Il2CppClassPointerStore<ValueTuple>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "Mono", "ValueTuple");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ValueTuple>.NativeClassPtr);
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x00007A79 File Offset: 0x00005C79
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ValueTuple>.NativeClassPtr, ref this));
		}
	}
}
