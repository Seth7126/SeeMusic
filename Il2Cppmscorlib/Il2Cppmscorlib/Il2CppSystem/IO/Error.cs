using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.IO
{
	// Token: 0x0200075B RID: 1883
	public static class Error : Object
	{
		// Token: 0x06005C25 RID: 23589 RVA: 0x001F63E8 File Offset: 0x001F45E8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1366412, RefRangeEnd = 1366416, XrefRangeStart = 1366406, XrefRangeEnd = 1366412, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Exception GetStreamIsClosed()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Error.NativeMethodInfoPtr_GetStreamIsClosed_Internal_Static_Exception_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x06005C26 RID: 23590 RVA: 0x001F6430 File Offset: 0x001F4630
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1366416, XrefRangeEnd = 1366422, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Exception GetEndOfFile()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Error.NativeMethodInfoPtr_GetEndOfFile_Internal_Static_Exception_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x06005C27 RID: 23591 RVA: 0x001F6478 File Offset: 0x001F4678
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1366428, RefRangeEnd = 1366429, XrefRangeStart = 1366422, XrefRangeEnd = 1366428, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Exception GetReadNotSupported()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Error.NativeMethodInfoPtr_GetReadNotSupported_Internal_Static_Exception_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x06005C28 RID: 23592 RVA: 0x001F64C0 File Offset: 0x001F46C0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1366435, RefRangeEnd = 1366436, XrefRangeStart = 1366429, XrefRangeEnd = 1366435, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Exception GetWriteNotSupported()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Error.NativeMethodInfoPtr_GetWriteNotSupported_Internal_Static_Exception_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x06005C29 RID: 23593 RVA: 0x001F6508 File Offset: 0x001F4708
		// Note: this type is marked as 'beforefieldinit'.
		static Error()
		{
			Il2CppClassPointerStore<Error>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.IO", "Error");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Error>.NativeClassPtr);
			Error.NativeMethodInfoPtr_GetStreamIsClosed_Internal_Static_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Error>.NativeClassPtr, 100675678);
			Error.NativeMethodInfoPtr_GetEndOfFile_Internal_Static_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Error>.NativeClassPtr, 100675679);
			Error.NativeMethodInfoPtr_GetReadNotSupported_Internal_Static_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Error>.NativeClassPtr, 100675680);
			Error.NativeMethodInfoPtr_GetWriteNotSupported_Internal_Static_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Error>.NativeClassPtr, 100675681);
		}

		// Token: 0x06005C2A RID: 23594 RVA: 0x0000215C File Offset: 0x0000035C
		public Error(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04004CFC RID: 19708
		private static readonly IntPtr NativeMethodInfoPtr_GetStreamIsClosed_Internal_Static_Exception_0;

		// Token: 0x04004CFD RID: 19709
		private static readonly IntPtr NativeMethodInfoPtr_GetEndOfFile_Internal_Static_Exception_0;

		// Token: 0x04004CFE RID: 19710
		private static readonly IntPtr NativeMethodInfoPtr_GetReadNotSupported_Internal_Static_Exception_0;

		// Token: 0x04004CFF RID: 19711
		private static readonly IntPtr NativeMethodInfoPtr_GetWriteNotSupported_Internal_Static_Exception_0;
	}
}
