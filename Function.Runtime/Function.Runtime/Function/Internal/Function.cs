using System;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Function.Internal
{
	// Token: 0x02000046 RID: 70
	public static class Function : Object
	{
		// Token: 0x060002CC RID: 716 RVA: 0x0000C15A File Offset: 0x0000A35A
		// Note: this type is marked as 'beforefieldinit'.
		static Function()
		{
			Il2CppClassPointerStore<Function>.NativeClassPtr = IL2CPP.GetIl2CppClass("Function.Runtime.dll", "Function.Internal", "Function");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Function>.NativeClassPtr);
			Function.NativeFieldInfoPtr_Version = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Function>.NativeClassPtr, "Version");
		}

		// Token: 0x060002CD RID: 717 RVA: 0x000025B8 File Offset: 0x000007B8
		public Function(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x060002CE RID: 718 RVA: 0x0000C194 File Offset: 0x0000A394
		// (set) Token: 0x060002CF RID: 719 RVA: 0x0000C1B4 File Offset: 0x0000A3B4
		public unsafe static string Version
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Function.NativeFieldInfoPtr_Version, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Function.NativeFieldInfoPtr_Version, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04000188 RID: 392
		private static readonly IntPtr NativeFieldInfoPtr_Version;
	}
}
