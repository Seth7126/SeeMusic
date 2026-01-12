using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.Runtime.ConstrainedExecution;

namespace Il2CppSystem.Runtime.InteropServices
{
	// Token: 0x02000541 RID: 1345
	public class SafeHandle : CriticalFinalizerObject
	{
		// Token: 0x060041CF RID: 16847 RVA: 0x00164BC4 File Offset: 0x00162DC4
		[CallerCount(22)]
		[CachedScanResults(RefRangeStart = 1334272, RefRangeEnd = 1334294, XrefRangeStart = 1334267, XrefRangeEnd = 1334272, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SafeHandle(IntPtr invalidHandleValue, bool ownsHandle)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SafeHandle>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref invalidHandleValue;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ownsHandle;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SafeHandle.NativeMethodInfoPtr__ctor_Protected_Void_IntPtr_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060041D0 RID: 16848 RVA: 0x00164C34 File Offset: 0x00162E34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1334294, XrefRangeEnd = 1334297, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void Finalize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SafeHandle.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060041D1 RID: 16849 RVA: 0x00164C84 File Offset: 0x00162E84
		[CallerCount(0)]
		public unsafe void SetHandle(IntPtr handle)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SafeHandle.NativeMethodInfoPtr_SetHandle_Protected_Void_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060041D2 RID: 16850 RVA: 0x00164CD8 File Offset: 0x00162ED8
		[CallerCount(55)]
		[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IntPtr DangerousGetHandle()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SafeHandle.NativeMethodInfoPtr_DangerousGetHandle_Public_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000FBF RID: 4031
		// (get) Token: 0x060041D3 RID: 16851 RVA: 0x00164D28 File Offset: 0x00162F28
		public unsafe bool IsClosed
		{
			[CallerCount(23)]
			[CachedScanResults(RefRangeStart = 1334297, RefRangeEnd = 1334320, XrefRangeStart = 1334297, XrefRangeEnd = 1334297, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SafeHandle.NativeMethodInfoPtr_get_IsClosed_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000FC0 RID: 4032
		// (get) Token: 0x060041D4 RID: 16852 RVA: 0x00164D78 File Offset: 0x00162F78
		public unsafe virtual bool IsInvalid
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SafeHandle.NativeMethodInfoPtr_get_IsInvalid_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060041D5 RID: 16853 RVA: 0x00164DD4 File Offset: 0x00162FD4
		[CallerCount(40)]
		[CachedScanResults(RefRangeStart = 581746, RefRangeEnd = 581786, XrefRangeStart = 581746, XrefRangeEnd = 581786, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Close()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SafeHandle.NativeMethodInfoPtr_Close_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060041D6 RID: 16854 RVA: 0x00164E18 File Offset: 0x00163018
		[CallerCount(40)]
		[CachedScanResults(RefRangeStart = 581746, RefRangeEnd = 581786, XrefRangeStart = 581746, XrefRangeEnd = 581786, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SafeHandle.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060041D7 RID: 16855 RVA: 0x00164E5C File Offset: 0x0016305C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1334321, RefRangeEnd = 1334322, XrefRangeStart = 1334320, XrefRangeEnd = 1334321, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose(bool disposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SafeHandle.NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060041D8 RID: 16856 RVA: 0x00164EBC File Offset: 0x001630BC
		[CallerCount(0)]
		public unsafe virtual bool ReleaseHandle()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SafeHandle.NativeMethodInfoPtr_ReleaseHandle_Protected_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060041D9 RID: 16857 RVA: 0x00164F18 File Offset: 0x00163118
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1334326, RefRangeEnd = 1334331, XrefRangeStart = 1334322, XrefRangeEnd = 1334326, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetHandleAsInvalid()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SafeHandle.NativeMethodInfoPtr_SetHandleAsInvalid_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060041DA RID: 16858 RVA: 0x00164F5C File Offset: 0x0016315C
		[CallerCount(78)]
		[CachedScanResults(RefRangeStart = 1334334, RefRangeEnd = 1334412, XrefRangeStart = 1334331, XrefRangeEnd = 1334334, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DangerousAddRef(ref bool success)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &success;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SafeHandle.NativeMethodInfoPtr_DangerousAddRef_Public_Void_byref_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060041DB RID: 16859 RVA: 0x00164FB4 File Offset: 0x001631B4
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 1334413, RefRangeEnd = 1334526, XrefRangeStart = 1334412, XrefRangeEnd = 1334413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DangerousRelease()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SafeHandle.NativeMethodInfoPtr_DangerousRelease_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060041DC RID: 16860 RVA: 0x00164FF8 File Offset: 0x001631F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1334526, XrefRangeEnd = 1334537, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InternalDispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SafeHandle.NativeMethodInfoPtr_InternalDispose_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060041DD RID: 16861 RVA: 0x0016503C File Offset: 0x0016323C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1334537, XrefRangeEnd = 1334538, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InternalFinalize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SafeHandle.NativeMethodInfoPtr_InternalFinalize_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060041DE RID: 16862 RVA: 0x00165080 File Offset: 0x00163280
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1334541, RefRangeEnd = 1334546, XrefRangeStart = 1334538, XrefRangeEnd = 1334541, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DangerousReleaseInternal(bool dispose)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref dispose;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SafeHandle.NativeMethodInfoPtr_DangerousReleaseInternal_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060041DF RID: 16863 RVA: 0x001650D4 File Offset: 0x001632D4
		// Note: this type is marked as 'beforefieldinit'.
		static SafeHandle()
		{
			Il2CppClassPointerStore<SafeHandle>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.InteropServices", "SafeHandle");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SafeHandle>.NativeClassPtr);
			SafeHandle.NativeFieldInfoPtr_handle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SafeHandle>.NativeClassPtr, "handle");
			SafeHandle.NativeFieldInfoPtr__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SafeHandle>.NativeClassPtr, "_state");
			SafeHandle.NativeFieldInfoPtr__ownsHandle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SafeHandle>.NativeClassPtr, "_ownsHandle");
			SafeHandle.NativeFieldInfoPtr__fullyInitialized = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SafeHandle>.NativeClassPtr, "_fullyInitialized");
			SafeHandle.NativeFieldInfoPtr_RefCount_Mask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SafeHandle>.NativeClassPtr, "RefCount_Mask");
			SafeHandle.NativeFieldInfoPtr_RefCount_One = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SafeHandle>.NativeClassPtr, "RefCount_One");
			SafeHandle.NativeMethodInfoPtr__ctor_Protected_Void_IntPtr_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SafeHandle>.NativeClassPtr, 100672051);
			SafeHandle.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SafeHandle>.NativeClassPtr, 100672052);
			SafeHandle.NativeMethodInfoPtr_SetHandle_Protected_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SafeHandle>.NativeClassPtr, 100672053);
			SafeHandle.NativeMethodInfoPtr_DangerousGetHandle_Public_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SafeHandle>.NativeClassPtr, 100672054);
			SafeHandle.NativeMethodInfoPtr_get_IsClosed_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SafeHandle>.NativeClassPtr, 100672055);
			SafeHandle.NativeMethodInfoPtr_get_IsInvalid_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SafeHandle>.NativeClassPtr, 100672056);
			SafeHandle.NativeMethodInfoPtr_Close_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SafeHandle>.NativeClassPtr, 100672057);
			SafeHandle.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SafeHandle>.NativeClassPtr, 100672058);
			SafeHandle.NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SafeHandle>.NativeClassPtr, 100672059);
			SafeHandle.NativeMethodInfoPtr_ReleaseHandle_Protected_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SafeHandle>.NativeClassPtr, 100672060);
			SafeHandle.NativeMethodInfoPtr_SetHandleAsInvalid_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SafeHandle>.NativeClassPtr, 100672061);
			SafeHandle.NativeMethodInfoPtr_DangerousAddRef_Public_Void_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SafeHandle>.NativeClassPtr, 100672062);
			SafeHandle.NativeMethodInfoPtr_DangerousRelease_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SafeHandle>.NativeClassPtr, 100672063);
			SafeHandle.NativeMethodInfoPtr_InternalDispose_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SafeHandle>.NativeClassPtr, 100672064);
			SafeHandle.NativeMethodInfoPtr_InternalFinalize_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SafeHandle>.NativeClassPtr, 100672065);
			SafeHandle.NativeMethodInfoPtr_DangerousReleaseInternal_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SafeHandle>.NativeClassPtr, 100672066);
		}

		// Token: 0x060041E0 RID: 16864 RVA: 0x000474DC File Offset: 0x000456DC
		public SafeHandle(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000FB9 RID: 4025
		// (get) Token: 0x060041E1 RID: 16865 RVA: 0x001652BC File Offset: 0x001634BC
		// (set) Token: 0x060041E2 RID: 16866 RVA: 0x001652E4 File Offset: 0x001634E4
		public unsafe IntPtr handle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SafeHandle.NativeFieldInfoPtr_handle);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SafeHandle.NativeFieldInfoPtr_handle)) = value;
			}
		}

		// Token: 0x17000FBA RID: 4026
		// (get) Token: 0x060041E3 RID: 16867 RVA: 0x00165308 File Offset: 0x00163508
		// (set) Token: 0x060041E4 RID: 16868 RVA: 0x00165330 File Offset: 0x00163530
		public unsafe int _state
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SafeHandle.NativeFieldInfoPtr__state);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SafeHandle.NativeFieldInfoPtr__state)) = value;
			}
		}

		// Token: 0x17000FBB RID: 4027
		// (get) Token: 0x060041E5 RID: 16869 RVA: 0x00165354 File Offset: 0x00163554
		// (set) Token: 0x060041E6 RID: 16870 RVA: 0x0016537C File Offset: 0x0016357C
		public unsafe bool _ownsHandle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SafeHandle.NativeFieldInfoPtr__ownsHandle);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SafeHandle.NativeFieldInfoPtr__ownsHandle)) = value;
			}
		}

		// Token: 0x17000FBC RID: 4028
		// (get) Token: 0x060041E7 RID: 16871 RVA: 0x001653A0 File Offset: 0x001635A0
		// (set) Token: 0x060041E8 RID: 16872 RVA: 0x001653C8 File Offset: 0x001635C8
		public unsafe bool _fullyInitialized
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SafeHandle.NativeFieldInfoPtr__fullyInitialized);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SafeHandle.NativeFieldInfoPtr__fullyInitialized)) = value;
			}
		}

		// Token: 0x17000FBD RID: 4029
		// (get) Token: 0x060041E9 RID: 16873 RVA: 0x001653EC File Offset: 0x001635EC
		// (set) Token: 0x060041EA RID: 16874 RVA: 0x0016540A File Offset: 0x0016360A
		public unsafe static int RefCount_Mask
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(SafeHandle.NativeFieldInfoPtr_RefCount_Mask, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SafeHandle.NativeFieldInfoPtr_RefCount_Mask, (void*)(&value));
			}
		}

		// Token: 0x17000FBE RID: 4030
		// (get) Token: 0x060041EB RID: 16875 RVA: 0x0016541C File Offset: 0x0016361C
		// (set) Token: 0x060041EC RID: 16876 RVA: 0x0016543A File Offset: 0x0016363A
		public unsafe static int RefCount_One
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(SafeHandle.NativeFieldInfoPtr_RefCount_One, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SafeHandle.NativeFieldInfoPtr_RefCount_One, (void*)(&value));
			}
		}

		// Token: 0x04003758 RID: 14168
		private static readonly IntPtr NativeFieldInfoPtr_handle;

		// Token: 0x04003759 RID: 14169
		private static readonly IntPtr NativeFieldInfoPtr__state;

		// Token: 0x0400375A RID: 14170
		private static readonly IntPtr NativeFieldInfoPtr__ownsHandle;

		// Token: 0x0400375B RID: 14171
		private static readonly IntPtr NativeFieldInfoPtr__fullyInitialized;

		// Token: 0x0400375C RID: 14172
		private static readonly IntPtr NativeFieldInfoPtr_RefCount_Mask;

		// Token: 0x0400375D RID: 14173
		private static readonly IntPtr NativeFieldInfoPtr_RefCount_One;

		// Token: 0x0400375E RID: 14174
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_IntPtr_Boolean_0;

		// Token: 0x0400375F RID: 14175
		private static readonly IntPtr NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0;

		// Token: 0x04003760 RID: 14176
		private static readonly IntPtr NativeMethodInfoPtr_SetHandle_Protected_Void_IntPtr_0;

		// Token: 0x04003761 RID: 14177
		private static readonly IntPtr NativeMethodInfoPtr_DangerousGetHandle_Public_IntPtr_0;

		// Token: 0x04003762 RID: 14178
		private static readonly IntPtr NativeMethodInfoPtr_get_IsClosed_Public_get_Boolean_0;

		// Token: 0x04003763 RID: 14179
		private static readonly IntPtr NativeMethodInfoPtr_get_IsInvalid_Public_Abstract_Virtual_New_get_Boolean_0;

		// Token: 0x04003764 RID: 14180
		private static readonly IntPtr NativeMethodInfoPtr_Close_Public_Void_0;

		// Token: 0x04003765 RID: 14181
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x04003766 RID: 14182
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0;

		// Token: 0x04003767 RID: 14183
		private static readonly IntPtr NativeMethodInfoPtr_ReleaseHandle_Protected_Abstract_Virtual_New_Boolean_0;

		// Token: 0x04003768 RID: 14184
		private static readonly IntPtr NativeMethodInfoPtr_SetHandleAsInvalid_Public_Void_0;

		// Token: 0x04003769 RID: 14185
		private static readonly IntPtr NativeMethodInfoPtr_DangerousAddRef_Public_Void_byref_Boolean_0;

		// Token: 0x0400376A RID: 14186
		private static readonly IntPtr NativeMethodInfoPtr_DangerousRelease_Public_Void_0;

		// Token: 0x0400376B RID: 14187
		private static readonly IntPtr NativeMethodInfoPtr_InternalDispose_Private_Void_0;

		// Token: 0x0400376C RID: 14188
		private static readonly IntPtr NativeMethodInfoPtr_InternalFinalize_Private_Void_0;

		// Token: 0x0400376D RID: 14189
		private static readonly IntPtr NativeMethodInfoPtr_DangerousReleaseInternal_Private_Void_Boolean_0;
	}
}
