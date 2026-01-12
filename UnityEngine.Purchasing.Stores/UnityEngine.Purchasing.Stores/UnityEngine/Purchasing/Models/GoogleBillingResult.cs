using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Purchasing.Models
{
	// Token: 0x020000F2 RID: 242
	public class GoogleBillingResult : Object
	{
		// Token: 0x1700021E RID: 542
		// (get) Token: 0x060008C1 RID: 2241 RVA: 0x000292B8 File Offset: 0x000274B8
		public unsafe virtual GoogleBillingResponseCode responseCode
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleBillingResult.NativeMethodInfoPtr_get_responseCode_Public_Virtual_Final_New_get_GoogleBillingResponseCode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x060008C2 RID: 2242 RVA: 0x00029308 File Offset: 0x00027508
		public unsafe virtual string debugMessage
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleBillingResult.NativeMethodInfoPtr_get_debugMessage_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060008C3 RID: 2243 RVA: 0x00029354 File Offset: 0x00027554
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1070471, RefRangeEnd = 1070479, XrefRangeStart = 1070454, XrefRangeEnd = 1070471, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GoogleBillingResult(AndroidJavaObject billingResult)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GoogleBillingResult>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(billingResult);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleBillingResult.NativeMethodInfoPtr__ctor_Internal_Void_AndroidJavaObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060008C4 RID: 2244 RVA: 0x000293B8 File Offset: 0x000275B8
		// Note: this type is marked as 'beforefieldinit'.
		static GoogleBillingResult()
		{
			Il2CppClassPointerStore<GoogleBillingResult>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing.Models", "GoogleBillingResult");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GoogleBillingResult>.NativeClassPtr);
			GoogleBillingResult.NativeFieldInfoPtr_field_Private_GoogleBillingResponseCode_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GoogleBillingResult>.NativeClassPtr, "<responseCode>k__BackingField");
			GoogleBillingResult.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GoogleBillingResult>.NativeClassPtr, "<debugMessage>k__BackingField");
			GoogleBillingResult.NativeMethodInfoPtr_get_responseCode_Public_Virtual_Final_New_get_GoogleBillingResponseCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleBillingResult>.NativeClassPtr, 100664155);
			GoogleBillingResult.NativeMethodInfoPtr_get_debugMessage_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleBillingResult>.NativeClassPtr, 100664156);
			GoogleBillingResult.NativeMethodInfoPtr__ctor_Internal_Void_AndroidJavaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleBillingResult>.NativeClassPtr, 100664157);
		}

		// Token: 0x060008C5 RID: 2245 RVA: 0x00002510 File Offset: 0x00000710
		public GoogleBillingResult(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x060008C6 RID: 2246 RVA: 0x0002944C File Offset: 0x0002764C
		// (set) Token: 0x060008C7 RID: 2247 RVA: 0x00029474 File Offset: 0x00027674
		public unsafe GoogleBillingResponseCode field_Private_GoogleBillingResponseCode_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleBillingResult.NativeFieldInfoPtr_field_Private_GoogleBillingResponseCode_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleBillingResult.NativeFieldInfoPtr_field_Private_GoogleBillingResponseCode_0)) = value;
			}
		}

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x060008C8 RID: 2248 RVA: 0x00029498 File Offset: 0x00027698
		// (set) Token: 0x060008C9 RID: 2249 RVA: 0x000294C1 File Offset: 0x000276C1
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleBillingResult.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleBillingResult.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x040005A4 RID: 1444
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_GoogleBillingResponseCode_0;

		// Token: 0x040005A5 RID: 1445
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x040005A6 RID: 1446
		private static readonly IntPtr NativeMethodInfoPtr_get_responseCode_Public_Virtual_Final_New_get_GoogleBillingResponseCode_0;

		// Token: 0x040005A7 RID: 1447
		private static readonly IntPtr NativeMethodInfoPtr_get_debugMessage_Public_Virtual_Final_New_get_String_0;

		// Token: 0x040005A8 RID: 1448
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_AndroidJavaObject_0;
	}
}
