using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace MidiPlayerTK
{
	// Token: 0x02000158 RID: 344
	public class BuilderInfo : Object
	{
		// Token: 0x17000C61 RID: 3169
		// (get) Token: 0x060041C9 RID: 16841 RVA: 0x001630EC File Offset: 0x001612EC
		public unsafe IEnumerable<string> Infos
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 159180, RefRangeEnd = 159182, XrefRangeStart = 159173, XrefRangeEnd = 159180, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BuilderInfo.NativeMethodInfoPtr_get_Infos_Public_get_IEnumerable_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<string>>(intPtr3) : null;
			}
		}

		// Token: 0x17000C62 RID: 3170
		// (get) Token: 0x060041CA RID: 16842 RVA: 0x00163144 File Offset: 0x00161344
		public unsafe int Count
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 159182, XrefRangeEnd = 159184, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BuilderInfo.NativeMethodInfoPtr_get_Count_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060041CB RID: 16843 RVA: 0x00163194 File Offset: 0x00161394
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 159184, XrefRangeEnd = 159203, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BuilderInfo()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BuilderInfo>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BuilderInfo.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060041CC RID: 16844 RVA: 0x001631E0 File Offset: 0x001613E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 159203, XrefRangeEnd = 159221, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BuilderInfo.NativeMethodInfoPtr_Reset_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060041CD RID: 16845 RVA: 0x00163224 File Offset: 0x00161424
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 159221, XrefRangeEnd = 159247, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BuilderInfo.NativeMethodInfoPtr_GetString_Public_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060041CE RID: 16846 RVA: 0x00163270 File Offset: 0x00161470
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 159247, XrefRangeEnd = 159260, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Add(string line, int mode = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(line);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BuilderInfo.NativeMethodInfoPtr_Add_Public_Void_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060041CF RID: 16847 RVA: 0x001632DC File Offset: 0x001614DC
		// Note: this type is marked as 'beforefieldinit'.
		static BuilderInfo()
		{
			Il2CppClassPointerStore<BuilderInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MidiPlayerTK", "BuilderInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BuilderInfo>.NativeClassPtr);
			BuilderInfo.NativeFieldInfoPtr_info1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BuilderInfo>.NativeClassPtr, "info1");
			BuilderInfo.NativeFieldInfoPtr_info2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BuilderInfo>.NativeClassPtr, "info2");
			BuilderInfo.NativeFieldInfoPtr_info3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BuilderInfo>.NativeClassPtr, "info3");
			BuilderInfo.NativeMethodInfoPtr_get_Infos_Public_get_IEnumerable_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BuilderInfo>.NativeClassPtr, 100674044);
			BuilderInfo.NativeMethodInfoPtr_get_Count_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BuilderInfo>.NativeClassPtr, 100674045);
			BuilderInfo.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BuilderInfo>.NativeClassPtr, 100674046);
			BuilderInfo.NativeMethodInfoPtr_Reset_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BuilderInfo>.NativeClassPtr, 100674047);
			BuilderInfo.NativeMethodInfoPtr_GetString_Public_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BuilderInfo>.NativeClassPtr, 100674048);
			BuilderInfo.NativeMethodInfoPtr_Add_Public_Void_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BuilderInfo>.NativeClassPtr, 100674049);
		}

		// Token: 0x060041D0 RID: 16848 RVA: 0x00003C40 File Offset: 0x00001E40
		public BuilderInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000C5E RID: 3166
		// (get) Token: 0x060041D1 RID: 16849 RVA: 0x001633C0 File Offset: 0x001615C0
		// (set) Token: 0x060041D2 RID: 16850 RVA: 0x001633F4 File Offset: 0x001615F4
		public unsafe List<string> info1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BuilderInfo.NativeFieldInfoPtr_info1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BuilderInfo.NativeFieldInfoPtr_info1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C5F RID: 3167
		// (get) Token: 0x060041D3 RID: 16851 RVA: 0x0016341C File Offset: 0x0016161C
		// (set) Token: 0x060041D4 RID: 16852 RVA: 0x00163450 File Offset: 0x00161650
		public unsafe List<string> info2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BuilderInfo.NativeFieldInfoPtr_info2);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BuilderInfo.NativeFieldInfoPtr_info2), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C60 RID: 3168
		// (get) Token: 0x060041D5 RID: 16853 RVA: 0x00163478 File Offset: 0x00161678
		// (set) Token: 0x060041D6 RID: 16854 RVA: 0x001634AC File Offset: 0x001616AC
		public unsafe List<string> info3
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BuilderInfo.NativeFieldInfoPtr_info3);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BuilderInfo.NativeFieldInfoPtr_info3), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400360F RID: 13839
		private static readonly IntPtr NativeFieldInfoPtr_info1;

		// Token: 0x04003610 RID: 13840
		private static readonly IntPtr NativeFieldInfoPtr_info2;

		// Token: 0x04003611 RID: 13841
		private static readonly IntPtr NativeFieldInfoPtr_info3;

		// Token: 0x04003612 RID: 13842
		private static readonly IntPtr NativeMethodInfoPtr_get_Infos_Public_get_IEnumerable_1_String_0;

		// Token: 0x04003613 RID: 13843
		private static readonly IntPtr NativeMethodInfoPtr_get_Count_Public_get_Int32_0;

		// Token: 0x04003614 RID: 13844
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04003615 RID: 13845
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Void_0;

		// Token: 0x04003616 RID: 13846
		private static readonly IntPtr NativeMethodInfoPtr_GetString_Public_String_0;

		// Token: 0x04003617 RID: 13847
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Void_String_Int32_0;
	}
}
