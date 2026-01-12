using System;
using Il2CppInterop.Runtime;

namespace Il2CppSystem
{
	// Token: 0x02000007 RID: 7
	public static class LocalAppContextSwitches : Object
	{
		// Token: 0x06000016 RID: 22 RVA: 0x00002528 File Offset: 0x00000728
		// Note: this type is marked as 'beforefieldinit'.
		static LocalAppContextSwitches()
		{
			Il2CppClassPointerStore<LocalAppContextSwitches>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System", "LocalAppContextSwitches");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LocalAppContextSwitches>.NativeClassPtr);
			LocalAppContextSwitches.NativeFieldInfoPtr_IgnoreEmptyKeySequences = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LocalAppContextSwitches>.NativeClassPtr, "IgnoreEmptyKeySequences");
			LocalAppContextSwitches.NativeFieldInfoPtr_DontThrowOnInvalidSurrogatePairs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LocalAppContextSwitches>.NativeClassPtr, "DontThrowOnInvalidSurrogatePairs");
		}

		// Token: 0x06000017 RID: 23 RVA: 0x000021EC File Offset: 0x000003EC
		public LocalAppContextSwitches(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000018 RID: 24 RVA: 0x00002580 File Offset: 0x00000780
		// (set) Token: 0x06000019 RID: 25 RVA: 0x0000259E File Offset: 0x0000079E
		public unsafe static bool IgnoreEmptyKeySequences
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(LocalAppContextSwitches.NativeFieldInfoPtr_IgnoreEmptyKeySequences, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LocalAppContextSwitches.NativeFieldInfoPtr_IgnoreEmptyKeySequences, (void*)(&value));
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600001A RID: 26 RVA: 0x000025B0 File Offset: 0x000007B0
		// (set) Token: 0x0600001B RID: 27 RVA: 0x000025CE File Offset: 0x000007CE
		public unsafe static bool DontThrowOnInvalidSurrogatePairs
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(LocalAppContextSwitches.NativeFieldInfoPtr_DontThrowOnInvalidSurrogatePairs, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LocalAppContextSwitches.NativeFieldInfoPtr_DontThrowOnInvalidSurrogatePairs, (void*)(&value));
			}
		}

		// Token: 0x04000009 RID: 9
		private static readonly IntPtr NativeFieldInfoPtr_IgnoreEmptyKeySequences;

		// Token: 0x0400000A RID: 10
		private static readonly IntPtr NativeFieldInfoPtr_DontThrowOnInvalidSurrogatePairs;
	}
}
