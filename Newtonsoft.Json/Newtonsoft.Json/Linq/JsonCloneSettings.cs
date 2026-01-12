using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Newtonsoft.Json.Linq
{
	// Token: 0x02000114 RID: 276
	public class JsonCloneSettings : Object
	{
		// Token: 0x06000DDE RID: 3550 RVA: 0x0004E754 File Offset: 0x0004C954
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 520118, RefRangeEnd = 520121, XrefRangeStart = 520118, XrefRangeEnd = 520121, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe JsonCloneSettings()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonCloneSettings>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonCloneSettings.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170003B0 RID: 944
		// (get) Token: 0x06000DDF RID: 3551 RVA: 0x0004E7A0 File Offset: 0x0004C9A0
		// (set) Token: 0x06000DE0 RID: 3552 RVA: 0x0004E7F0 File Offset: 0x0004C9F0
		public unsafe bool CopyAnnotations
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 52551, RefRangeEnd = 52559, XrefRangeStart = 52551, XrefRangeEnd = 52559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonCloneSettings.NativeMethodInfoPtr_get_CopyAnnotations_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonCloneSettings.NativeMethodInfoPtr_set_CopyAnnotations_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000DE1 RID: 3553 RVA: 0x0004E844 File Offset: 0x0004CA44
		// Note: this type is marked as 'beforefieldinit'.
		static JsonCloneSettings()
		{
			Il2CppClassPointerStore<JsonCloneSettings>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Linq", "JsonCloneSettings");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonCloneSettings>.NativeClassPtr);
			JsonCloneSettings.NativeFieldInfoPtr_SkipCopyAnnotations = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonCloneSettings>.NativeClassPtr, "SkipCopyAnnotations");
			JsonCloneSettings.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonCloneSettings>.NativeClassPtr, "<CopyAnnotations>k__BackingField");
			JsonCloneSettings.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonCloneSettings>.NativeClassPtr, 100665159);
			JsonCloneSettings.NativeMethodInfoPtr_get_CopyAnnotations_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonCloneSettings>.NativeClassPtr, 100665160);
			JsonCloneSettings.NativeMethodInfoPtr_set_CopyAnnotations_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonCloneSettings>.NativeClassPtr, 100665161);
		}

		// Token: 0x06000DE2 RID: 3554 RVA: 0x00002B3B File Offset: 0x00000D3B
		public JsonCloneSettings(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170003AE RID: 942
		// (get) Token: 0x06000DE3 RID: 3555 RVA: 0x0004E8D8 File Offset: 0x0004CAD8
		// (set) Token: 0x06000DE4 RID: 3556 RVA: 0x0004E903 File Offset: 0x0004CB03
		public unsafe static JsonCloneSettings SkipCopyAnnotations
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(JsonCloneSettings.NativeFieldInfoPtr_SkipCopyAnnotations, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonCloneSettings>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(JsonCloneSettings.NativeFieldInfoPtr_SkipCopyAnnotations, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003AF RID: 943
		// (get) Token: 0x06000DE5 RID: 3557 RVA: 0x0004E918 File Offset: 0x0004CB18
		// (set) Token: 0x06000DE6 RID: 3558 RVA: 0x0004E940 File Offset: 0x0004CB40
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonCloneSettings.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonCloneSettings.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x04000A99 RID: 2713
		private static readonly IntPtr NativeFieldInfoPtr_SkipCopyAnnotations;

		// Token: 0x04000A9A RID: 2714
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x04000A9B RID: 2715
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000A9C RID: 2716
		private static readonly IntPtr NativeMethodInfoPtr_get_CopyAnnotations_Public_get_Boolean_0;

		// Token: 0x04000A9D RID: 2717
		private static readonly IntPtr NativeMethodInfoPtr_set_CopyAnnotations_Public_set_Void_Boolean_0;
	}
}
