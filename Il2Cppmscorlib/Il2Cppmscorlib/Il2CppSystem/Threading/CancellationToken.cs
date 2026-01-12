using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Threading
{
	// Token: 0x0200025B RID: 603
	public sealed class CancellationToken : ValueType
	{
		// Token: 0x17000549 RID: 1353
		// (get) Token: 0x06001D32 RID: 7474 RVA: 0x000AEC78 File Offset: 0x000ACE78
		public unsafe static CancellationToken None
		{
			[CallerCount(113)]
			[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CancellationToken.NativeMethodInfoPtr_get_None_Public_Static_get_CancellationToken_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new CancellationToken(intPtr);
			}
		}

		// Token: 0x1700054A RID: 1354
		// (get) Token: 0x06001D33 RID: 7475 RVA: 0x000AECB4 File Offset: 0x000ACEB4
		public unsafe bool IsCancellationRequested
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 1289170, RefRangeEnd = 1289225, XrefRangeStart = 1289170, XrefRangeEnd = 1289170, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CancellationToken.NativeMethodInfoPtr_get_IsCancellationRequested_Public_get_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700054B RID: 1355
		// (get) Token: 0x06001D34 RID: 7476 RVA: 0x000AED0C File Offset: 0x000ACF0C
		public unsafe bool CanBeCanceled
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 683308, RefRangeEnd = 683324, XrefRangeStart = 683308, XrefRangeEnd = 683324, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CancellationToken.NativeMethodInfoPtr_get_CanBeCanceled_Public_get_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001D35 RID: 7477 RVA: 0x000AED64 File Offset: 0x000ACF64
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 71319, RefRangeEnd = 71322, XrefRangeStart = 71319, XrefRangeEnd = 71322, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CancellationToken(CancellationTokenSource source)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CancellationToken.NativeMethodInfoPtr__ctor_Internal_Void_CancellationTokenSource_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001D36 RID: 7478 RVA: 0x000AEDCC File Offset: 0x000ACFCC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1289234, RefRangeEnd = 1289236, XrefRangeStart = 1289225, XrefRangeEnd = 1289234, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CancellationToken(bool canceled)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref canceled;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CancellationToken.NativeMethodInfoPtr__ctor_Public_Void_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001D37 RID: 7479 RVA: 0x000AEE30 File Offset: 0x000AD030
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1289242, RefRangeEnd = 1289243, XrefRangeStart = 1289236, XrefRangeEnd = 1289242, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CancellationTokenRegistration Register(Action callback)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CancellationToken.NativeMethodInfoPtr_Register_Public_CancellationTokenRegistration_Action_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new CancellationTokenRegistration(intPtr);
			}
		}

		// Token: 0x06001D38 RID: 7480 RVA: 0x000AEE98 File Offset: 0x000AD098
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1289247, RefRangeEnd = 1289250, XrefRangeStart = 1289243, XrefRangeEnd = 1289247, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CancellationTokenRegistration Register(Action<Object> callback, Object state)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CancellationToken.NativeMethodInfoPtr_Register_Public_CancellationTokenRegistration_Action_1_Object_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new CancellationTokenRegistration(intPtr);
		}

		// Token: 0x06001D39 RID: 7481 RVA: 0x000AEF18 File Offset: 0x000AD118
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1289254, RefRangeEnd = 1289255, XrefRangeStart = 1289250, XrefRangeEnd = 1289254, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CancellationTokenRegistration Register(Action<Object> callback, Object state, bool useSynchronizationContext)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref useSynchronizationContext;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CancellationToken.NativeMethodInfoPtr_Register_Public_CancellationTokenRegistration_Action_1_Object_Object_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new CancellationTokenRegistration(intPtr);
		}

		// Token: 0x06001D3A RID: 7482 RVA: 0x000AEFAC File Offset: 0x000AD1AC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1289259, RefRangeEnd = 1289263, XrefRangeStart = 1289255, XrefRangeEnd = 1289259, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CancellationTokenRegistration InternalRegisterWithoutEC(Action<Object> callback, Object state)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CancellationToken.NativeMethodInfoPtr_InternalRegisterWithoutEC_Internal_CancellationTokenRegistration_Action_1_Object_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new CancellationTokenRegistration(intPtr);
		}

		// Token: 0x06001D3B RID: 7483 RVA: 0x000AF02C File Offset: 0x000AD22C
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1289271, RefRangeEnd = 1289278, XrefRangeStart = 1289263, XrefRangeEnd = 1289271, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CancellationTokenRegistration Register(Action<Object> callback, Object state, bool useSynchronizationContext, bool useExecutionContext)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref useSynchronizationContext;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref useExecutionContext;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CancellationToken.NativeMethodInfoPtr_Register_Public_CancellationTokenRegistration_Action_1_Object_Object_Boolean_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new CancellationTokenRegistration(intPtr);
		}

		// Token: 0x06001D3C RID: 7484 RVA: 0x000AF0D4 File Offset: 0x000AD2D4
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 1135403, RefRangeEnd = 1135417, XrefRangeStart = 1135403, XrefRangeEnd = 1135417, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(CancellationToken other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(other));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CancellationToken.NativeMethodInfoPtr_Equals_Public_Boolean_CancellationToken_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001D3D RID: 7485 RVA: 0x000AF148 File Offset: 0x000AD348
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1289278, XrefRangeEnd = 1289283, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CancellationToken.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001D3E RID: 7486 RVA: 0x000AF1B4 File Offset: 0x000AD3B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1289283, XrefRangeEnd = 1289288, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CancellationToken.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001D3F RID: 7487 RVA: 0x000AF20C File Offset: 0x000AD40C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1289291, RefRangeEnd = 1289292, XrefRangeStart = 1289288, XrefRangeEnd = 1289291, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator ==(CancellationToken left, CancellationToken right)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(left));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(right));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CancellationToken.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_CancellationToken_CancellationToken_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001D40 RID: 7488 RVA: 0x000AF288 File Offset: 0x000AD488
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1289295, RefRangeEnd = 1289298, XrefRangeStart = 1289292, XrefRangeEnd = 1289295, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator !=(CancellationToken left, CancellationToken right)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(left));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(right));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CancellationToken.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_CancellationToken_CancellationToken_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001D41 RID: 7489 RVA: 0x000AF304 File Offset: 0x000AD504
		[CallerCount(32)]
		[CachedScanResults(RefRangeStart = 1289302, RefRangeEnd = 1289334, XrefRangeStart = 1289298, XrefRangeEnd = 1289302, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ThrowIfCancellationRequested()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CancellationToken.NativeMethodInfoPtr_ThrowIfCancellationRequested_Public_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001D42 RID: 7490 RVA: 0x000AF34C File Offset: 0x000AD54C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1289334, XrefRangeEnd = 1289356, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ThrowOperationCanceledException()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CancellationToken.NativeMethodInfoPtr_ThrowOperationCanceledException_Private_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001D43 RID: 7491 RVA: 0x000AF394 File Offset: 0x000AD594
		// Note: this type is marked as 'beforefieldinit'.
		static CancellationToken()
		{
			Il2CppClassPointerStore<CancellationToken>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading", "CancellationToken");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr);
			CancellationToken.NativeFieldInfoPtr__source = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, "_source");
			CancellationToken.NativeFieldInfoPtr_s_actionToActionObjShunt = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, "s_actionToActionObjShunt");
			CancellationToken.NativeMethodInfoPtr_get_None_Public_Static_get_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, 100667809);
			CancellationToken.NativeMethodInfoPtr_get_IsCancellationRequested_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, 100667810);
			CancellationToken.NativeMethodInfoPtr_get_CanBeCanceled_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, 100667811);
			CancellationToken.NativeMethodInfoPtr__ctor_Internal_Void_CancellationTokenSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, 100667812);
			CancellationToken.NativeMethodInfoPtr__ctor_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, 100667813);
			CancellationToken.NativeMethodInfoPtr_Register_Public_CancellationTokenRegistration_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, 100667814);
			CancellationToken.NativeMethodInfoPtr_Register_Public_CancellationTokenRegistration_Action_1_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, 100667815);
			CancellationToken.NativeMethodInfoPtr_Register_Public_CancellationTokenRegistration_Action_1_Object_Object_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, 100667816);
			CancellationToken.NativeMethodInfoPtr_InternalRegisterWithoutEC_Internal_CancellationTokenRegistration_Action_1_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, 100667817);
			CancellationToken.NativeMethodInfoPtr_Register_Public_CancellationTokenRegistration_Action_1_Object_Object_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, 100667818);
			CancellationToken.NativeMethodInfoPtr_Equals_Public_Boolean_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, 100667819);
			CancellationToken.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, 100667820);
			CancellationToken.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, 100667821);
			CancellationToken.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_CancellationToken_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, 100667822);
			CancellationToken.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_CancellationToken_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, 100667823);
			CancellationToken.NativeMethodInfoPtr_ThrowIfCancellationRequested_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, 100667824);
			CancellationToken.NativeMethodInfoPtr_ThrowOperationCanceledException_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, 100667825);
		}

		// Token: 0x06001D44 RID: 7492 RVA: 0x00007B0B File Offset: 0x00005D0B
		public CancellationToken(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06001D45 RID: 7493 RVA: 0x000AF540 File Offset: 0x000AD740
		public CancellationToken()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr))
		{
		}

		// Token: 0x17000547 RID: 1351
		// (get) Token: 0x06001D46 RID: 7494 RVA: 0x000AF554 File Offset: 0x000AD754
		// (set) Token: 0x06001D47 RID: 7495 RVA: 0x000AF588 File Offset: 0x000AD788
		public unsafe CancellationTokenSource _source
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CancellationToken.NativeFieldInfoPtr__source);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CancellationTokenSource>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CancellationToken.NativeFieldInfoPtr__source), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000548 RID: 1352
		// (get) Token: 0x06001D48 RID: 7496 RVA: 0x000AF5B0 File Offset: 0x000AD7B0
		// (set) Token: 0x06001D49 RID: 7497 RVA: 0x000AF5DB File Offset: 0x000AD7DB
		public unsafe static Action<Object> s_actionToActionObjShunt
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CancellationToken.NativeFieldInfoPtr_s_actionToActionObjShunt, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<Object>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CancellationToken.NativeFieldInfoPtr_s_actionToActionObjShunt, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001CB5 RID: 7349
		private static readonly IntPtr NativeFieldInfoPtr__source;

		// Token: 0x04001CB6 RID: 7350
		private static readonly IntPtr NativeFieldInfoPtr_s_actionToActionObjShunt;

		// Token: 0x04001CB7 RID: 7351
		private static readonly IntPtr NativeMethodInfoPtr_get_None_Public_Static_get_CancellationToken_0;

		// Token: 0x04001CB8 RID: 7352
		private static readonly IntPtr NativeMethodInfoPtr_get_IsCancellationRequested_Public_get_Boolean_0;

		// Token: 0x04001CB9 RID: 7353
		private static readonly IntPtr NativeMethodInfoPtr_get_CanBeCanceled_Public_get_Boolean_0;

		// Token: 0x04001CBA RID: 7354
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_CancellationTokenSource_0;

		// Token: 0x04001CBB RID: 7355
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Boolean_0;

		// Token: 0x04001CBC RID: 7356
		private static readonly IntPtr NativeMethodInfoPtr_Register_Public_CancellationTokenRegistration_Action_0;

		// Token: 0x04001CBD RID: 7357
		private static readonly IntPtr NativeMethodInfoPtr_Register_Public_CancellationTokenRegistration_Action_1_Object_Object_0;

		// Token: 0x04001CBE RID: 7358
		private static readonly IntPtr NativeMethodInfoPtr_Register_Public_CancellationTokenRegistration_Action_1_Object_Object_Boolean_0;

		// Token: 0x04001CBF RID: 7359
		private static readonly IntPtr NativeMethodInfoPtr_InternalRegisterWithoutEC_Internal_CancellationTokenRegistration_Action_1_Object_Object_0;

		// Token: 0x04001CC0 RID: 7360
		private static readonly IntPtr NativeMethodInfoPtr_Register_Public_CancellationTokenRegistration_Action_1_Object_Object_Boolean_Boolean_0;

		// Token: 0x04001CC1 RID: 7361
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Boolean_CancellationToken_0;

		// Token: 0x04001CC2 RID: 7362
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04001CC3 RID: 7363
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04001CC4 RID: 7364
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_CancellationToken_CancellationToken_0;

		// Token: 0x04001CC5 RID: 7365
		private static readonly IntPtr NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_CancellationToken_CancellationToken_0;

		// Token: 0x04001CC6 RID: 7366
		private static readonly IntPtr NativeMethodInfoPtr_ThrowIfCancellationRequested_Public_Void_0;

		// Token: 0x04001CC7 RID: 7367
		private static readonly IntPtr NativeMethodInfoPtr_ThrowOperationCanceledException_Private_Void_0;

		// Token: 0x0200025C RID: 604
		[ObfuscatedName("System.Threading.CancellationToken/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObUnique : Object
		{
			// Token: 0x06001D4A RID: 7498 RVA: 0x000AF5F0 File Offset: 0x000AD7F0
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CancellationToken.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CancellationToken.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001D4B RID: 7499 RVA: 0x000AF63C File Offset: 0x000AD83C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1289166, XrefRangeEnd = 1289170, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __cctor_b__26_0(Object obj)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CancellationToken.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__26_0_Internal_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06001D4C RID: 7500 RVA: 0x000AF698 File Offset: 0x000AD898
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObUnique()
			{
				Il2CppClassPointerStore<CancellationToken.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CancellationToken.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr);
				CancellationToken.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CancellationToken.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, "<>9");
				CancellationToken.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CancellationToken.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100667828);
				CancellationToken.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__26_0_Internal_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CancellationToken.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100667829);
			}

			// Token: 0x06001D4D RID: 7501 RVA: 0x0000215C File Offset: 0x0000035C
			public ObjectCompilerGeneratedNPrivateSealedObUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700054C RID: 1356
			// (get) Token: 0x06001D4E RID: 7502 RVA: 0x000AF700 File Offset: 0x000AD900
			// (set) Token: 0x06001D4F RID: 7503 RVA: 0x000AF72B File Offset: 0x000AD92B
			public unsafe static CancellationToken.ObjectCompilerGeneratedNPrivateSealedObUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(CancellationToken.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CancellationToken.ObjectCompilerGeneratedNPrivateSealedObUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(CancellationToken.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001CC8 RID: 7368
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04001CC9 RID: 7369
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04001CCA RID: 7370
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__26_0_Internal_Void_Object_0;
		}
	}
}
