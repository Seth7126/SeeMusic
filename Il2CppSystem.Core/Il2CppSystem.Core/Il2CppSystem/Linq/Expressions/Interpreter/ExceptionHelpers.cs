using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.Linq.Expressions.Interpreter
{
	// Token: 0x020002FA RID: 762
	public static class ExceptionHelpers : Object
	{
		// Token: 0x060018E6 RID: 6374 RVA: 0x0008B34C File Offset: 0x0008954C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 871221, XrefRangeEnd = 871223, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void UnwrapAndRethrow(TargetInvocationException exception)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(exception);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExceptionHelpers.NativeMethodInfoPtr_UnwrapAndRethrow_Public_Static_Void_TargetInvocationException_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060018E7 RID: 6375 RVA: 0x0008B396 File Offset: 0x00089596
		// Note: this type is marked as 'beforefieldinit'.
		static ExceptionHelpers()
		{
			Il2CppClassPointerStore<ExceptionHelpers>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions.Interpreter", "ExceptionHelpers");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExceptionHelpers>.NativeClassPtr);
			ExceptionHelpers.NativeMethodInfoPtr_UnwrapAndRethrow_Public_Static_Void_TargetInvocationException_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExceptionHelpers>.NativeClassPtr, 100666342);
		}

		// Token: 0x060018E8 RID: 6376 RVA: 0x00002075 File Offset: 0x00000275
		public ExceptionHelpers(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040010C6 RID: 4294
		private static readonly IntPtr NativeMethodInfoPtr_UnwrapAndRethrow_Public_Static_Void_TargetInvocationException_0;
	}
}
