using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Text;

namespace Il2CppSystem.Net
{
	// Token: 0x0200017B RID: 379
	public class ResponseDescription : Object
	{
		// Token: 0x1700065D RID: 1629
		// (get) Token: 0x060015E1 RID: 5601 RVA: 0x000717E0 File Offset: 0x0006F9E0
		public unsafe bool PositiveIntermediate
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResponseDescription.NativeMethodInfoPtr_get_PositiveIntermediate_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700065E RID: 1630
		// (get) Token: 0x060015E2 RID: 5602 RVA: 0x00071830 File Offset: 0x0006FA30
		public unsafe bool PositiveCompletion
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResponseDescription.NativeMethodInfoPtr_get_PositiveCompletion_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700065F RID: 1631
		// (get) Token: 0x060015E3 RID: 5603 RVA: 0x00071880 File Offset: 0x0006FA80
		public unsafe bool TransientFailure
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResponseDescription.NativeMethodInfoPtr_get_TransientFailure_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000660 RID: 1632
		// (get) Token: 0x060015E4 RID: 5604 RVA: 0x000718D0 File Offset: 0x0006FAD0
		public unsafe bool PermanentFailure
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResponseDescription.NativeMethodInfoPtr_get_PermanentFailure_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000661 RID: 1633
		// (get) Token: 0x060015E5 RID: 5605 RVA: 0x00071920 File Offset: 0x0006FB20
		public unsafe bool InvalidStatusCode
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResponseDescription.NativeMethodInfoPtr_get_InvalidStatusCode_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060015E6 RID: 5606 RVA: 0x00071970 File Offset: 0x0006FB70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 589544, XrefRangeEnd = 589551, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ResponseDescription()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ResponseDescription>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResponseDescription.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060015E7 RID: 5607 RVA: 0x000719BC File Offset: 0x0006FBBC
		// Note: this type is marked as 'beforefieldinit'.
		static ResponseDescription()
		{
			Il2CppClassPointerStore<ResponseDescription>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net", "ResponseDescription");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ResponseDescription>.NativeClassPtr);
			ResponseDescription.NativeFieldInfoPtr_Multiline = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResponseDescription>.NativeClassPtr, "Multiline");
			ResponseDescription.NativeFieldInfoPtr_Status = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResponseDescription>.NativeClassPtr, "Status");
			ResponseDescription.NativeFieldInfoPtr_StatusDescription = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResponseDescription>.NativeClassPtr, "StatusDescription");
			ResponseDescription.NativeFieldInfoPtr_StatusBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResponseDescription>.NativeClassPtr, "StatusBuffer");
			ResponseDescription.NativeFieldInfoPtr_StatusCodeString = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResponseDescription>.NativeClassPtr, "StatusCodeString");
			ResponseDescription.NativeMethodInfoPtr_get_PositiveIntermediate_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResponseDescription>.NativeClassPtr, 100666157);
			ResponseDescription.NativeMethodInfoPtr_get_PositiveCompletion_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResponseDescription>.NativeClassPtr, 100666158);
			ResponseDescription.NativeMethodInfoPtr_get_TransientFailure_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResponseDescription>.NativeClassPtr, 100666159);
			ResponseDescription.NativeMethodInfoPtr_get_PermanentFailure_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResponseDescription>.NativeClassPtr, 100666160);
			ResponseDescription.NativeMethodInfoPtr_get_InvalidStatusCode_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResponseDescription>.NativeClassPtr, 100666161);
			ResponseDescription.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResponseDescription>.NativeClassPtr, 100666162);
		}

		// Token: 0x060015E8 RID: 5608 RVA: 0x0000257C File Offset: 0x0000077C
		public ResponseDescription(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000658 RID: 1624
		// (get) Token: 0x060015E9 RID: 5609 RVA: 0x00071AC8 File Offset: 0x0006FCC8
		// (set) Token: 0x060015EA RID: 5610 RVA: 0x00071AF0 File Offset: 0x0006FCF0
		public unsafe bool Multiline
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResponseDescription.NativeFieldInfoPtr_Multiline);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResponseDescription.NativeFieldInfoPtr_Multiline)) = value;
			}
		}

		// Token: 0x17000659 RID: 1625
		// (get) Token: 0x060015EB RID: 5611 RVA: 0x00071B14 File Offset: 0x0006FD14
		// (set) Token: 0x060015EC RID: 5612 RVA: 0x00071B3C File Offset: 0x0006FD3C
		public unsafe int Status
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResponseDescription.NativeFieldInfoPtr_Status);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResponseDescription.NativeFieldInfoPtr_Status)) = value;
			}
		}

		// Token: 0x1700065A RID: 1626
		// (get) Token: 0x060015ED RID: 5613 RVA: 0x00071B60 File Offset: 0x0006FD60
		// (set) Token: 0x060015EE RID: 5614 RVA: 0x00071B89 File Offset: 0x0006FD89
		public unsafe string StatusDescription
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResponseDescription.NativeFieldInfoPtr_StatusDescription);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResponseDescription.NativeFieldInfoPtr_StatusDescription), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700065B RID: 1627
		// (get) Token: 0x060015EF RID: 5615 RVA: 0x00071BB0 File Offset: 0x0006FDB0
		// (set) Token: 0x060015F0 RID: 5616 RVA: 0x00071BE4 File Offset: 0x0006FDE4
		public unsafe StringBuilder StatusBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResponseDescription.NativeFieldInfoPtr_StatusBuffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResponseDescription.NativeFieldInfoPtr_StatusBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700065C RID: 1628
		// (get) Token: 0x060015F1 RID: 5617 RVA: 0x00071C0C File Offset: 0x0006FE0C
		// (set) Token: 0x060015F2 RID: 5618 RVA: 0x00071C35 File Offset: 0x0006FE35
		public unsafe string StatusCodeString
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResponseDescription.NativeFieldInfoPtr_StatusCodeString);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResponseDescription.NativeFieldInfoPtr_StatusCodeString), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x040011FF RID: 4607
		private static readonly IntPtr NativeFieldInfoPtr_Multiline;

		// Token: 0x04001200 RID: 4608
		private static readonly IntPtr NativeFieldInfoPtr_Status;

		// Token: 0x04001201 RID: 4609
		private static readonly IntPtr NativeFieldInfoPtr_StatusDescription;

		// Token: 0x04001202 RID: 4610
		private static readonly IntPtr NativeFieldInfoPtr_StatusBuffer;

		// Token: 0x04001203 RID: 4611
		private static readonly IntPtr NativeFieldInfoPtr_StatusCodeString;

		// Token: 0x04001204 RID: 4612
		private static readonly IntPtr NativeMethodInfoPtr_get_PositiveIntermediate_Internal_get_Boolean_0;

		// Token: 0x04001205 RID: 4613
		private static readonly IntPtr NativeMethodInfoPtr_get_PositiveCompletion_Internal_get_Boolean_0;

		// Token: 0x04001206 RID: 4614
		private static readonly IntPtr NativeMethodInfoPtr_get_TransientFailure_Internal_get_Boolean_0;

		// Token: 0x04001207 RID: 4615
		private static readonly IntPtr NativeMethodInfoPtr_get_PermanentFailure_Internal_get_Boolean_0;

		// Token: 0x04001208 RID: 4616
		private static readonly IntPtr NativeMethodInfoPtr_get_InvalidStatusCode_Internal_get_Boolean_0;

		// Token: 0x04001209 RID: 4617
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
