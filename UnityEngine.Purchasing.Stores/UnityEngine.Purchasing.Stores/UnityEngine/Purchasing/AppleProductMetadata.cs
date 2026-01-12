using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine.Purchasing
{
	// Token: 0x02000077 RID: 119
	public class AppleProductMetadata : ProductMetadata
	{
		// Token: 0x0600046D RID: 1133 RVA: 0x000157EC File Offset: 0x000139EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1065929, XrefRangeEnd = 1065933, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AppleProductMetadata(ProductMetadata baseProductMetadata, string isFamilyShareable)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AppleProductMetadata>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(baseProductMetadata);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(isFamilyShareable);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppleProductMetadata.NativeMethodInfoPtr__ctor_Internal_Void_ProductMetadata_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600046E RID: 1134 RVA: 0x00015868 File Offset: 0x00013A68
		// Note: this type is marked as 'beforefieldinit'.
		static AppleProductMetadata()
		{
			Il2CppClassPointerStore<AppleProductMetadata>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "AppleProductMetadata");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AppleProductMetadata>.NativeClassPtr);
			AppleProductMetadata.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppleProductMetadata>.NativeClassPtr, "<isFamilyShareable>k__BackingField");
			AppleProductMetadata.NativeMethodInfoPtr__ctor_Internal_Void_ProductMetadata_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppleProductMetadata>.NativeClassPtr, 100663703);
		}

		// Token: 0x0600046F RID: 1135 RVA: 0x0000F880 File Offset: 0x0000DA80
		public AppleProductMetadata(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x06000470 RID: 1136 RVA: 0x000158C0 File Offset: 0x00013AC0
		// (set) Token: 0x06000471 RID: 1137 RVA: 0x000158E8 File Offset: 0x00013AE8
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppleProductMetadata.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppleProductMetadata.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x04000295 RID: 661
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x04000296 RID: 662
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_ProductMetadata_String_0;
	}
}
