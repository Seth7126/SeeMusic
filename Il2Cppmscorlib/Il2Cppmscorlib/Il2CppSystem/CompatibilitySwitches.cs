using System;
using Il2CppInterop.Runtime;

namespace Il2CppSystem
{
	// Token: 0x020001F1 RID: 497
	public static class CompatibilitySwitches : Object
	{
		// Token: 0x060018AD RID: 6317 RVA: 0x00097B61 File Offset: 0x00095D61
		// Note: this type is marked as 'beforefieldinit'.
		static CompatibilitySwitches()
		{
			Il2CppClassPointerStore<CompatibilitySwitches>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "CompatibilitySwitches");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CompatibilitySwitches>.NativeClassPtr);
			CompatibilitySwitches.NativeFieldInfoPtr_IsAppEarlierThanWindowsPhone8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CompatibilitySwitches>.NativeClassPtr, "IsAppEarlierThanWindowsPhone8");
		}

		// Token: 0x060018AE RID: 6318 RVA: 0x0000215C File Offset: 0x0000035C
		public CompatibilitySwitches(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700044C RID: 1100
		// (get) Token: 0x060018AF RID: 6319 RVA: 0x00097B9C File Offset: 0x00095D9C
		// (set) Token: 0x060018B0 RID: 6320 RVA: 0x00097BBA File Offset: 0x00095DBA
		public unsafe static bool IsAppEarlierThanWindowsPhone8
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(CompatibilitySwitches.NativeFieldInfoPtr_IsAppEarlierThanWindowsPhone8, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CompatibilitySwitches.NativeFieldInfoPtr_IsAppEarlierThanWindowsPhone8, (void*)(&value));
			}
		}

		// Token: 0x040016EC RID: 5868
		private static readonly IntPtr NativeFieldInfoPtr_IsAppEarlierThanWindowsPhone8;
	}
}
