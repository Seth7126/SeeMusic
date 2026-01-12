using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem
{
	// Token: 0x020001FD RID: 509
	public sealed class DelegateData : Object
	{
		// Token: 0x0600196E RID: 6510 RVA: 0x0009ADF8 File Offset: 0x00098FF8
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DelegateData()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DelegateData>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DelegateData.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600196F RID: 6511 RVA: 0x0009AE44 File Offset: 0x00099044
		// Note: this type is marked as 'beforefieldinit'.
		static DelegateData()
		{
			Il2CppClassPointerStore<DelegateData>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "DelegateData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DelegateData>.NativeClassPtr);
			DelegateData.NativeFieldInfoPtr_target_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DelegateData>.NativeClassPtr, "target_type");
			DelegateData.NativeFieldInfoPtr_method_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DelegateData>.NativeClassPtr, "method_name");
			DelegateData.NativeFieldInfoPtr_curried_first_arg = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DelegateData>.NativeClassPtr, "curried_first_arg");
			DelegateData.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DelegateData>.NativeClassPtr, 100667285);
		}

		// Token: 0x06001970 RID: 6512 RVA: 0x0000215C File Offset: 0x0000035C
		public DelegateData(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700048E RID: 1166
		// (get) Token: 0x06001971 RID: 6513 RVA: 0x0009AEC4 File Offset: 0x000990C4
		// (set) Token: 0x06001972 RID: 6514 RVA: 0x0009AEF8 File Offset: 0x000990F8
		public unsafe Type target_type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DelegateData.NativeFieldInfoPtr_target_type);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DelegateData.NativeFieldInfoPtr_target_type), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700048F RID: 1167
		// (get) Token: 0x06001973 RID: 6515 RVA: 0x0009AF20 File Offset: 0x00099120
		// (set) Token: 0x06001974 RID: 6516 RVA: 0x0009AF49 File Offset: 0x00099149
		public unsafe string method_name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DelegateData.NativeFieldInfoPtr_method_name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DelegateData.NativeFieldInfoPtr_method_name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000490 RID: 1168
		// (get) Token: 0x06001975 RID: 6517 RVA: 0x0009AF70 File Offset: 0x00099170
		// (set) Token: 0x06001976 RID: 6518 RVA: 0x0009AF98 File Offset: 0x00099198
		public unsafe bool curried_first_arg
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DelegateData.NativeFieldInfoPtr_curried_first_arg);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DelegateData.NativeFieldInfoPtr_curried_first_arg)) = value;
			}
		}

		// Token: 0x040017A5 RID: 6053
		private static readonly IntPtr NativeFieldInfoPtr_target_type;

		// Token: 0x040017A6 RID: 6054
		private static readonly IntPtr NativeFieldInfoPtr_method_name;

		// Token: 0x040017A7 RID: 6055
		private static readonly IntPtr NativeFieldInfoPtr_curried_first_arg;

		// Token: 0x040017A8 RID: 6056
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
