using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Net
{
	// Token: 0x0200019D RID: 413
	public static class ExceptionHelper : Object
	{
		// Token: 0x1700071D RID: 1821
		// (get) Token: 0x060017DD RID: 6109 RVA: 0x0007B090 File Offset: 0x00079290
		public unsafe static NotImplementedException MethodNotImplementedException
		{
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 591918, RefRangeEnd = 591927, XrefRangeStart = 591911, XrefRangeEnd = 591918, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExceptionHelper.NativeMethodInfoPtr_get_MethodNotImplementedException_Internal_Static_get_NotImplementedException_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<NotImplementedException>(intPtr3) : null;
			}
		}

		// Token: 0x1700071E RID: 1822
		// (get) Token: 0x060017DE RID: 6110 RVA: 0x0007B0D8 File Offset: 0x000792D8
		public unsafe static NotImplementedException PropertyNotImplementedException
		{
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 591934, RefRangeEnd = 591954, XrefRangeStart = 591927, XrefRangeEnd = 591934, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExceptionHelper.NativeMethodInfoPtr_get_PropertyNotImplementedException_Internal_Static_get_NotImplementedException_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<NotImplementedException>(intPtr3) : null;
			}
		}

		// Token: 0x1700071F RID: 1823
		// (get) Token: 0x060017DF RID: 6111 RVA: 0x0007B120 File Offset: 0x00079320
		public unsafe static WebException TimeoutException
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 591954, XrefRangeEnd = 591960, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExceptionHelper.NativeMethodInfoPtr_get_TimeoutException_Internal_Static_get_WebException_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<WebException>(intPtr3) : null;
			}
		}

		// Token: 0x17000720 RID: 1824
		// (get) Token: 0x060017E0 RID: 6112 RVA: 0x0007B168 File Offset: 0x00079368
		public unsafe static NotSupportedException PropertyNotSupportedException
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 591967, RefRangeEnd = 591971, XrefRangeStart = 591960, XrefRangeEnd = 591967, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExceptionHelper.NativeMethodInfoPtr_get_PropertyNotSupportedException_Internal_Static_get_NotSupportedException_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<NotSupportedException>(intPtr3) : null;
			}
		}

		// Token: 0x17000721 RID: 1825
		// (get) Token: 0x060017E1 RID: 6113 RVA: 0x0007B1B0 File Offset: 0x000793B0
		public unsafe static WebException RequestAbortedException
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 591988, RefRangeEnd = 591992, XrefRangeStart = 591971, XrefRangeEnd = 591988, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExceptionHelper.NativeMethodInfoPtr_get_RequestAbortedException_Internal_Static_get_WebException_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<WebException>(intPtr3) : null;
			}
		}

		// Token: 0x060017E2 RID: 6114 RVA: 0x0007B1F8 File Offset: 0x000793F8
		// Note: this type is marked as 'beforefieldinit'.
		static ExceptionHelper()
		{
			Il2CppClassPointerStore<ExceptionHelper>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net", "ExceptionHelper");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExceptionHelper>.NativeClassPtr);
			ExceptionHelper.NativeMethodInfoPtr_get_MethodNotImplementedException_Internal_Static_get_NotImplementedException_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExceptionHelper>.NativeClassPtr, 100666377);
			ExceptionHelper.NativeMethodInfoPtr_get_PropertyNotImplementedException_Internal_Static_get_NotImplementedException_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExceptionHelper>.NativeClassPtr, 100666378);
			ExceptionHelper.NativeMethodInfoPtr_get_TimeoutException_Internal_Static_get_WebException_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExceptionHelper>.NativeClassPtr, 100666379);
			ExceptionHelper.NativeMethodInfoPtr_get_PropertyNotSupportedException_Internal_Static_get_NotSupportedException_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExceptionHelper>.NativeClassPtr, 100666380);
			ExceptionHelper.NativeMethodInfoPtr_get_RequestAbortedException_Internal_Static_get_WebException_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExceptionHelper>.NativeClassPtr, 100666381);
		}

		// Token: 0x060017E3 RID: 6115 RVA: 0x0000257C File Offset: 0x0000077C
		public ExceptionHelper(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040013CD RID: 5069
		private static readonly IntPtr NativeMethodInfoPtr_get_MethodNotImplementedException_Internal_Static_get_NotImplementedException_0;

		// Token: 0x040013CE RID: 5070
		private static readonly IntPtr NativeMethodInfoPtr_get_PropertyNotImplementedException_Internal_Static_get_NotImplementedException_0;

		// Token: 0x040013CF RID: 5071
		private static readonly IntPtr NativeMethodInfoPtr_get_TimeoutException_Internal_Static_get_WebException_0;

		// Token: 0x040013D0 RID: 5072
		private static readonly IntPtr NativeMethodInfoPtr_get_PropertyNotSupportedException_Internal_Static_get_NotSupportedException_0;

		// Token: 0x040013D1 RID: 5073
		private static readonly IntPtr NativeMethodInfoPtr_get_RequestAbortedException_Internal_Static_get_WebException_0;
	}
}
