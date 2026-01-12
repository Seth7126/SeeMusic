using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace MidiPlayerTK
{
	// Token: 0x02000220 RID: 544
	public class ImBank : Object
	{
		// Token: 0x0600651A RID: 25882 RVA: 0x0022452C File Offset: 0x0022272C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 237926, XrefRangeEnd = 237946, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe List<string> GetDescription()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ImBank.NativeMethodInfoPtr_GetDescription_Public_List_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr3) : null;
		}

		// Token: 0x0600651B RID: 25883 RVA: 0x00224584 File Offset: 0x00222784
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 237951, RefRangeEnd = 237954, XrefRangeStart = 237946, XrefRangeEnd = 237951, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ImBank()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ImBank>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ImBank.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600651C RID: 25884 RVA: 0x002245D0 File Offset: 0x002227D0
		// Note: this type is marked as 'beforefieldinit'.
		static ImBank()
		{
			Il2CppClassPointerStore<ImBank>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MidiPlayerTK", "ImBank");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ImBank>.NativeClassPtr);
			ImBank.NativeFieldInfoPtr_BankNumber = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ImBank>.NativeClassPtr, "BankNumber");
			ImBank.NativeFieldInfoPtr_defpresets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ImBank>.NativeClassPtr, "defpresets");
			ImBank.NativeFieldInfoPtr_Description = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ImBank>.NativeClassPtr, "Description");
			ImBank.NativeFieldInfoPtr_PatchCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ImBank>.NativeClassPtr, "PatchCount");
			ImBank.NativeMethodInfoPtr_GetDescription_Public_List_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ImBank>.NativeClassPtr, 100679996);
			ImBank.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ImBank>.NativeClassPtr, 100679997);
		}

		// Token: 0x0600651D RID: 25885 RVA: 0x00003C40 File Offset: 0x00001E40
		public ImBank(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170012BD RID: 4797
		// (get) Token: 0x0600651E RID: 25886 RVA: 0x00224678 File Offset: 0x00222878
		// (set) Token: 0x0600651F RID: 25887 RVA: 0x002246A0 File Offset: 0x002228A0
		public unsafe int BankNumber
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImBank.NativeFieldInfoPtr_BankNumber);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImBank.NativeFieldInfoPtr_BankNumber)) = value;
			}
		}

		// Token: 0x170012BE RID: 4798
		// (get) Token: 0x06006520 RID: 25888 RVA: 0x002246C4 File Offset: 0x002228C4
		// (set) Token: 0x06006521 RID: 25889 RVA: 0x002246F8 File Offset: 0x002228F8
		public unsafe Il2CppReferenceArray<HiPreset> defpresets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImBank.NativeFieldInfoPtr_defpresets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<HiPreset>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImBank.NativeFieldInfoPtr_defpresets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170012BF RID: 4799
		// (get) Token: 0x06006522 RID: 25890 RVA: 0x00224720 File Offset: 0x00222920
		// (set) Token: 0x06006523 RID: 25891 RVA: 0x00224749 File Offset: 0x00222949
		public unsafe string Description
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImBank.NativeFieldInfoPtr_Description);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImBank.NativeFieldInfoPtr_Description), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170012C0 RID: 4800
		// (get) Token: 0x06006524 RID: 25892 RVA: 0x00224770 File Offset: 0x00222970
		// (set) Token: 0x06006525 RID: 25893 RVA: 0x00224798 File Offset: 0x00222998
		public unsafe int PatchCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImBank.NativeFieldInfoPtr_PatchCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImBank.NativeFieldInfoPtr_PatchCount)) = value;
			}
		}

		// Token: 0x040053A3 RID: 21411
		private static readonly IntPtr NativeFieldInfoPtr_BankNumber;

		// Token: 0x040053A4 RID: 21412
		private static readonly IntPtr NativeFieldInfoPtr_defpresets;

		// Token: 0x040053A5 RID: 21413
		private static readonly IntPtr NativeFieldInfoPtr_Description;

		// Token: 0x040053A6 RID: 21414
		private static readonly IntPtr NativeFieldInfoPtr_PatchCount;

		// Token: 0x040053A7 RID: 21415
		private static readonly IntPtr NativeMethodInfoPtr_GetDescription_Public_List_1_String_0;

		// Token: 0x040053A8 RID: 21416
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
