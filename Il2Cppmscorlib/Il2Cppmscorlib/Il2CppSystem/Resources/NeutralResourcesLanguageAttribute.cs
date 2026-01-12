using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Resources
{
	// Token: 0x020005C7 RID: 1479
	public sealed class NeutralResourcesLanguageAttribute : Attribute
	{
		// Token: 0x0600450B RID: 17675 RVA: 0x00173C8C File Offset: 0x00171E8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1339037, XrefRangeEnd = 1339039, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NeutralResourcesLanguageAttribute(string cultureName)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NeutralResourcesLanguageAttribute>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(cultureName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NeutralResourcesLanguageAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700104F RID: 4175
		// (get) Token: 0x0600450C RID: 17676 RVA: 0x00173CF0 File Offset: 0x00171EF0
		public unsafe string CultureName
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NeutralResourcesLanguageAttribute.NativeMethodInfoPtr_get_CultureName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17001050 RID: 4176
		// (get) Token: 0x0600450D RID: 17677 RVA: 0x00173D3C File Offset: 0x00171F3C
		public unsafe UltimateResourceFallbackLocation Location
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NeutralResourcesLanguageAttribute.NativeMethodInfoPtr_get_Location_Public_get_UltimateResourceFallbackLocation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600450E RID: 17678 RVA: 0x00173D8C File Offset: 0x00171F8C
		// Note: this type is marked as 'beforefieldinit'.
		static NeutralResourcesLanguageAttribute()
		{
			Il2CppClassPointerStore<NeutralResourcesLanguageAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Resources", "NeutralResourcesLanguageAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NeutralResourcesLanguageAttribute>.NativeClassPtr);
			NeutralResourcesLanguageAttribute.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NeutralResourcesLanguageAttribute>.NativeClassPtr, "<CultureName>k__BackingField");
			NeutralResourcesLanguageAttribute.NativeFieldInfoPtr_field_Private_UltimateResourceFallbackLocation_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NeutralResourcesLanguageAttribute>.NativeClassPtr, "<Location>k__BackingField");
			NeutralResourcesLanguageAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NeutralResourcesLanguageAttribute>.NativeClassPtr, 100672416);
			NeutralResourcesLanguageAttribute.NativeMethodInfoPtr_get_CultureName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NeutralResourcesLanguageAttribute>.NativeClassPtr, 100672417);
			NeutralResourcesLanguageAttribute.NativeMethodInfoPtr_get_Location_Public_get_UltimateResourceFallbackLocation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NeutralResourcesLanguageAttribute>.NativeClassPtr, 100672418);
		}

		// Token: 0x0600450F RID: 17679 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public NeutralResourcesLanguageAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700104D RID: 4173
		// (get) Token: 0x06004510 RID: 17680 RVA: 0x00173E20 File Offset: 0x00172020
		// (set) Token: 0x06004511 RID: 17681 RVA: 0x00173E49 File Offset: 0x00172049
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NeutralResourcesLanguageAttribute.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NeutralResourcesLanguageAttribute.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700104E RID: 4174
		// (get) Token: 0x06004512 RID: 17682 RVA: 0x00173E70 File Offset: 0x00172070
		// (set) Token: 0x06004513 RID: 17683 RVA: 0x00173E98 File Offset: 0x00172098
		public unsafe UltimateResourceFallbackLocation field_Private_UltimateResourceFallbackLocation_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NeutralResourcesLanguageAttribute.NativeFieldInfoPtr_field_Private_UltimateResourceFallbackLocation_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NeutralResourcesLanguageAttribute.NativeFieldInfoPtr_field_Private_UltimateResourceFallbackLocation_0)) = value;
			}
		}

		// Token: 0x0400395C RID: 14684
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x0400395D RID: 14685
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_UltimateResourceFallbackLocation_0;

		// Token: 0x0400395E RID: 14686
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x0400395F RID: 14687
		private static readonly IntPtr NativeMethodInfoPtr_get_CultureName_Public_get_String_0;

		// Token: 0x04003960 RID: 14688
		private static readonly IntPtr NativeMethodInfoPtr_get_Location_Public_get_UltimateResourceFallbackLocation_0;
	}
}
