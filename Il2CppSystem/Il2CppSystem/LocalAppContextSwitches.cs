using System;
using Il2CppInterop.Runtime;

namespace Il2CppSystem
{
	// Token: 0x020000CF RID: 207
	public static class LocalAppContextSwitches : Object
	{
		// Token: 0x060008EB RID: 2283 RVA: 0x0002F286 File Offset: 0x0002D486
		// Note: this type is marked as 'beforefieldinit'.
		static LocalAppContextSwitches()
		{
			Il2CppClassPointerStore<LocalAppContextSwitches>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System", "LocalAppContextSwitches");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LocalAppContextSwitches>.NativeClassPtr);
			LocalAppContextSwitches.NativeFieldInfoPtr_MemberDescriptorEqualsReturnsFalseIfEquivalent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LocalAppContextSwitches>.NativeClassPtr, "MemberDescriptorEqualsReturnsFalseIfEquivalent");
		}

		// Token: 0x060008EC RID: 2284 RVA: 0x0000257C File Offset: 0x0000077C
		public LocalAppContextSwitches(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700024F RID: 591
		// (get) Token: 0x060008ED RID: 2285 RVA: 0x0002F2C0 File Offset: 0x0002D4C0
		// (set) Token: 0x060008EE RID: 2286 RVA: 0x0002F2DE File Offset: 0x0002D4DE
		public unsafe static bool MemberDescriptorEqualsReturnsFalseIfEquivalent
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(LocalAppContextSwitches.NativeFieldInfoPtr_MemberDescriptorEqualsReturnsFalseIfEquivalent, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LocalAppContextSwitches.NativeFieldInfoPtr_MemberDescriptorEqualsReturnsFalseIfEquivalent, (void*)(&value));
			}
		}

		// Token: 0x0400074E RID: 1870
		private static readonly IntPtr NativeFieldInfoPtr_MemberDescriptorEqualsReturnsFalseIfEquivalent;
	}
}
