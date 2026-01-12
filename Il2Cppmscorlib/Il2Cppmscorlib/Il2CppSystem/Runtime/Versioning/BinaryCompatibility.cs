using System;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Runtime.Versioning
{
	// Token: 0x020004AC RID: 1196
	public static class BinaryCompatibility : Object
	{
		// Token: 0x06003A0F RID: 14863 RVA: 0x00140E98 File Offset: 0x0013F098
		// Note: this type is marked as 'beforefieldinit'.
		static BinaryCompatibility()
		{
			Il2CppClassPointerStore<BinaryCompatibility>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Versioning", "BinaryCompatibility");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BinaryCompatibility>.NativeClassPtr);
			BinaryCompatibility.NativeFieldInfoPtr_TargetsAtLeast_Desktop_V4_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinaryCompatibility>.NativeClassPtr, "TargetsAtLeast_Desktop_V4_5");
			BinaryCompatibility.NativeFieldInfoPtr_TargetsAtLeast_Desktop_V4_5_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinaryCompatibility>.NativeClassPtr, "TargetsAtLeast_Desktop_V4_5_1");
		}

		// Token: 0x06003A10 RID: 14864 RVA: 0x0000215C File Offset: 0x0000035C
		public BinaryCompatibility(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000D61 RID: 3425
		// (get) Token: 0x06003A11 RID: 14865 RVA: 0x00140EF0 File Offset: 0x0013F0F0
		// (set) Token: 0x06003A12 RID: 14866 RVA: 0x00140F0E File Offset: 0x0013F10E
		public unsafe static bool TargetsAtLeast_Desktop_V4_5
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(BinaryCompatibility.NativeFieldInfoPtr_TargetsAtLeast_Desktop_V4_5, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BinaryCompatibility.NativeFieldInfoPtr_TargetsAtLeast_Desktop_V4_5, (void*)(&value));
			}
		}

		// Token: 0x17000D62 RID: 3426
		// (get) Token: 0x06003A13 RID: 14867 RVA: 0x00140F20 File Offset: 0x0013F120
		// (set) Token: 0x06003A14 RID: 14868 RVA: 0x00140F3E File Offset: 0x0013F13E
		public unsafe static bool TargetsAtLeast_Desktop_V4_5_1
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(BinaryCompatibility.NativeFieldInfoPtr_TargetsAtLeast_Desktop_V4_5_1, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BinaryCompatibility.NativeFieldInfoPtr_TargetsAtLeast_Desktop_V4_5_1, (void*)(&value));
			}
		}

		// Token: 0x04003183 RID: 12675
		private static readonly IntPtr NativeFieldInfoPtr_TargetsAtLeast_Desktop_V4_5;

		// Token: 0x04003184 RID: 12676
		private static readonly IntPtr NativeFieldInfoPtr_TargetsAtLeast_Desktop_V4_5_1;
	}
}
