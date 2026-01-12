using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace ForieroEngine.MIDIUnified.Interfaces
{
	// Token: 0x02000116 RID: 278
	public class MidiButtons : Object
	{
		// Token: 0x17000585 RID: 1413
		// (get) Token: 0x0600125F RID: 4703 RVA: 0x00053D98 File Offset: 0x00051F98
		// (set) Token: 0x06001260 RID: 4704 RVA: 0x00053DE4 File Offset: 0x00051FE4
		public unsafe virtual string Id
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiButtons.NativeMethodInfoPtr_get_Id_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiButtons.NativeMethodInfoPtr_set_Id_Private_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06001261 RID: 4705 RVA: 0x00053E40 File Offset: 0x00052040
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiButtons.NativeMethodInfoPtr_SetId_Public_Virtual_Final_New_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000586 RID: 1414
		// (get) Token: 0x06001262 RID: 4706 RVA: 0x00053E9C File Offset: 0x0005209C
		public unsafe virtual SortedDictionary<int, IMidiButton> Buttons
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiButtons.NativeMethodInfoPtr_get_Buttons_Public_Virtual_Final_New_get_SortedDictionary_2_Int32_IMidiButton_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SortedDictionary<int, IMidiButton>>(intPtr3) : null;
			}
		}

		// Token: 0x06001263 RID: 4707 RVA: 0x00053EF4 File Offset: 0x000520F4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 956765, RefRangeEnd = 956766, XrefRangeStart = 956752, XrefRangeEnd = 956765, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MidiButtons()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiButtons>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiButtons.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001264 RID: 4708 RVA: 0x00053F40 File Offset: 0x00052140
		// Note: this type is marked as 'beforefieldinit'.
		static MidiButtons()
		{
			Il2CppClassPointerStore<MidiButtons>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "ForieroEngine.MIDIUnified.Interfaces", "MidiButtons");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiButtons>.NativeClassPtr);
			MidiButtons.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiButtons>.NativeClassPtr, "<Id>k__BackingField");
			MidiButtons.NativeFieldInfoPtr_field_Private_SortedDictionary_2_Int32_IMidiButton_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiButtons>.NativeClassPtr, "<Buttons>k__BackingField");
			MidiButtons.NativeMethodInfoPtr_get_Id_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiButtons>.NativeClassPtr, 100665265);
			MidiButtons.NativeMethodInfoPtr_set_Id_Private_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiButtons>.NativeClassPtr, 100665266);
			MidiButtons.NativeMethodInfoPtr_SetId_Public_Virtual_Final_New_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiButtons>.NativeClassPtr, 100665267);
			MidiButtons.NativeMethodInfoPtr_get_Buttons_Public_Virtual_Final_New_get_SortedDictionary_2_Int32_IMidiButton_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiButtons>.NativeClassPtr, 100665268);
			MidiButtons.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiButtons>.NativeClassPtr, 100665269);
		}

		// Token: 0x06001265 RID: 4709 RVA: 0x000024BB File Offset: 0x000006BB
		public MidiButtons(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000583 RID: 1411
		// (get) Token: 0x06001266 RID: 4710 RVA: 0x00053FFC File Offset: 0x000521FC
		// (set) Token: 0x06001267 RID: 4711 RVA: 0x00054025 File Offset: 0x00052225
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiButtons.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiButtons.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000584 RID: 1412
		// (get) Token: 0x06001268 RID: 4712 RVA: 0x0005404C File Offset: 0x0005224C
		// (set) Token: 0x06001269 RID: 4713 RVA: 0x00054080 File Offset: 0x00052280
		public unsafe SortedDictionary<int, IMidiButton> field_Private_SortedDictionary_2_Int32_IMidiButton_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiButtons.NativeFieldInfoPtr_field_Private_SortedDictionary_2_Int32_IMidiButton_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SortedDictionary<int, IMidiButton>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiButtons.NativeFieldInfoPtr_field_Private_SortedDictionary_2_Int32_IMidiButton_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000EA3 RID: 3747
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x04000EA4 RID: 3748
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_SortedDictionary_2_Int32_IMidiButton_0;

		// Token: 0x04000EA5 RID: 3749
		private static readonly IntPtr NativeMethodInfoPtr_get_Id_Public_Virtual_Final_New_get_String_0;

		// Token: 0x04000EA6 RID: 3750
		private static readonly IntPtr NativeMethodInfoPtr_set_Id_Private_set_Void_String_0;

		// Token: 0x04000EA7 RID: 3751
		private static readonly IntPtr NativeMethodInfoPtr_SetId_Public_Virtual_Final_New_Void_String_0;

		// Token: 0x04000EA8 RID: 3752
		private static readonly IntPtr NativeMethodInfoPtr_get_Buttons_Public_Virtual_Final_New_get_SortedDictionary_2_Int32_IMidiButton_0;

		// Token: 0x04000EA9 RID: 3753
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
