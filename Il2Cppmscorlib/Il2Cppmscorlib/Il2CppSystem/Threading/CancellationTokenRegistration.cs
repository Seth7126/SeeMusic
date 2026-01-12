using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Threading
{
	// Token: 0x02000264 RID: 612
	public sealed class CancellationTokenRegistration : ValueType
	{
		// Token: 0x06001DA8 RID: 7592 RVA: 0x000B0E3C File Offset: 0x000AF03C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 975535, RefRangeEnd = 975538, XrefRangeStart = 975535, XrefRangeEnd = 975538, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CancellationTokenRegistration(CancellationCallbackInfo callbackInfo, SparselyPopulatedArrayAddInfo<CancellationCallbackInfo> registrationInfo)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CancellationTokenRegistration>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callbackInfo);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(registrationInfo));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CancellationTokenRegistration.NativeMethodInfoPtr__ctor_Internal_Void_CancellationCallbackInfo_SparselyPopulatedArrayAddInfo_1_CancellationCallbackInfo_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000569 RID: 1385
		// (get) Token: 0x06001DA9 RID: 7593 RVA: 0x000B0EC0 File Offset: 0x000AF0C0
		public unsafe CancellationToken Token
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1289776, RefRangeEnd = 1289777, XrefRangeStart = 1289774, XrefRangeEnd = 1289776, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CancellationTokenRegistration.NativeMethodInfoPtr_get_Token_Public_get_CancellationToken_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new CancellationToken(intPtr);
			}
		}

		// Token: 0x06001DAA RID: 7594 RVA: 0x000B0F10 File Offset: 0x000AF110
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1289782, RefRangeEnd = 1289783, XrefRangeStart = 1289777, XrefRangeEnd = 1289782, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Unregister()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CancellationTokenRegistration.NativeMethodInfoPtr_Unregister_Public_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001DAB RID: 7595 RVA: 0x000B0F68 File Offset: 0x000AF168
		[CallerCount(15)]
		[CachedScanResults(RefRangeStart = 1289797, RefRangeEnd = 1289812, XrefRangeStart = 1289783, XrefRangeEnd = 1289797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CancellationTokenRegistration.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001DAC RID: 7596 RVA: 0x000B0FB0 File Offset: 0x000AF1B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1289812, XrefRangeEnd = 1289817, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CancellationTokenRegistration.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001DAD RID: 7597 RVA: 0x000B101C File Offset: 0x000AF21C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1289817, XrefRangeEnd = 1289819, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(CancellationTokenRegistration other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(other));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CancellationTokenRegistration.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_CancellationTokenRegistration_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001DAE RID: 7598 RVA: 0x000B1090 File Offset: 0x000AF290
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1289819, XrefRangeEnd = 1289822, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CancellationTokenRegistration.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001DAF RID: 7599 RVA: 0x000B10E8 File Offset: 0x000AF2E8
		// Note: this type is marked as 'beforefieldinit'.
		static CancellationTokenRegistration()
		{
			Il2CppClassPointerStore<CancellationTokenRegistration>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading", "CancellationTokenRegistration");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CancellationTokenRegistration>.NativeClassPtr);
			CancellationTokenRegistration.NativeFieldInfoPtr_m_callbackInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CancellationTokenRegistration>.NativeClassPtr, "m_callbackInfo");
			CancellationTokenRegistration.NativeFieldInfoPtr_m_registrationInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CancellationTokenRegistration>.NativeClassPtr, "m_registrationInfo");
			CancellationTokenRegistration.NativeMethodInfoPtr__ctor_Internal_Void_CancellationCallbackInfo_SparselyPopulatedArrayAddInfo_1_CancellationCallbackInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CancellationTokenRegistration>.NativeClassPtr, 100667869);
			CancellationTokenRegistration.NativeMethodInfoPtr_get_Token_Public_get_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CancellationTokenRegistration>.NativeClassPtr, 100667870);
			CancellationTokenRegistration.NativeMethodInfoPtr_Unregister_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CancellationTokenRegistration>.NativeClassPtr, 100667871);
			CancellationTokenRegistration.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CancellationTokenRegistration>.NativeClassPtr, 100667872);
			CancellationTokenRegistration.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CancellationTokenRegistration>.NativeClassPtr, 100667873);
			CancellationTokenRegistration.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_CancellationTokenRegistration_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CancellationTokenRegistration>.NativeClassPtr, 100667874);
			CancellationTokenRegistration.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CancellationTokenRegistration>.NativeClassPtr, 100667875);
		}

		// Token: 0x06001DB0 RID: 7600 RVA: 0x00007B0B File Offset: 0x00005D0B
		public CancellationTokenRegistration(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06001DB1 RID: 7601 RVA: 0x000B11CC File Offset: 0x000AF3CC
		public CancellationTokenRegistration()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CancellationTokenRegistration>.NativeClassPtr))
		{
		}

		// Token: 0x17000567 RID: 1383
		// (get) Token: 0x06001DB2 RID: 7602 RVA: 0x000B11E0 File Offset: 0x000AF3E0
		// (set) Token: 0x06001DB3 RID: 7603 RVA: 0x000B1214 File Offset: 0x000AF414
		public unsafe CancellationCallbackInfo m_callbackInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CancellationTokenRegistration.NativeFieldInfoPtr_m_callbackInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CancellationCallbackInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CancellationTokenRegistration.NativeFieldInfoPtr_m_callbackInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000568 RID: 1384
		// (get) Token: 0x06001DB4 RID: 7604 RVA: 0x000B123C File Offset: 0x000AF43C
		// (set) Token: 0x06001DB5 RID: 7605 RVA: 0x000B126E File Offset: 0x000AF46E
		public SparselyPopulatedArrayAddInfo<CancellationCallbackInfo> m_registrationInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CancellationTokenRegistration.NativeFieldInfoPtr_m_registrationInfo);
				return new SparselyPopulatedArrayAddInfo<CancellationCallbackInfo>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<SparselyPopulatedArrayAddInfo<CancellationCallbackInfo>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CancellationTokenRegistration.NativeFieldInfoPtr_m_registrationInfo), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<SparselyPopulatedArrayAddInfo<CancellationCallbackInfo>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x04001D0D RID: 7437
		private static readonly IntPtr NativeFieldInfoPtr_m_callbackInfo;

		// Token: 0x04001D0E RID: 7438
		private static readonly IntPtr NativeFieldInfoPtr_m_registrationInfo;

		// Token: 0x04001D0F RID: 7439
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_CancellationCallbackInfo_SparselyPopulatedArrayAddInfo_1_CancellationCallbackInfo_0;

		// Token: 0x04001D10 RID: 7440
		private static readonly IntPtr NativeMethodInfoPtr_get_Token_Public_get_CancellationToken_0;

		// Token: 0x04001D11 RID: 7441
		private static readonly IntPtr NativeMethodInfoPtr_Unregister_Public_Boolean_0;

		// Token: 0x04001D12 RID: 7442
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x04001D13 RID: 7443
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04001D14 RID: 7444
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_CancellationTokenRegistration_0;

		// Token: 0x04001D15 RID: 7445
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;
	}
}
