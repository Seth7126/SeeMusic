using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace ForieroEngine.MIDIUnified.Interfaces
{
	// Token: 0x02000122 RID: 290
	public class MidiKeys : Object
	{
		// Token: 0x1700059D RID: 1437
		// (get) Token: 0x0600129F RID: 4767 RVA: 0x00054FA8 File Offset: 0x000531A8
		// (set) Token: 0x060012A0 RID: 4768 RVA: 0x00054FF4 File Offset: 0x000531F4
		public unsafe virtual string Id
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiKeys.NativeMethodInfoPtr_get_Id_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiKeys.NativeMethodInfoPtr_set_Id_Private_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060012A1 RID: 4769 RVA: 0x00055050 File Offset: 0x00053250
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiKeys.NativeMethodInfoPtr_SetId_Public_Virtual_Final_New_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700059E RID: 1438
		// (get) Token: 0x060012A2 RID: 4770 RVA: 0x000550AC File Offset: 0x000532AC
		public unsafe virtual SortedDictionary<int, IMidiKey> Keys
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiKeys.NativeMethodInfoPtr_get_Keys_Public_Virtual_Final_New_get_SortedDictionary_2_Int32_IMidiKey_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SortedDictionary<int, IMidiKey>>(intPtr3) : null;
			}
		}

		// Token: 0x060012A3 RID: 4771 RVA: 0x00055104 File Offset: 0x00053304
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 956851, RefRangeEnd = 956852, XrefRangeStart = 956838, XrefRangeEnd = 956851, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MidiKeys()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiKeys>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiKeys.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012A4 RID: 4772 RVA: 0x00055150 File Offset: 0x00053350
		// Note: this type is marked as 'beforefieldinit'.
		static MidiKeys()
		{
			Il2CppClassPointerStore<MidiKeys>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "ForieroEngine.MIDIUnified.Interfaces", "MidiKeys");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiKeys>.NativeClassPtr);
			MidiKeys.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiKeys>.NativeClassPtr, "<Id>k__BackingField");
			MidiKeys.NativeFieldInfoPtr_field_Private_SortedDictionary_2_Int32_IMidiKey_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiKeys>.NativeClassPtr, "<Keys>k__BackingField");
			MidiKeys.NativeMethodInfoPtr_get_Id_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiKeys>.NativeClassPtr, 100665298);
			MidiKeys.NativeMethodInfoPtr_set_Id_Private_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiKeys>.NativeClassPtr, 100665299);
			MidiKeys.NativeMethodInfoPtr_SetId_Public_Virtual_Final_New_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiKeys>.NativeClassPtr, 100665300);
			MidiKeys.NativeMethodInfoPtr_get_Keys_Public_Virtual_Final_New_get_SortedDictionary_2_Int32_IMidiKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiKeys>.NativeClassPtr, 100665301);
			MidiKeys.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiKeys>.NativeClassPtr, 100665302);
		}

		// Token: 0x060012A5 RID: 4773 RVA: 0x000024BB File Offset: 0x000006BB
		public MidiKeys(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700059B RID: 1435
		// (get) Token: 0x060012A6 RID: 4774 RVA: 0x0005520C File Offset: 0x0005340C
		// (set) Token: 0x060012A7 RID: 4775 RVA: 0x00055235 File Offset: 0x00053435
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiKeys.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiKeys.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700059C RID: 1436
		// (get) Token: 0x060012A8 RID: 4776 RVA: 0x0005525C File Offset: 0x0005345C
		// (set) Token: 0x060012A9 RID: 4777 RVA: 0x00055290 File Offset: 0x00053490
		public unsafe SortedDictionary<int, IMidiKey> field_Private_SortedDictionary_2_Int32_IMidiKey_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiKeys.NativeFieldInfoPtr_field_Private_SortedDictionary_2_Int32_IMidiKey_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SortedDictionary<int, IMidiKey>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiKeys.NativeFieldInfoPtr_field_Private_SortedDictionary_2_Int32_IMidiKey_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000ED8 RID: 3800
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x04000ED9 RID: 3801
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_SortedDictionary_2_Int32_IMidiKey_0;

		// Token: 0x04000EDA RID: 3802
		private static readonly IntPtr NativeMethodInfoPtr_get_Id_Public_Virtual_Final_New_get_String_0;

		// Token: 0x04000EDB RID: 3803
		private static readonly IntPtr NativeMethodInfoPtr_set_Id_Private_set_Void_String_0;

		// Token: 0x04000EDC RID: 3804
		private static readonly IntPtr NativeMethodInfoPtr_SetId_Public_Virtual_Final_New_Void_String_0;

		// Token: 0x04000EDD RID: 3805
		private static readonly IntPtr NativeMethodInfoPtr_get_Keys_Public_Virtual_Final_New_get_SortedDictionary_2_Int32_IMidiKey_0;

		// Token: 0x04000EDE RID: 3806
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
