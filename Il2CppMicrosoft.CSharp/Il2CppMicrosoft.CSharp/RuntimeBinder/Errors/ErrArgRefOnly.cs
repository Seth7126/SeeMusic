using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Errors
{
	// Token: 0x020000E1 RID: 225
	public sealed class ErrArgRefOnly : ErrArg
	{
		// Token: 0x06000B14 RID: 2836 RVA: 0x000419DC File Offset: 0x0003FBDC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 976081, RefRangeEnd = 976083, XrefRangeStart = 976079, XrefRangeEnd = 976081, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ErrArgRefOnly(Symbol sym)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ErrArgRefOnly>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sym);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ErrArgRefOnly.NativeMethodInfoPtr__ctor_Public_Void_Symbol_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B15 RID: 2837 RVA: 0x00041A3E File Offset: 0x0003FC3E
		// Note: this type is marked as 'beforefieldinit'.
		static ErrArgRefOnly()
		{
			Il2CppClassPointerStore<ErrArgRefOnly>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Errors", "ErrArgRefOnly");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ErrArgRefOnly>.NativeClassPtr);
			ErrArgRefOnly.NativeMethodInfoPtr__ctor_Public_Void_Symbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ErrArgRefOnly>.NativeClassPtr, 100664863);
		}

		// Token: 0x06000B16 RID: 2838 RVA: 0x00041A77 File Offset: 0x0003FC77
		public ErrArgRefOnly(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000B72 RID: 2930
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Symbol_0;
	}
}
