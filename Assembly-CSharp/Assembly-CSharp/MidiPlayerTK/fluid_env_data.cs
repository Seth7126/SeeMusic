using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace MidiPlayerTK
{
	// Token: 0x020003E6 RID: 998
	public class fluid_env_data : Object
	{
		// Token: 0x0600B32C RID: 45868 RVA: 0x003B5D54 File Offset: 0x003B3F54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 422984, XrefRangeEnd = 423012, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), fluid_env_data.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600B32D RID: 45869 RVA: 0x003B5DAC File Offset: 0x003B3FAC
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe fluid_env_data()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<fluid_env_data>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_env_data.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B32E RID: 45870 RVA: 0x003B5DF8 File Offset: 0x003B3FF8
		// Note: this type is marked as 'beforefieldinit'.
		static fluid_env_data()
		{
			Il2CppClassPointerStore<fluid_env_data>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MidiPlayerTK", "fluid_env_data");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<fluid_env_data>.NativeClassPtr);
			fluid_env_data.NativeFieldInfoPtr_count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_env_data>.NativeClassPtr, "count");
			fluid_env_data.NativeFieldInfoPtr_coeff = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_env_data>.NativeClassPtr, "coeff");
			fluid_env_data.NativeFieldInfoPtr_incr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_env_data>.NativeClassPtr, "incr");
			fluid_env_data.NativeFieldInfoPtr_min = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_env_data>.NativeClassPtr, "min");
			fluid_env_data.NativeFieldInfoPtr_max = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_env_data>.NativeClassPtr, "max");
			fluid_env_data.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_env_data>.NativeClassPtr, 100691858);
			fluid_env_data.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_env_data>.NativeClassPtr, 100691859);
		}

		// Token: 0x0600B32F RID: 45871 RVA: 0x00003C40 File Offset: 0x00001E40
		public fluid_env_data(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17002242 RID: 8770
		// (get) Token: 0x0600B330 RID: 45872 RVA: 0x003B5EB4 File Offset: 0x003B40B4
		// (set) Token: 0x0600B331 RID: 45873 RVA: 0x003B5EDC File Offset: 0x003B40DC
		public unsafe uint count
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_env_data.NativeFieldInfoPtr_count);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_env_data.NativeFieldInfoPtr_count)) = value;
			}
		}

		// Token: 0x17002243 RID: 8771
		// (get) Token: 0x0600B332 RID: 45874 RVA: 0x003B5F00 File Offset: 0x003B4100
		// (set) Token: 0x0600B333 RID: 45875 RVA: 0x003B5F28 File Offset: 0x003B4128
		public unsafe float coeff
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_env_data.NativeFieldInfoPtr_coeff);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_env_data.NativeFieldInfoPtr_coeff)) = value;
			}
		}

		// Token: 0x17002244 RID: 8772
		// (get) Token: 0x0600B334 RID: 45876 RVA: 0x003B5F4C File Offset: 0x003B414C
		// (set) Token: 0x0600B335 RID: 45877 RVA: 0x003B5F74 File Offset: 0x003B4174
		public unsafe float incr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_env_data.NativeFieldInfoPtr_incr);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_env_data.NativeFieldInfoPtr_incr)) = value;
			}
		}

		// Token: 0x17002245 RID: 8773
		// (get) Token: 0x0600B336 RID: 45878 RVA: 0x003B5F98 File Offset: 0x003B4198
		// (set) Token: 0x0600B337 RID: 45879 RVA: 0x003B5FC0 File Offset: 0x003B41C0
		public unsafe float min
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_env_data.NativeFieldInfoPtr_min);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_env_data.NativeFieldInfoPtr_min)) = value;
			}
		}

		// Token: 0x17002246 RID: 8774
		// (get) Token: 0x0600B338 RID: 45880 RVA: 0x003B5FE4 File Offset: 0x003B41E4
		// (set) Token: 0x0600B339 RID: 45881 RVA: 0x003B600C File Offset: 0x003B420C
		public unsafe float max
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_env_data.NativeFieldInfoPtr_max);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_env_data.NativeFieldInfoPtr_max)) = value;
			}
		}

		// Token: 0x0400919D RID: 37277
		private static readonly IntPtr NativeFieldInfoPtr_count;

		// Token: 0x0400919E RID: 37278
		private static readonly IntPtr NativeFieldInfoPtr_coeff;

		// Token: 0x0400919F RID: 37279
		private static readonly IntPtr NativeFieldInfoPtr_incr;

		// Token: 0x040091A0 RID: 37280
		private static readonly IntPtr NativeFieldInfoPtr_min;

		// Token: 0x040091A1 RID: 37281
		private static readonly IntPtr NativeFieldInfoPtr_max;

		// Token: 0x040091A2 RID: 37282
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x040091A3 RID: 37283
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
