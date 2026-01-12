using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace ForieroEngine.MIDIUnified.Interfaces
{
	// Token: 0x0200011E RID: 286
	public class MidiFaders : Object
	{
		// Token: 0x17000598 RID: 1432
		// (get) Token: 0x0600128F RID: 4751 RVA: 0x00054BEC File Offset: 0x00052DEC
		// (set) Token: 0x06001290 RID: 4752 RVA: 0x00054C38 File Offset: 0x00052E38
		public unsafe virtual string Id
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFaders.NativeMethodInfoPtr_get_Id_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFaders.NativeMethodInfoPtr_set_Id_Private_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06001291 RID: 4753 RVA: 0x00054C94 File Offset: 0x00052E94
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFaders.NativeMethodInfoPtr_SetId_Public_Virtual_Final_New_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000599 RID: 1433
		// (get) Token: 0x06001292 RID: 4754 RVA: 0x00054CF0 File Offset: 0x00052EF0
		public unsafe virtual SortedDictionary<int, IMidiFader> Faders
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFaders.NativeMethodInfoPtr_get_Faders_Public_Virtual_Final_New_get_SortedDictionary_2_Int32_IMidiFader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SortedDictionary<int, IMidiFader>>(intPtr3) : null;
			}
		}

		// Token: 0x06001293 RID: 4755 RVA: 0x00054D48 File Offset: 0x00052F48
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 956837, RefRangeEnd = 956838, XrefRangeStart = 956824, XrefRangeEnd = 956837, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MidiFaders()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiFaders>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFaders.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001294 RID: 4756 RVA: 0x00054D94 File Offset: 0x00052F94
		// Note: this type is marked as 'beforefieldinit'.
		static MidiFaders()
		{
			Il2CppClassPointerStore<MidiFaders>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "ForieroEngine.MIDIUnified.Interfaces", "MidiFaders");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiFaders>.NativeClassPtr);
			MidiFaders.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFaders>.NativeClassPtr, "<Id>k__BackingField");
			MidiFaders.NativeFieldInfoPtr_field_Private_SortedDictionary_2_Int32_IMidiFader_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFaders>.NativeClassPtr, "<Faders>k__BackingField");
			MidiFaders.NativeMethodInfoPtr_get_Id_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFaders>.NativeClassPtr, 100665292);
			MidiFaders.NativeMethodInfoPtr_set_Id_Private_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFaders>.NativeClassPtr, 100665293);
			MidiFaders.NativeMethodInfoPtr_SetId_Public_Virtual_Final_New_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFaders>.NativeClassPtr, 100665294);
			MidiFaders.NativeMethodInfoPtr_get_Faders_Public_Virtual_Final_New_get_SortedDictionary_2_Int32_IMidiFader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFaders>.NativeClassPtr, 100665295);
			MidiFaders.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFaders>.NativeClassPtr, 100665296);
		}

		// Token: 0x06001295 RID: 4757 RVA: 0x000024BB File Offset: 0x000006BB
		public MidiFaders(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000596 RID: 1430
		// (get) Token: 0x06001296 RID: 4758 RVA: 0x00054E50 File Offset: 0x00053050
		// (set) Token: 0x06001297 RID: 4759 RVA: 0x00054E79 File Offset: 0x00053079
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFaders.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFaders.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000597 RID: 1431
		// (get) Token: 0x06001298 RID: 4760 RVA: 0x00054EA0 File Offset: 0x000530A0
		// (set) Token: 0x06001299 RID: 4761 RVA: 0x00054ED4 File Offset: 0x000530D4
		public unsafe SortedDictionary<int, IMidiFader> field_Private_SortedDictionary_2_Int32_IMidiFader_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFaders.NativeFieldInfoPtr_field_Private_SortedDictionary_2_Int32_IMidiFader_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SortedDictionary<int, IMidiFader>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFaders.NativeFieldInfoPtr_field_Private_SortedDictionary_2_Int32_IMidiFader_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000ECC RID: 3788
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x04000ECD RID: 3789
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_SortedDictionary_2_Int32_IMidiFader_0;

		// Token: 0x04000ECE RID: 3790
		private static readonly IntPtr NativeMethodInfoPtr_get_Id_Public_Virtual_Final_New_get_String_0;

		// Token: 0x04000ECF RID: 3791
		private static readonly IntPtr NativeMethodInfoPtr_set_Id_Private_set_Void_String_0;

		// Token: 0x04000ED0 RID: 3792
		private static readonly IntPtr NativeMethodInfoPtr_SetId_Public_Virtual_Final_New_Void_String_0;

		// Token: 0x04000ED1 RID: 3793
		private static readonly IntPtr NativeMethodInfoPtr_get_Faders_Public_Virtual_Final_New_get_SortedDictionary_2_Int32_IMidiFader_0;

		// Token: 0x04000ED2 RID: 3794
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
