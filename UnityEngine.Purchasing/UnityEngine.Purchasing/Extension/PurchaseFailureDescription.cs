using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Purchasing.Extension
{
	// Token: 0x02000056 RID: 86
	public class PurchaseFailureDescription : Object
	{
		// Token: 0x060002A0 RID: 672 RVA: 0x0000E504 File Offset: 0x0000C704
		[CallerCount(18)]
		[CachedScanResults(RefRangeStart = 506592, RefRangeEnd = 506610, XrefRangeStart = 506592, XrefRangeEnd = 506610, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PurchaseFailureDescription(string productId, PurchaseFailureReason reason, string message)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PurchaseFailureDescription>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(productId);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref reason;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(message);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PurchaseFailureDescription.NativeMethodInfoPtr__ctor_Public_Void_String_PurchaseFailureReason_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x060002A1 RID: 673 RVA: 0x0000E594 File Offset: 0x0000C794
		// (set) Token: 0x060002A2 RID: 674 RVA: 0x0000E5E0 File Offset: 0x0000C7E0
		public unsafe string productId
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PurchaseFailureDescription.NativeMethodInfoPtr_get_productId_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PurchaseFailureDescription.NativeMethodInfoPtr_set_productId_Private_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x060002A3 RID: 675 RVA: 0x0000E63C File Offset: 0x0000C83C
		// (set) Token: 0x060002A4 RID: 676 RVA: 0x0000E68C File Offset: 0x0000C88C
		public unsafe PurchaseFailureReason reason
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PurchaseFailureDescription.NativeMethodInfoPtr_get_reason_Public_get_PurchaseFailureReason_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 29394, RefRangeEnd = 29396, XrefRangeStart = 29394, XrefRangeEnd = 29396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PurchaseFailureDescription.NativeMethodInfoPtr_set_reason_Private_set_Void_PurchaseFailureReason_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x060002A5 RID: 677 RVA: 0x0000E6E0 File Offset: 0x0000C8E0
		// (set) Token: 0x060002A6 RID: 678 RVA: 0x0000E72C File Offset: 0x0000C92C
		public unsafe string message
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PurchaseFailureDescription.NativeMethodInfoPtr_get_message_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PurchaseFailureDescription.NativeMethodInfoPtr_set_message_Private_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060002A7 RID: 679 RVA: 0x0000E788 File Offset: 0x0000C988
		// Note: this type is marked as 'beforefieldinit'.
		static PurchaseFailureDescription()
		{
			Il2CppClassPointerStore<PurchaseFailureDescription>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.dll", "UnityEngine.Purchasing.Extension", "PurchaseFailureDescription");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PurchaseFailureDescription>.NativeClassPtr);
			PurchaseFailureDescription.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PurchaseFailureDescription>.NativeClassPtr, "<productId>k__BackingField");
			PurchaseFailureDescription.NativeFieldInfoPtr_field_Private_PurchaseFailureReason_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PurchaseFailureDescription>.NativeClassPtr, "<reason>k__BackingField");
			PurchaseFailureDescription.NativeFieldInfoPtr_field_Private_String_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PurchaseFailureDescription>.NativeClassPtr, "<message>k__BackingField");
			PurchaseFailureDescription.NativeMethodInfoPtr__ctor_Public_Void_String_PurchaseFailureReason_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PurchaseFailureDescription>.NativeClassPtr, 100663569);
			PurchaseFailureDescription.NativeMethodInfoPtr_get_productId_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PurchaseFailureDescription>.NativeClassPtr, 100663570);
			PurchaseFailureDescription.NativeMethodInfoPtr_set_productId_Private_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PurchaseFailureDescription>.NativeClassPtr, 100663571);
			PurchaseFailureDescription.NativeMethodInfoPtr_get_reason_Public_get_PurchaseFailureReason_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PurchaseFailureDescription>.NativeClassPtr, 100663572);
			PurchaseFailureDescription.NativeMethodInfoPtr_set_reason_Private_set_Void_PurchaseFailureReason_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PurchaseFailureDescription>.NativeClassPtr, 100663573);
			PurchaseFailureDescription.NativeMethodInfoPtr_get_message_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PurchaseFailureDescription>.NativeClassPtr, 100663574);
			PurchaseFailureDescription.NativeMethodInfoPtr_set_message_Private_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PurchaseFailureDescription>.NativeClassPtr, 100663575);
		}

		// Token: 0x060002A8 RID: 680 RVA: 0x000027B0 File Offset: 0x000009B0
		public PurchaseFailureDescription(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x060002A9 RID: 681 RVA: 0x0000E880 File Offset: 0x0000CA80
		// (set) Token: 0x060002AA RID: 682 RVA: 0x0000E8A9 File Offset: 0x0000CAA9
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PurchaseFailureDescription.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PurchaseFailureDescription.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x060002AB RID: 683 RVA: 0x0000E8D0 File Offset: 0x0000CAD0
		// (set) Token: 0x060002AC RID: 684 RVA: 0x0000E8F8 File Offset: 0x0000CAF8
		public unsafe PurchaseFailureReason field_Private_PurchaseFailureReason_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PurchaseFailureDescription.NativeFieldInfoPtr_field_Private_PurchaseFailureReason_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PurchaseFailureDescription.NativeFieldInfoPtr_field_Private_PurchaseFailureReason_0)) = value;
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x060002AD RID: 685 RVA: 0x0000E91C File Offset: 0x0000CB1C
		// (set) Token: 0x060002AE RID: 686 RVA: 0x0000E945 File Offset: 0x0000CB45
		public unsafe string field_Private_String_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PurchaseFailureDescription.NativeFieldInfoPtr_field_Private_String_1);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PurchaseFailureDescription.NativeFieldInfoPtr_field_Private_String_1), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x040001B2 RID: 434
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x040001B3 RID: 435
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_PurchaseFailureReason_0;

		// Token: 0x040001B4 RID: 436
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_1;

		// Token: 0x040001B5 RID: 437
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_PurchaseFailureReason_String_0;

		// Token: 0x040001B6 RID: 438
		private static readonly IntPtr NativeMethodInfoPtr_get_productId_Public_get_String_0;

		// Token: 0x040001B7 RID: 439
		private static readonly IntPtr NativeMethodInfoPtr_set_productId_Private_set_Void_String_0;

		// Token: 0x040001B8 RID: 440
		private static readonly IntPtr NativeMethodInfoPtr_get_reason_Public_get_PurchaseFailureReason_0;

		// Token: 0x040001B9 RID: 441
		private static readonly IntPtr NativeMethodInfoPtr_set_reason_Private_set_Void_PurchaseFailureReason_0;

		// Token: 0x040001BA RID: 442
		private static readonly IntPtr NativeMethodInfoPtr_get_message_Public_get_String_0;

		// Token: 0x040001BB RID: 443
		private static readonly IntPtr NativeMethodInfoPtr_set_message_Private_set_Void_String_0;
	}
}
