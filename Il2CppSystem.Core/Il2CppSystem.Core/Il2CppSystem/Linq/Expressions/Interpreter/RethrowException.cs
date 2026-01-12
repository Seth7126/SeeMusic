using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Linq.Expressions.Interpreter
{
	// Token: 0x02000200 RID: 512
	public sealed class RethrowException : Exception
	{
		// Token: 0x060012D2 RID: 4818 RVA: 0x00068790 File Offset: 0x00066990
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 865116, RefRangeEnd = 865117, XrefRangeStart = 865112, XrefRangeEnd = 865116, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RethrowException()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RethrowException>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RethrowException.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012D3 RID: 4819 RVA: 0x000687DB File Offset: 0x000669DB
		// Note: this type is marked as 'beforefieldinit'.
		static RethrowException()
		{
			Il2CppClassPointerStore<RethrowException>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions.Interpreter", "RethrowException");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RethrowException>.NativeClassPtr);
			RethrowException.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RethrowException>.NativeClassPtr, 100665632);
		}

		// Token: 0x060012D4 RID: 4820 RVA: 0x00068814 File Offset: 0x00066A14
		public RethrowException(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000CF7 RID: 3319
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
