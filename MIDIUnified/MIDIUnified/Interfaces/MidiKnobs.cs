using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace ForieroEngine.MIDIUnified.Interfaces
{
	// Token: 0x02000125 RID: 293
	public class MidiKnobs : Object
	{
		// Token: 0x170005AC RID: 1452
		// (get) Token: 0x060012E3 RID: 4835 RVA: 0x00056B68 File Offset: 0x00054D68
		// (set) Token: 0x060012E4 RID: 4836 RVA: 0x00056BB4 File Offset: 0x00054DB4
		public unsafe virtual string Id
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiKnobs.NativeMethodInfoPtr_get_Id_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiKnobs.NativeMethodInfoPtr_set_Id_Private_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060012E5 RID: 4837 RVA: 0x00056C10 File Offset: 0x00054E10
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiKnobs.NativeMethodInfoPtr_SetId_Public_Virtual_Final_New_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170005AD RID: 1453
		// (get) Token: 0x060012E6 RID: 4838 RVA: 0x00056C6C File Offset: 0x00054E6C
		public unsafe virtual SortedDictionary<int, IMidiKnob> Knobs
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiKnobs.NativeMethodInfoPtr_get_Knobs_Public_Virtual_Final_New_get_SortedDictionary_2_Int32_IMidiKnob_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SortedDictionary<int, IMidiKnob>>(intPtr3) : null;
			}
		}

		// Token: 0x060012E7 RID: 4839 RVA: 0x00056CC4 File Offset: 0x00054EC4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 957165, RefRangeEnd = 957166, XrefRangeStart = 957152, XrefRangeEnd = 957165, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MidiKnobs()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiKnobs>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiKnobs.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012E8 RID: 4840 RVA: 0x00056D10 File Offset: 0x00054F10
		// Note: this type is marked as 'beforefieldinit'.
		static MidiKnobs()
		{
			Il2CppClassPointerStore<MidiKnobs>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "ForieroEngine.MIDIUnified.Interfaces", "MidiKnobs");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiKnobs>.NativeClassPtr);
			MidiKnobs.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiKnobs>.NativeClassPtr, "<Id>k__BackingField");
			MidiKnobs.NativeFieldInfoPtr_field_Private_SortedDictionary_2_Int32_IMidiKnob_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiKnobs>.NativeClassPtr, "<Knobs>k__BackingField");
			MidiKnobs.NativeMethodInfoPtr_get_Id_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiKnobs>.NativeClassPtr, 100665356);
			MidiKnobs.NativeMethodInfoPtr_set_Id_Private_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiKnobs>.NativeClassPtr, 100665357);
			MidiKnobs.NativeMethodInfoPtr_SetId_Public_Virtual_Final_New_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiKnobs>.NativeClassPtr, 100665358);
			MidiKnobs.NativeMethodInfoPtr_get_Knobs_Public_Virtual_Final_New_get_SortedDictionary_2_Int32_IMidiKnob_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiKnobs>.NativeClassPtr, 100665359);
			MidiKnobs.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiKnobs>.NativeClassPtr, 100665360);
		}

		// Token: 0x060012E9 RID: 4841 RVA: 0x000024BB File Offset: 0x000006BB
		public MidiKnobs(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170005AA RID: 1450
		// (get) Token: 0x060012EA RID: 4842 RVA: 0x00056DCC File Offset: 0x00054FCC
		// (set) Token: 0x060012EB RID: 4843 RVA: 0x00056DF5 File Offset: 0x00054FF5
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiKnobs.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiKnobs.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170005AB RID: 1451
		// (get) Token: 0x060012EC RID: 4844 RVA: 0x00056E1C File Offset: 0x0005501C
		// (set) Token: 0x060012ED RID: 4845 RVA: 0x00056E50 File Offset: 0x00055050
		public unsafe SortedDictionary<int, IMidiKnob> field_Private_SortedDictionary_2_Int32_IMidiKnob_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiKnobs.NativeFieldInfoPtr_field_Private_SortedDictionary_2_Int32_IMidiKnob_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SortedDictionary<int, IMidiKnob>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiKnobs.NativeFieldInfoPtr_field_Private_SortedDictionary_2_Int32_IMidiKnob_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000F14 RID: 3860
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x04000F15 RID: 3861
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_SortedDictionary_2_Int32_IMidiKnob_0;

		// Token: 0x04000F16 RID: 3862
		private static readonly IntPtr NativeMethodInfoPtr_get_Id_Public_Virtual_Final_New_get_String_0;

		// Token: 0x04000F17 RID: 3863
		private static readonly IntPtr NativeMethodInfoPtr_set_Id_Private_set_Void_String_0;

		// Token: 0x04000F18 RID: 3864
		private static readonly IntPtr NativeMethodInfoPtr_SetId_Public_Virtual_Final_New_Void_String_0;

		// Token: 0x04000F19 RID: 3865
		private static readonly IntPtr NativeMethodInfoPtr_get_Knobs_Public_Virtual_Final_New_get_SortedDictionary_2_Int32_IMidiKnob_0;

		// Token: 0x04000F1A RID: 3866
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
