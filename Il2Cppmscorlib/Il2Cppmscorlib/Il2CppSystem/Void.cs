using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;

namespace Il2CppSystem
{
	// Token: 0x02000173 RID: 371
	[StructLayout(2)]
	public struct Void
	{
		// Token: 0x060013F5 RID: 5109 RVA: 0x0007AA51 File Offset: 0x00078C51
		// Note: this type is marked as 'beforefieldinit'.
		static Void()
		{
			Il2CppClassPointerStore<Void>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "Void");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Void>.NativeClassPtr);
		}

		// Token: 0x060013F6 RID: 5110 RVA: 0x0007AA76 File Offset: 0x00078C76
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Void>.NativeClassPtr, ref this));
		}
	}
}
