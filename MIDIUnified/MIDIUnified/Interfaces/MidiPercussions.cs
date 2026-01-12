using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace ForieroEngine.MIDIUnified.Interfaces
{
	// Token: 0x02000128 RID: 296
	public class MidiPercussions : Object
	{
		// Token: 0x170005B1 RID: 1457
		// (get) Token: 0x060012F3 RID: 4851 RVA: 0x00056F24 File Offset: 0x00055124
		// (set) Token: 0x060012F4 RID: 4852 RVA: 0x00056F70 File Offset: 0x00055170
		public unsafe virtual string Id
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPercussions.NativeMethodInfoPtr_get_Id_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 29374, RefRangeEnd = 29394, XrefRangeStart = 29374, XrefRangeEnd = 29394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPercussions.NativeMethodInfoPtr_set_Id_Private_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060012F5 RID: 4853 RVA: 0x00056FCC File Offset: 0x000551CC
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 29374, RefRangeEnd = 29394, XrefRangeStart = 29374, XrefRangeEnd = 29394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetId(string id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(id);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPercussions.NativeMethodInfoPtr_SetId_Public_Virtual_Final_New_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170005B2 RID: 1458
		// (get) Token: 0x060012F6 RID: 4854 RVA: 0x00057028 File Offset: 0x00055228
		public unsafe virtual SortedDictionary<int, IMidiPercussion> Perscussions
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPercussions.NativeMethodInfoPtr_get_Perscussions_Public_Virtual_Final_New_get_SortedDictionary_2_Int32_IMidiPercussion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SortedDictionary<int, IMidiPercussion>>(intPtr3) : null;
			}
		}

		// Token: 0x060012F7 RID: 4855 RVA: 0x00057080 File Offset: 0x00055280
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 957179, RefRangeEnd = 957180, XrefRangeStart = 957166, XrefRangeEnd = 957179, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MidiPercussions()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiPercussions>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPercussions.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012F8 RID: 4856 RVA: 0x000570CC File Offset: 0x000552CC
		// Note: this type is marked as 'beforefieldinit'.
		static MidiPercussions()
		{
			Il2CppClassPointerStore<MidiPercussions>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "ForieroEngine.MIDIUnified.Interfaces", "MidiPercussions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiPercussions>.NativeClassPtr);
			MidiPercussions.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiPercussions>.NativeClassPtr, "<Id>k__BackingField");
			MidiPercussions.NativeFieldInfoPtr_field_Private_SortedDictionary_2_Int32_IMidiPercussion_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiPercussions>.NativeClassPtr, "<Perscussions>k__BackingField");
			MidiPercussions.NativeMethodInfoPtr_get_Id_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPercussions>.NativeClassPtr, 100665362);
			MidiPercussions.NativeMethodInfoPtr_set_Id_Private_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPercussions>.NativeClassPtr, 100665363);
			MidiPercussions.NativeMethodInfoPtr_SetId_Public_Virtual_Final_New_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPercussions>.NativeClassPtr, 100665364);
			MidiPercussions.NativeMethodInfoPtr_get_Perscussions_Public_Virtual_Final_New_get_SortedDictionary_2_Int32_IMidiPercussion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPercussions>.NativeClassPtr, 100665365);
			MidiPercussions.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPercussions>.NativeClassPtr, 100665366);
		}

		// Token: 0x060012F9 RID: 4857 RVA: 0x000024BB File Offset: 0x000006BB
		public MidiPercussions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170005AF RID: 1455
		// (get) Token: 0x060012FA RID: 4858 RVA: 0x00057188 File Offset: 0x00055388
		// (set) Token: 0x060012FB RID: 4859 RVA: 0x000571B1 File Offset: 0x000553B1
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiPercussions.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiPercussions.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170005B0 RID: 1456
		// (get) Token: 0x060012FC RID: 4860 RVA: 0x000571D8 File Offset: 0x000553D8
		// (set) Token: 0x060012FD RID: 4861 RVA: 0x0005720C File Offset: 0x0005540C
		public unsafe SortedDictionary<int, IMidiPercussion> field_Private_SortedDictionary_2_Int32_IMidiPercussion_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiPercussions.NativeFieldInfoPtr_field_Private_SortedDictionary_2_Int32_IMidiPercussion_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SortedDictionary<int, IMidiPercussion>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiPercussions.NativeFieldInfoPtr_field_Private_SortedDictionary_2_Int32_IMidiPercussion_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000F1C RID: 3868
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x04000F1D RID: 3869
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_SortedDictionary_2_Int32_IMidiPercussion_0;

		// Token: 0x04000F1E RID: 3870
		private static readonly IntPtr NativeMethodInfoPtr_get_Id_Public_Virtual_Final_New_get_String_0;

		// Token: 0x04000F1F RID: 3871
		private static readonly IntPtr NativeMethodInfoPtr_set_Id_Private_set_Void_String_0;

		// Token: 0x04000F20 RID: 3872
		private static readonly IntPtr NativeMethodInfoPtr_SetId_Public_Virtual_Final_New_Void_String_0;

		// Token: 0x04000F21 RID: 3873
		private static readonly IntPtr NativeMethodInfoPtr_get_Perscussions_Public_Virtual_Final_New_get_SortedDictionary_2_Int32_IMidiPercussion_0;

		// Token: 0x04000F22 RID: 3874
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
