using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Il2CppMono
{
	// Token: 0x02000032 RID: 50
	public static class Runtime : Object
	{
		// Token: 0x060000B4 RID: 180 RVA: 0x00006954 File Offset: 0x00004B54
		// Note: this type is marked as 'beforefieldinit'.
		static Runtime()
		{
			Il2CppClassPointerStore<Runtime>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "Mono", "Runtime");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Runtime>.NativeClassPtr);
			Runtime.NativeFieldInfoPtr_dump = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Runtime>.NativeClassPtr, "dump");
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x0000215C File Offset: 0x0000035C
		public Runtime(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x060000B6 RID: 182 RVA: 0x00006990 File Offset: 0x00004B90
		// (set) Token: 0x060000B7 RID: 183 RVA: 0x000069BB File Offset: 0x00004BBB
		public unsafe static Object dump
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Runtime.NativeFieldInfoPtr_dump, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Runtime.NativeFieldInfoPtr_dump, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040001C5 RID: 453
		private static readonly IntPtr NativeFieldInfoPtr_dump;
	}
}
