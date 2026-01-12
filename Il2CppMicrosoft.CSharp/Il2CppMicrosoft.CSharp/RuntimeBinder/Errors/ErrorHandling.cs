using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Errors
{
	// Token: 0x020000E4 RID: 228
	public static class ErrorHandling : Object
	{
		// Token: 0x06000B1D RID: 2845 RVA: 0x00041BB8 File Offset: 0x0003FDB8
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 976126, RefRangeEnd = 976139, XrefRangeStart = 976085, XrefRangeEnd = 976126, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RuntimeBinderException Error(ErrorCode id, Il2CppReferenceArray<ErrArg> args = null)
		{
			if (args == null)
			{
				args = new Il2CppReferenceArray<ErrArg>(0L);
			}
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ErrorHandling.NativeMethodInfoPtr_Error_Public_Static_RuntimeBinderException_ErrorCode_Il2CppReferenceArray_1_ErrArg_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RuntimeBinderException>(intPtr3) : null;
		}

		// Token: 0x06000B1E RID: 2846 RVA: 0x00041C3E File Offset: 0x0003FE3E
		public static RuntimeBinderException Error(ErrorCode id, params ErrArg[] args)
		{
			return ErrorHandling.Error(id, new Il2CppReferenceArray<ErrArg>(args));
		}

		// Token: 0x06000B1F RID: 2847 RVA: 0x00041C52 File Offset: 0x0003FE52
		// Note: this type is marked as 'beforefieldinit'.
		static ErrorHandling()
		{
			Il2CppClassPointerStore<ErrorHandling>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Errors", "ErrorHandling");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ErrorHandling>.NativeClassPtr);
			ErrorHandling.NativeMethodInfoPtr_Error_Public_Static_RuntimeBinderException_ErrorCode_Il2CppReferenceArray_1_ErrArg_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ErrorHandling>.NativeClassPtr, 100664866);
		}

		// Token: 0x06000B20 RID: 2848 RVA: 0x000020F4 File Offset: 0x000002F4
		public ErrorHandling(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000B75 RID: 2933
		private static readonly IntPtr NativeMethodInfoPtr_Error_Public_Static_RuntimeBinderException_ErrorCode_Il2CppReferenceArray_1_ErrArg_0;
	}
}
