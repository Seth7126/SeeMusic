using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Threading
{
	// Token: 0x0200025F RID: 607
	public class ManualResetEventSlim : Object
	{
		// Token: 0x1700055C RID: 1372
		// (get) Token: 0x06001D5B RID: 7515 RVA: 0x000AFAC4 File Offset: 0x000ADCC4
		public unsafe WaitHandle WaitHandle
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1289382, RefRangeEnd = 1289383, XrefRangeStart = 1289378, XrefRangeEnd = 1289382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ManualResetEventSlim.NativeMethodInfoPtr_get_WaitHandle_Public_get_WaitHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<WaitHandle>(intPtr3) : null;
			}
		}

		// Token: 0x1700055D RID: 1373
		// (get) Token: 0x06001D5C RID: 7516 RVA: 0x000AFB1C File Offset: 0x000ADD1C
		// (set) Token: 0x06001D5D RID: 7517 RVA: 0x000AFB6C File Offset: 0x000ADD6C
		public unsafe bool IsSet
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1289387, RefRangeEnd = 1289389, XrefRangeStart = 1289383, XrefRangeEnd = 1289387, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ManualResetEventSlim.NativeMethodInfoPtr_get_IsSet_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1289389, XrefRangeEnd = 1289391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ManualResetEventSlim.NativeMethodInfoPtr_set_IsSet_Private_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700055E RID: 1374
		// (get) Token: 0x06001D5E RID: 7518 RVA: 0x000AFBC0 File Offset: 0x000ADDC0
		// (set) Token: 0x06001D5F RID: 7519 RVA: 0x000AFC10 File Offset: 0x000ADE10
		public unsafe int SpinCount
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1289391, XrefRangeEnd = 1289395, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ManualResetEventSlim.NativeMethodInfoPtr_get_SpinCount_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1289395, XrefRangeEnd = 1289397, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ManualResetEventSlim.NativeMethodInfoPtr_set_SpinCount_Private_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700055F RID: 1375
		// (get) Token: 0x06001D60 RID: 7520 RVA: 0x000AFC64 File Offset: 0x000ADE64
		// (set) Token: 0x06001D61 RID: 7521 RVA: 0x000AFCB4 File Offset: 0x000ADEB4
		public unsafe int Waiters
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1289401, RefRangeEnd = 1289403, XrefRangeStart = 1289397, XrefRangeEnd = 1289401, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ManualResetEventSlim.NativeMethodInfoPtr_get_Waiters_Private_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1289414, RefRangeEnd = 1289416, XrefRangeStart = 1289403, XrefRangeEnd = 1289414, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ManualResetEventSlim.NativeMethodInfoPtr_set_Waiters_Private_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06001D62 RID: 7522 RVA: 0x000AFD08 File Offset: 0x000ADF08
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1289428, RefRangeEnd = 1289430, XrefRangeStart = 1289416, XrefRangeEnd = 1289428, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ManualResetEventSlim()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ManualResetEventSlim>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ManualResetEventSlim.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001D63 RID: 7523 RVA: 0x000AFD54 File Offset: 0x000ADF54
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1289442, RefRangeEnd = 1289444, XrefRangeStart = 1289430, XrefRangeEnd = 1289442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ManualResetEventSlim(bool initialState)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ManualResetEventSlim>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref initialState;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ManualResetEventSlim.NativeMethodInfoPtr__ctor_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001D64 RID: 7524 RVA: 0x000AFDB4 File Offset: 0x000ADFB4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1289464, RefRangeEnd = 1289466, XrefRangeStart = 1289444, XrefRangeEnd = 1289464, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ManualResetEventSlim(bool initialState, int spinCount)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ManualResetEventSlim>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref initialState;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref spinCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ManualResetEventSlim.NativeMethodInfoPtr__ctor_Public_Void_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001D65 RID: 7525 RVA: 0x000AFE24 File Offset: 0x000AE024
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1289473, RefRangeEnd = 1289474, XrefRangeStart = 1289466, XrefRangeEnd = 1289473, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Initialize(bool initialState, int spinCount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref initialState;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref spinCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ManualResetEventSlim.NativeMethodInfoPtr_Initialize_Private_Void_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001D66 RID: 7526 RVA: 0x000AFE8C File Offset: 0x000AE08C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1289474, XrefRangeEnd = 1289481, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EnsureLockObjectCreated()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ManualResetEventSlim.NativeMethodInfoPtr_EnsureLockObjectCreated_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001D67 RID: 7527 RVA: 0x000AFED0 File Offset: 0x000AE0D0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1289514, RefRangeEnd = 1289515, XrefRangeStart = 1289481, XrefRangeEnd = 1289514, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool LazyInitializeEvent()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ManualResetEventSlim.NativeMethodInfoPtr_LazyInitializeEvent_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001D68 RID: 7528 RVA: 0x000AFF20 File Offset: 0x000AE120
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1289516, RefRangeEnd = 1289524, XrefRangeStart = 1289515, XrefRangeEnd = 1289516, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Set()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ManualResetEventSlim.NativeMethodInfoPtr_Set_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001D69 RID: 7529 RVA: 0x000AFF64 File Offset: 0x000AE164
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1289544, RefRangeEnd = 1289545, XrefRangeStart = 1289524, XrefRangeEnd = 1289544, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Set(bool duringCancellation)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref duringCancellation;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ManualResetEventSlim.NativeMethodInfoPtr_Set_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001D6A RID: 7530 RVA: 0x000AFFB8 File Offset: 0x000AE1B8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1289630, RefRangeEnd = 1289633, XrefRangeStart = 1289545, XrefRangeEnd = 1289630, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Wait(int millisecondsTimeout, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref millisecondsTimeout;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ManualResetEventSlim.NativeMethodInfoPtr_Wait_Public_Boolean_Int32_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001D6B RID: 7531 RVA: 0x000B0038 File Offset: 0x000AE238
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1289637, RefRangeEnd = 1289640, XrefRangeStart = 1289633, XrefRangeEnd = 1289637, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ManualResetEventSlim.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001D6C RID: 7532 RVA: 0x000B007C File Offset: 0x000AE27C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1289640, XrefRangeEnd = 1289651, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose(bool disposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ManualResetEventSlim.NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001D6D RID: 7533 RVA: 0x000B00DC File Offset: 0x000AE2DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1289651, XrefRangeEnd = 1289652, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ThrowIfDisposed()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ManualResetEventSlim.NativeMethodInfoPtr_ThrowIfDisposed_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001D6E RID: 7534 RVA: 0x000B0120 File Offset: 0x000AE320
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1289652, XrefRangeEnd = 1289661, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CancellationTokenCallback(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ManualResetEventSlim.NativeMethodInfoPtr_CancellationTokenCallback_Private_Static_Void_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001D6F RID: 7535 RVA: 0x000B016C File Offset: 0x000AE36C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1289674, RefRangeEnd = 1289677, XrefRangeStart = 1289661, XrefRangeEnd = 1289674, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateStateAtomically(int newBits, int updateBitsMask)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref newBits;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref updateBitsMask;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ManualResetEventSlim.NativeMethodInfoPtr_UpdateStateAtomically_Private_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001D70 RID: 7536 RVA: 0x000B01D4 File Offset: 0x000AE3D4
		[CallerCount(0)]
		public unsafe static int ExtractStatePortionAndShiftRight(int state, int mask, int rightBitShiftCount)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref state;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mask;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rightBitShiftCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ManualResetEventSlim.NativeMethodInfoPtr_ExtractStatePortionAndShiftRight_Private_Static_Int32_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001D71 RID: 7537 RVA: 0x000B0250 File Offset: 0x000AE450
		[CallerCount(0)]
		public unsafe static int ExtractStatePortion(int state, int mask)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref state;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mask;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ManualResetEventSlim.NativeMethodInfoPtr_ExtractStatePortion_Private_Static_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001D72 RID: 7538 RVA: 0x000B02B8 File Offset: 0x000AE4B8
		// Note: this type is marked as 'beforefieldinit'.
		static ManualResetEventSlim()
		{
			Il2CppClassPointerStore<ManualResetEventSlim>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading", "ManualResetEventSlim");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ManualResetEventSlim>.NativeClassPtr);
			ManualResetEventSlim.NativeFieldInfoPtr_DEFAULT_SPIN_SP = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ManualResetEventSlim>.NativeClassPtr, "DEFAULT_SPIN_SP");
			ManualResetEventSlim.NativeFieldInfoPtr_m_lock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ManualResetEventSlim>.NativeClassPtr, "m_lock");
			ManualResetEventSlim.NativeFieldInfoPtr_m_eventObj = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ManualResetEventSlim>.NativeClassPtr, "m_eventObj");
			ManualResetEventSlim.NativeFieldInfoPtr_m_combinedState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ManualResetEventSlim>.NativeClassPtr, "m_combinedState");
			ManualResetEventSlim.NativeFieldInfoPtr_SignalledState_BitMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ManualResetEventSlim>.NativeClassPtr, "SignalledState_BitMask");
			ManualResetEventSlim.NativeFieldInfoPtr_SignalledState_ShiftCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ManualResetEventSlim>.NativeClassPtr, "SignalledState_ShiftCount");
			ManualResetEventSlim.NativeFieldInfoPtr_Dispose_BitMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ManualResetEventSlim>.NativeClassPtr, "Dispose_BitMask");
			ManualResetEventSlim.NativeFieldInfoPtr_SpinCountState_BitMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ManualResetEventSlim>.NativeClassPtr, "SpinCountState_BitMask");
			ManualResetEventSlim.NativeFieldInfoPtr_SpinCountState_ShiftCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ManualResetEventSlim>.NativeClassPtr, "SpinCountState_ShiftCount");
			ManualResetEventSlim.NativeFieldInfoPtr_SpinCountState_MaxValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ManualResetEventSlim>.NativeClassPtr, "SpinCountState_MaxValue");
			ManualResetEventSlim.NativeFieldInfoPtr_NumWaitersState_BitMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ManualResetEventSlim>.NativeClassPtr, "NumWaitersState_BitMask");
			ManualResetEventSlim.NativeFieldInfoPtr_NumWaitersState_ShiftCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ManualResetEventSlim>.NativeClassPtr, "NumWaitersState_ShiftCount");
			ManualResetEventSlim.NativeFieldInfoPtr_NumWaitersState_MaxValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ManualResetEventSlim>.NativeClassPtr, "NumWaitersState_MaxValue");
			ManualResetEventSlim.NativeFieldInfoPtr_s_cancellationTokenCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ManualResetEventSlim>.NativeClassPtr, "s_cancellationTokenCallback");
			ManualResetEventSlim.NativeMethodInfoPtr_get_WaitHandle_Public_get_WaitHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ManualResetEventSlim>.NativeClassPtr, 100667835);
			ManualResetEventSlim.NativeMethodInfoPtr_get_IsSet_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ManualResetEventSlim>.NativeClassPtr, 100667836);
			ManualResetEventSlim.NativeMethodInfoPtr_set_IsSet_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ManualResetEventSlim>.NativeClassPtr, 100667837);
			ManualResetEventSlim.NativeMethodInfoPtr_get_SpinCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ManualResetEventSlim>.NativeClassPtr, 100667838);
			ManualResetEventSlim.NativeMethodInfoPtr_set_SpinCount_Private_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ManualResetEventSlim>.NativeClassPtr, 100667839);
			ManualResetEventSlim.NativeMethodInfoPtr_get_Waiters_Private_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ManualResetEventSlim>.NativeClassPtr, 100667840);
			ManualResetEventSlim.NativeMethodInfoPtr_set_Waiters_Private_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ManualResetEventSlim>.NativeClassPtr, 100667841);
			ManualResetEventSlim.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ManualResetEventSlim>.NativeClassPtr, 100667842);
			ManualResetEventSlim.NativeMethodInfoPtr__ctor_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ManualResetEventSlim>.NativeClassPtr, 100667843);
			ManualResetEventSlim.NativeMethodInfoPtr__ctor_Public_Void_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ManualResetEventSlim>.NativeClassPtr, 100667844);
			ManualResetEventSlim.NativeMethodInfoPtr_Initialize_Private_Void_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ManualResetEventSlim>.NativeClassPtr, 100667845);
			ManualResetEventSlim.NativeMethodInfoPtr_EnsureLockObjectCreated_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ManualResetEventSlim>.NativeClassPtr, 100667846);
			ManualResetEventSlim.NativeMethodInfoPtr_LazyInitializeEvent_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ManualResetEventSlim>.NativeClassPtr, 100667847);
			ManualResetEventSlim.NativeMethodInfoPtr_Set_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ManualResetEventSlim>.NativeClassPtr, 100667848);
			ManualResetEventSlim.NativeMethodInfoPtr_Set_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ManualResetEventSlim>.NativeClassPtr, 100667849);
			ManualResetEventSlim.NativeMethodInfoPtr_Wait_Public_Boolean_Int32_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ManualResetEventSlim>.NativeClassPtr, 100667850);
			ManualResetEventSlim.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ManualResetEventSlim>.NativeClassPtr, 100667851);
			ManualResetEventSlim.NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ManualResetEventSlim>.NativeClassPtr, 100667852);
			ManualResetEventSlim.NativeMethodInfoPtr_ThrowIfDisposed_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ManualResetEventSlim>.NativeClassPtr, 100667853);
			ManualResetEventSlim.NativeMethodInfoPtr_CancellationTokenCallback_Private_Static_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ManualResetEventSlim>.NativeClassPtr, 100667854);
			ManualResetEventSlim.NativeMethodInfoPtr_UpdateStateAtomically_Private_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ManualResetEventSlim>.NativeClassPtr, 100667855);
			ManualResetEventSlim.NativeMethodInfoPtr_ExtractStatePortionAndShiftRight_Private_Static_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ManualResetEventSlim>.NativeClassPtr, 100667856);
			ManualResetEventSlim.NativeMethodInfoPtr_ExtractStatePortion_Private_Static_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ManualResetEventSlim>.NativeClassPtr, 100667857);
		}

		// Token: 0x06001D73 RID: 7539 RVA: 0x0000215C File Offset: 0x0000035C
		public ManualResetEventSlim(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700054E RID: 1358
		// (get) Token: 0x06001D74 RID: 7540 RVA: 0x000B05CC File Offset: 0x000AE7CC
		// (set) Token: 0x06001D75 RID: 7541 RVA: 0x000B05EA File Offset: 0x000AE7EA
		public unsafe static int DEFAULT_SPIN_SP
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ManualResetEventSlim.NativeFieldInfoPtr_DEFAULT_SPIN_SP, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ManualResetEventSlim.NativeFieldInfoPtr_DEFAULT_SPIN_SP, (void*)(&value));
			}
		}

		// Token: 0x1700054F RID: 1359
		// (get) Token: 0x06001D76 RID: 7542 RVA: 0x000B05FC File Offset: 0x000AE7FC
		// (set) Token: 0x06001D77 RID: 7543 RVA: 0x000B0630 File Offset: 0x000AE830
		public unsafe Object m_lock
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ManualResetEventSlim.NativeFieldInfoPtr_m_lock);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ManualResetEventSlim.NativeFieldInfoPtr_m_lock), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000550 RID: 1360
		// (get) Token: 0x06001D78 RID: 7544 RVA: 0x000B0658 File Offset: 0x000AE858
		// (set) Token: 0x06001D79 RID: 7545 RVA: 0x000B068C File Offset: 0x000AE88C
		public unsafe ManualResetEvent m_eventObj
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ManualResetEventSlim.NativeFieldInfoPtr_m_eventObj);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ManualResetEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ManualResetEventSlim.NativeFieldInfoPtr_m_eventObj), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000551 RID: 1361
		// (get) Token: 0x06001D7A RID: 7546 RVA: 0x000B06B4 File Offset: 0x000AE8B4
		// (set) Token: 0x06001D7B RID: 7547 RVA: 0x000B06DC File Offset: 0x000AE8DC
		public unsafe int m_combinedState
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ManualResetEventSlim.NativeFieldInfoPtr_m_combinedState);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ManualResetEventSlim.NativeFieldInfoPtr_m_combinedState)) = value;
			}
		}

		// Token: 0x17000552 RID: 1362
		// (get) Token: 0x06001D7C RID: 7548 RVA: 0x000B0700 File Offset: 0x000AE900
		// (set) Token: 0x06001D7D RID: 7549 RVA: 0x000B071E File Offset: 0x000AE91E
		public unsafe static int SignalledState_BitMask
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ManualResetEventSlim.NativeFieldInfoPtr_SignalledState_BitMask, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ManualResetEventSlim.NativeFieldInfoPtr_SignalledState_BitMask, (void*)(&value));
			}
		}

		// Token: 0x17000553 RID: 1363
		// (get) Token: 0x06001D7E RID: 7550 RVA: 0x000B0730 File Offset: 0x000AE930
		// (set) Token: 0x06001D7F RID: 7551 RVA: 0x000B074E File Offset: 0x000AE94E
		public unsafe static int SignalledState_ShiftCount
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ManualResetEventSlim.NativeFieldInfoPtr_SignalledState_ShiftCount, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ManualResetEventSlim.NativeFieldInfoPtr_SignalledState_ShiftCount, (void*)(&value));
			}
		}

		// Token: 0x17000554 RID: 1364
		// (get) Token: 0x06001D80 RID: 7552 RVA: 0x000B0760 File Offset: 0x000AE960
		// (set) Token: 0x06001D81 RID: 7553 RVA: 0x000B077E File Offset: 0x000AE97E
		public unsafe static int Dispose_BitMask
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ManualResetEventSlim.NativeFieldInfoPtr_Dispose_BitMask, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ManualResetEventSlim.NativeFieldInfoPtr_Dispose_BitMask, (void*)(&value));
			}
		}

		// Token: 0x17000555 RID: 1365
		// (get) Token: 0x06001D82 RID: 7554 RVA: 0x000B0790 File Offset: 0x000AE990
		// (set) Token: 0x06001D83 RID: 7555 RVA: 0x000B07AE File Offset: 0x000AE9AE
		public unsafe static int SpinCountState_BitMask
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ManualResetEventSlim.NativeFieldInfoPtr_SpinCountState_BitMask, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ManualResetEventSlim.NativeFieldInfoPtr_SpinCountState_BitMask, (void*)(&value));
			}
		}

		// Token: 0x17000556 RID: 1366
		// (get) Token: 0x06001D84 RID: 7556 RVA: 0x000B07C0 File Offset: 0x000AE9C0
		// (set) Token: 0x06001D85 RID: 7557 RVA: 0x000B07DE File Offset: 0x000AE9DE
		public unsafe static int SpinCountState_ShiftCount
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ManualResetEventSlim.NativeFieldInfoPtr_SpinCountState_ShiftCount, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ManualResetEventSlim.NativeFieldInfoPtr_SpinCountState_ShiftCount, (void*)(&value));
			}
		}

		// Token: 0x17000557 RID: 1367
		// (get) Token: 0x06001D86 RID: 7558 RVA: 0x000B07F0 File Offset: 0x000AE9F0
		// (set) Token: 0x06001D87 RID: 7559 RVA: 0x000B080E File Offset: 0x000AEA0E
		public unsafe static int SpinCountState_MaxValue
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ManualResetEventSlim.NativeFieldInfoPtr_SpinCountState_MaxValue, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ManualResetEventSlim.NativeFieldInfoPtr_SpinCountState_MaxValue, (void*)(&value));
			}
		}

		// Token: 0x17000558 RID: 1368
		// (get) Token: 0x06001D88 RID: 7560 RVA: 0x000B0820 File Offset: 0x000AEA20
		// (set) Token: 0x06001D89 RID: 7561 RVA: 0x000B083E File Offset: 0x000AEA3E
		public unsafe static int NumWaitersState_BitMask
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ManualResetEventSlim.NativeFieldInfoPtr_NumWaitersState_BitMask, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ManualResetEventSlim.NativeFieldInfoPtr_NumWaitersState_BitMask, (void*)(&value));
			}
		}

		// Token: 0x17000559 RID: 1369
		// (get) Token: 0x06001D8A RID: 7562 RVA: 0x000B0850 File Offset: 0x000AEA50
		// (set) Token: 0x06001D8B RID: 7563 RVA: 0x000B086E File Offset: 0x000AEA6E
		public unsafe static int NumWaitersState_ShiftCount
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ManualResetEventSlim.NativeFieldInfoPtr_NumWaitersState_ShiftCount, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ManualResetEventSlim.NativeFieldInfoPtr_NumWaitersState_ShiftCount, (void*)(&value));
			}
		}

		// Token: 0x1700055A RID: 1370
		// (get) Token: 0x06001D8C RID: 7564 RVA: 0x000B0880 File Offset: 0x000AEA80
		// (set) Token: 0x06001D8D RID: 7565 RVA: 0x000B089E File Offset: 0x000AEA9E
		public unsafe static int NumWaitersState_MaxValue
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ManualResetEventSlim.NativeFieldInfoPtr_NumWaitersState_MaxValue, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ManualResetEventSlim.NativeFieldInfoPtr_NumWaitersState_MaxValue, (void*)(&value));
			}
		}

		// Token: 0x1700055B RID: 1371
		// (get) Token: 0x06001D8E RID: 7566 RVA: 0x000B08B0 File Offset: 0x000AEAB0
		// (set) Token: 0x06001D8F RID: 7567 RVA: 0x000B08DB File Offset: 0x000AEADB
		public unsafe static Action<Object> s_cancellationTokenCallback
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ManualResetEventSlim.NativeFieldInfoPtr_s_cancellationTokenCallback, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<Object>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ManualResetEventSlim.NativeFieldInfoPtr_s_cancellationTokenCallback, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001CD0 RID: 7376
		private static readonly IntPtr NativeFieldInfoPtr_DEFAULT_SPIN_SP;

		// Token: 0x04001CD1 RID: 7377
		private static readonly IntPtr NativeFieldInfoPtr_m_lock;

		// Token: 0x04001CD2 RID: 7378
		private static readonly IntPtr NativeFieldInfoPtr_m_eventObj;

		// Token: 0x04001CD3 RID: 7379
		private static readonly IntPtr NativeFieldInfoPtr_m_combinedState;

		// Token: 0x04001CD4 RID: 7380
		private static readonly IntPtr NativeFieldInfoPtr_SignalledState_BitMask;

		// Token: 0x04001CD5 RID: 7381
		private static readonly IntPtr NativeFieldInfoPtr_SignalledState_ShiftCount;

		// Token: 0x04001CD6 RID: 7382
		private static readonly IntPtr NativeFieldInfoPtr_Dispose_BitMask;

		// Token: 0x04001CD7 RID: 7383
		private static readonly IntPtr NativeFieldInfoPtr_SpinCountState_BitMask;

		// Token: 0x04001CD8 RID: 7384
		private static readonly IntPtr NativeFieldInfoPtr_SpinCountState_ShiftCount;

		// Token: 0x04001CD9 RID: 7385
		private static readonly IntPtr NativeFieldInfoPtr_SpinCountState_MaxValue;

		// Token: 0x04001CDA RID: 7386
		private static readonly IntPtr NativeFieldInfoPtr_NumWaitersState_BitMask;

		// Token: 0x04001CDB RID: 7387
		private static readonly IntPtr NativeFieldInfoPtr_NumWaitersState_ShiftCount;

		// Token: 0x04001CDC RID: 7388
		private static readonly IntPtr NativeFieldInfoPtr_NumWaitersState_MaxValue;

		// Token: 0x04001CDD RID: 7389
		private static readonly IntPtr NativeFieldInfoPtr_s_cancellationTokenCallback;

		// Token: 0x04001CDE RID: 7390
		private static readonly IntPtr NativeMethodInfoPtr_get_WaitHandle_Public_get_WaitHandle_0;

		// Token: 0x04001CDF RID: 7391
		private static readonly IntPtr NativeMethodInfoPtr_get_IsSet_Public_get_Boolean_0;

		// Token: 0x04001CE0 RID: 7392
		private static readonly IntPtr NativeMethodInfoPtr_set_IsSet_Private_set_Void_Boolean_0;

		// Token: 0x04001CE1 RID: 7393
		private static readonly IntPtr NativeMethodInfoPtr_get_SpinCount_Public_get_Int32_0;

		// Token: 0x04001CE2 RID: 7394
		private static readonly IntPtr NativeMethodInfoPtr_set_SpinCount_Private_set_Void_Int32_0;

		// Token: 0x04001CE3 RID: 7395
		private static readonly IntPtr NativeMethodInfoPtr_get_Waiters_Private_get_Int32_0;

		// Token: 0x04001CE4 RID: 7396
		private static readonly IntPtr NativeMethodInfoPtr_set_Waiters_Private_set_Void_Int32_0;

		// Token: 0x04001CE5 RID: 7397
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04001CE6 RID: 7398
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Boolean_0;

		// Token: 0x04001CE7 RID: 7399
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Boolean_Int32_0;

		// Token: 0x04001CE8 RID: 7400
		private static readonly IntPtr NativeMethodInfoPtr_Initialize_Private_Void_Boolean_Int32_0;

		// Token: 0x04001CE9 RID: 7401
		private static readonly IntPtr NativeMethodInfoPtr_EnsureLockObjectCreated_Private_Void_0;

		// Token: 0x04001CEA RID: 7402
		private static readonly IntPtr NativeMethodInfoPtr_LazyInitializeEvent_Private_Boolean_0;

		// Token: 0x04001CEB RID: 7403
		private static readonly IntPtr NativeMethodInfoPtr_Set_Public_Void_0;

		// Token: 0x04001CEC RID: 7404
		private static readonly IntPtr NativeMethodInfoPtr_Set_Private_Void_Boolean_0;

		// Token: 0x04001CED RID: 7405
		private static readonly IntPtr NativeMethodInfoPtr_Wait_Public_Boolean_Int32_CancellationToken_0;

		// Token: 0x04001CEE RID: 7406
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x04001CEF RID: 7407
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0;

		// Token: 0x04001CF0 RID: 7408
		private static readonly IntPtr NativeMethodInfoPtr_ThrowIfDisposed_Private_Void_0;

		// Token: 0x04001CF1 RID: 7409
		private static readonly IntPtr NativeMethodInfoPtr_CancellationTokenCallback_Private_Static_Void_Object_0;

		// Token: 0x04001CF2 RID: 7410
		private static readonly IntPtr NativeMethodInfoPtr_UpdateStateAtomically_Private_Void_Int32_Int32_0;

		// Token: 0x04001CF3 RID: 7411
		private static readonly IntPtr NativeMethodInfoPtr_ExtractStatePortionAndShiftRight_Private_Static_Int32_Int32_Int32_Int32_0;

		// Token: 0x04001CF4 RID: 7412
		private static readonly IntPtr NativeMethodInfoPtr_ExtractStatePortion_Private_Static_Int32_Int32_Int32_0;
	}
}
