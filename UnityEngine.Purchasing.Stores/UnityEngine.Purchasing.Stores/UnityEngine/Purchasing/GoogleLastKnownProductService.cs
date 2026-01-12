using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Purchasing
{
	// Token: 0x02000014 RID: 20
	public class GoogleLastKnownProductService : Object
	{
		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000081 RID: 129 RVA: 0x0000408C File Offset: 0x0000228C
		// (set) Token: 0x06000082 RID: 130 RVA: 0x000040D8 File Offset: 0x000022D8
		public unsafe virtual string LastKnownOldProductId
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleLastKnownProductService.NativeMethodInfoPtr_get_LastKnownOldProductId_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleLastKnownProductService.NativeMethodInfoPtr_set_LastKnownOldProductId_Public_Virtual_Final_New_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000083 RID: 131 RVA: 0x00004134 File Offset: 0x00002334
		// (set) Token: 0x06000084 RID: 132 RVA: 0x00004180 File Offset: 0x00002380
		public unsafe virtual string LastKnownProductId
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleLastKnownProductService.NativeMethodInfoPtr_get_LastKnownProductId_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleLastKnownProductService.NativeMethodInfoPtr_set_LastKnownProductId_Public_Virtual_Final_New_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000085 RID: 133 RVA: 0x000041DC File Offset: 0x000023DC
		// (set) Token: 0x06000086 RID: 134 RVA: 0x00004228 File Offset: 0x00002428
		public unsafe virtual Nullable<GooglePlayProrationMode> LastKnownProrationMode
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleLastKnownProductService.NativeMethodInfoPtr_get_LastKnownProrationMode_Public_Virtual_Final_New_get_Nullable_1_GooglePlayProrationMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<GooglePlayProrationMode>(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 172953, RefRangeEnd = 172954, XrefRangeStart = 172953, XrefRangeEnd = 172954, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleLastKnownProductService.NativeMethodInfoPtr_set_LastKnownProrationMode_Public_Virtual_Final_New_set_Void_Nullable_1_GooglePlayProrationMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000087 RID: 135 RVA: 0x00004288 File Offset: 0x00002488
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1062046, XrefRangeEnd = 1062050, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GoogleLastKnownProductService()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GoogleLastKnownProductService>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleLastKnownProductService.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000088 RID: 136 RVA: 0x000042D4 File Offset: 0x000024D4
		// Note: this type is marked as 'beforefieldinit'.
		static GoogleLastKnownProductService()
		{
			Il2CppClassPointerStore<GoogleLastKnownProductService>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "GoogleLastKnownProductService");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GoogleLastKnownProductService>.NativeClassPtr);
			GoogleLastKnownProductService.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GoogleLastKnownProductService>.NativeClassPtr, "<LastKnownOldProductId>k__BackingField");
			GoogleLastKnownProductService.NativeFieldInfoPtr_field_Private_String_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GoogleLastKnownProductService>.NativeClassPtr, "<LastKnownProductId>k__BackingField");
			GoogleLastKnownProductService.NativeFieldInfoPtr_field_Private_Nullable_1_GooglePlayProrationMode_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GoogleLastKnownProductService>.NativeClassPtr, "<LastKnownProrationMode>k__BackingField");
			GoogleLastKnownProductService.NativeMethodInfoPtr_get_LastKnownOldProductId_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleLastKnownProductService>.NativeClassPtr, 100663338);
			GoogleLastKnownProductService.NativeMethodInfoPtr_set_LastKnownOldProductId_Public_Virtual_Final_New_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleLastKnownProductService>.NativeClassPtr, 100663339);
			GoogleLastKnownProductService.NativeMethodInfoPtr_get_LastKnownProductId_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleLastKnownProductService>.NativeClassPtr, 100663340);
			GoogleLastKnownProductService.NativeMethodInfoPtr_set_LastKnownProductId_Public_Virtual_Final_New_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleLastKnownProductService>.NativeClassPtr, 100663341);
			GoogleLastKnownProductService.NativeMethodInfoPtr_get_LastKnownProrationMode_Public_Virtual_Final_New_get_Nullable_1_GooglePlayProrationMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleLastKnownProductService>.NativeClassPtr, 100663342);
			GoogleLastKnownProductService.NativeMethodInfoPtr_set_LastKnownProrationMode_Public_Virtual_Final_New_set_Void_Nullable_1_GooglePlayProrationMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleLastKnownProductService>.NativeClassPtr, 100663343);
			GoogleLastKnownProductService.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleLastKnownProductService>.NativeClassPtr, 100663344);
		}

		// Token: 0x06000089 RID: 137 RVA: 0x00002510 File Offset: 0x00000710
		public GoogleLastKnownProductService(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600008A RID: 138 RVA: 0x000043CC File Offset: 0x000025CC
		// (set) Token: 0x0600008B RID: 139 RVA: 0x000043F5 File Offset: 0x000025F5
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleLastKnownProductService.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleLastKnownProductService.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600008C RID: 140 RVA: 0x0000441C File Offset: 0x0000261C
		// (set) Token: 0x0600008D RID: 141 RVA: 0x00004445 File Offset: 0x00002645
		public unsafe string field_Private_String_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleLastKnownProductService.NativeFieldInfoPtr_field_Private_String_1);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleLastKnownProductService.NativeFieldInfoPtr_field_Private_String_1), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600008E RID: 142 RVA: 0x0000446C File Offset: 0x0000266C
		// (set) Token: 0x0600008F RID: 143 RVA: 0x000044A0 File Offset: 0x000026A0
		public unsafe Nullable<GooglePlayProrationMode> field_Private_Nullable_1_GooglePlayProrationMode_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleLastKnownProductService.NativeFieldInfoPtr_field_Private_Nullable_1_GooglePlayProrationMode_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Nullable<GooglePlayProrationMode>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleLastKnownProductService.NativeFieldInfoPtr_field_Private_Nullable_1_GooglePlayProrationMode_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000042 RID: 66
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x04000043 RID: 67
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_1;

		// Token: 0x04000044 RID: 68
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Nullable_1_GooglePlayProrationMode_0;

		// Token: 0x04000045 RID: 69
		private static readonly IntPtr NativeMethodInfoPtr_get_LastKnownOldProductId_Public_Virtual_Final_New_get_String_0;

		// Token: 0x04000046 RID: 70
		private static readonly IntPtr NativeMethodInfoPtr_set_LastKnownOldProductId_Public_Virtual_Final_New_set_Void_String_0;

		// Token: 0x04000047 RID: 71
		private static readonly IntPtr NativeMethodInfoPtr_get_LastKnownProductId_Public_Virtual_Final_New_get_String_0;

		// Token: 0x04000048 RID: 72
		private static readonly IntPtr NativeMethodInfoPtr_set_LastKnownProductId_Public_Virtual_Final_New_set_Void_String_0;

		// Token: 0x04000049 RID: 73
		private static readonly IntPtr NativeMethodInfoPtr_get_LastKnownProrationMode_Public_Virtual_Final_New_get_Nullable_1_GooglePlayProrationMode_0;

		// Token: 0x0400004A RID: 74
		private static readonly IntPtr NativeMethodInfoPtr_set_LastKnownProrationMode_Public_Virtual_Final_New_set_Void_Nullable_1_GooglePlayProrationMode_0;

		// Token: 0x0400004B RID: 75
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
