using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.ComponentModel
{
	// Token: 0x020002C6 RID: 710
	public sealed class ProvidePropertyAttribute : Attribute
	{
		// Token: 0x17000CF9 RID: 3321
		// (get) Token: 0x06002978 RID: 10616 RVA: 0x000CF68C File Offset: 0x000CD88C
		public unsafe string PropertyName
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProvidePropertyAttribute.NativeMethodInfoPtr_get_PropertyName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000CFA RID: 3322
		// (get) Token: 0x06002979 RID: 10617 RVA: 0x000CF6D8 File Offset: 0x000CD8D8
		public unsafe string ReceiverTypeName
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProvidePropertyAttribute.NativeMethodInfoPtr_get_ReceiverTypeName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600297A RID: 10618 RVA: 0x000CF724 File Offset: 0x000CD924
		// Note: this type is marked as 'beforefieldinit'.
		static ProvidePropertyAttribute()
		{
			Il2CppClassPointerStore<ProvidePropertyAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.ComponentModel", "ProvidePropertyAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProvidePropertyAttribute>.NativeClassPtr);
			ProvidePropertyAttribute.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProvidePropertyAttribute>.NativeClassPtr, "<PropertyName>k__BackingField");
			ProvidePropertyAttribute.NativeFieldInfoPtr_field_Private_String_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProvidePropertyAttribute>.NativeClassPtr, "<ReceiverTypeName>k__BackingField");
			ProvidePropertyAttribute.NativeMethodInfoPtr_get_PropertyName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProvidePropertyAttribute>.NativeClassPtr, 100668266);
			ProvidePropertyAttribute.NativeMethodInfoPtr_get_ReceiverTypeName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProvidePropertyAttribute>.NativeClassPtr, 100668267);
		}

		// Token: 0x0600297B RID: 10619 RVA: 0x00003353 File Offset: 0x00001553
		public ProvidePropertyAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000CF7 RID: 3319
		// (get) Token: 0x0600297C RID: 10620 RVA: 0x000CF7A4 File Offset: 0x000CD9A4
		// (set) Token: 0x0600297D RID: 10621 RVA: 0x000CF7CD File Offset: 0x000CD9CD
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProvidePropertyAttribute.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProvidePropertyAttribute.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000CF8 RID: 3320
		// (get) Token: 0x0600297E RID: 10622 RVA: 0x000CF7F4 File Offset: 0x000CD9F4
		// (set) Token: 0x0600297F RID: 10623 RVA: 0x000CF81D File Offset: 0x000CDA1D
		public unsafe string field_Private_String_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProvidePropertyAttribute.NativeFieldInfoPtr_field_Private_String_1);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProvidePropertyAttribute.NativeFieldInfoPtr_field_Private_String_1), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x040020BF RID: 8383
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x040020C0 RID: 8384
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_1;

		// Token: 0x040020C1 RID: 8385
		private static readonly IntPtr NativeMethodInfoPtr_get_PropertyName_Public_get_String_0;

		// Token: 0x040020C2 RID: 8386
		private static readonly IntPtr NativeMethodInfoPtr_get_ReceiverTypeName_Public_get_String_0;
	}
}
