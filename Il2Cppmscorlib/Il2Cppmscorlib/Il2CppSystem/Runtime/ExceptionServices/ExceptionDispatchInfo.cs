using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Runtime.ExceptionServices
{
	// Token: 0x02000559 RID: 1369
	public sealed class ExceptionDispatchInfo : Object
	{
		// Token: 0x060042AB RID: 17067 RVA: 0x001693CC File Offset: 0x001675CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1336030, XrefRangeEnd = 1336049, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExceptionDispatchInfo(Exception exception)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExceptionDispatchInfo>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(exception);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExceptionDispatchInfo.NativeMethodInfoPtr__ctor_Private_Void_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000FD9 RID: 4057
		// (get) Token: 0x060042AC RID: 17068 RVA: 0x00169430 File Offset: 0x00167630
		public unsafe Object BinaryStackTraceArray
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExceptionDispatchInfo.NativeMethodInfoPtr_get_BinaryStackTraceArray_Internal_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x060042AD RID: 17069 RVA: 0x00169488 File Offset: 0x00167688
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 1336067, RefRangeEnd = 1336083, XrefRangeStart = 1336049, XrefRangeEnd = 1336067, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExceptionDispatchInfo Capture(Exception source)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExceptionDispatchInfo.NativeMethodInfoPtr_Capture_Public_Static_ExceptionDispatchInfo_Exception_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExceptionDispatchInfo>(intPtr3) : null;
			}
		}

		// Token: 0x17000FDA RID: 4058
		// (get) Token: 0x060042AE RID: 17070 RVA: 0x001694E8 File Offset: 0x001676E8
		public unsafe Exception SourceException
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExceptionDispatchInfo.NativeMethodInfoPtr_get_SourceException_Public_get_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
			}
		}

		// Token: 0x060042AF RID: 17071 RVA: 0x00169540 File Offset: 0x00167740
		[CallerCount(25)]
		[CachedScanResults(RefRangeStart = 1336087, RefRangeEnd = 1336112, XrefRangeStart = 1336083, XrefRangeEnd = 1336087, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Throw()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExceptionDispatchInfo.NativeMethodInfoPtr_Throw_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060042B0 RID: 17072 RVA: 0x00169584 File Offset: 0x00167784
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 1336115, RefRangeEnd = 1336128, XrefRangeStart = 1336112, XrefRangeEnd = 1336115, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Throw(Exception source)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExceptionDispatchInfo.NativeMethodInfoPtr_Throw_Public_Static_Void_Exception_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060042B1 RID: 17073 RVA: 0x001695D0 File Offset: 0x001677D0
		// Note: this type is marked as 'beforefieldinit'.
		static ExceptionDispatchInfo()
		{
			Il2CppClassPointerStore<ExceptionDispatchInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.ExceptionServices", "ExceptionDispatchInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExceptionDispatchInfo>.NativeClassPtr);
			ExceptionDispatchInfo.NativeFieldInfoPtr_m_Exception = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExceptionDispatchInfo>.NativeClassPtr, "m_Exception");
			ExceptionDispatchInfo.NativeFieldInfoPtr_m_stackTrace = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExceptionDispatchInfo>.NativeClassPtr, "m_stackTrace");
			ExceptionDispatchInfo.NativeMethodInfoPtr__ctor_Private_Void_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExceptionDispatchInfo>.NativeClassPtr, 100672181);
			ExceptionDispatchInfo.NativeMethodInfoPtr_get_BinaryStackTraceArray_Internal_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExceptionDispatchInfo>.NativeClassPtr, 100672182);
			ExceptionDispatchInfo.NativeMethodInfoPtr_Capture_Public_Static_ExceptionDispatchInfo_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExceptionDispatchInfo>.NativeClassPtr, 100672183);
			ExceptionDispatchInfo.NativeMethodInfoPtr_get_SourceException_Public_get_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExceptionDispatchInfo>.NativeClassPtr, 100672184);
			ExceptionDispatchInfo.NativeMethodInfoPtr_Throw_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExceptionDispatchInfo>.NativeClassPtr, 100672185);
			ExceptionDispatchInfo.NativeMethodInfoPtr_Throw_Public_Static_Void_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExceptionDispatchInfo>.NativeClassPtr, 100672186);
		}

		// Token: 0x060042B2 RID: 17074 RVA: 0x0000215C File Offset: 0x0000035C
		public ExceptionDispatchInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000FD7 RID: 4055
		// (get) Token: 0x060042B3 RID: 17075 RVA: 0x001696A0 File Offset: 0x001678A0
		// (set) Token: 0x060042B4 RID: 17076 RVA: 0x001696D4 File Offset: 0x001678D4
		public unsafe Exception m_Exception
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExceptionDispatchInfo.NativeFieldInfoPtr_m_Exception);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExceptionDispatchInfo.NativeFieldInfoPtr_m_Exception), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FD8 RID: 4056
		// (get) Token: 0x060042B5 RID: 17077 RVA: 0x001696FC File Offset: 0x001678FC
		// (set) Token: 0x060042B6 RID: 17078 RVA: 0x00169730 File Offset: 0x00167930
		public unsafe Object m_stackTrace
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExceptionDispatchInfo.NativeFieldInfoPtr_m_stackTrace);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExceptionDispatchInfo.NativeFieldInfoPtr_m_stackTrace), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040037F8 RID: 14328
		private static readonly IntPtr NativeFieldInfoPtr_m_Exception;

		// Token: 0x040037F9 RID: 14329
		private static readonly IntPtr NativeFieldInfoPtr_m_stackTrace;

		// Token: 0x040037FA RID: 14330
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_Exception_0;

		// Token: 0x040037FB RID: 14331
		private static readonly IntPtr NativeMethodInfoPtr_get_BinaryStackTraceArray_Internal_get_Object_0;

		// Token: 0x040037FC RID: 14332
		private static readonly IntPtr NativeMethodInfoPtr_Capture_Public_Static_ExceptionDispatchInfo_Exception_0;

		// Token: 0x040037FD RID: 14333
		private static readonly IntPtr NativeMethodInfoPtr_get_SourceException_Public_get_Exception_0;

		// Token: 0x040037FE RID: 14334
		private static readonly IntPtr NativeMethodInfoPtr_Throw_Public_Void_0;

		// Token: 0x040037FF RID: 14335
		private static readonly IntPtr NativeMethodInfoPtr_Throw_Public_Static_Void_Exception_0;
	}
}
