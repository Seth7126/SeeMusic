using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Errors
{
	// Token: 0x020000E3 RID: 227
	public sealed class ErrArgSymKind : ErrArg
	{
		// Token: 0x06000B1A RID: 2842 RVA: 0x00041B1C File Offset: 0x0003FD1C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 976084, RefRangeEnd = 976085, XrefRangeStart = 976083, XrefRangeEnd = 976084, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ErrArgSymKind(Symbol sym)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ErrArgSymKind>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sym);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ErrArgSymKind.NativeMethodInfoPtr__ctor_Public_Void_Symbol_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B1B RID: 2843 RVA: 0x00041B7E File Offset: 0x0003FD7E
		// Note: this type is marked as 'beforefieldinit'.
		static ErrArgSymKind()
		{
			Il2CppClassPointerStore<ErrArgSymKind>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Errors", "ErrArgSymKind");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ErrArgSymKind>.NativeClassPtr);
			ErrArgSymKind.NativeMethodInfoPtr__ctor_Public_Void_Symbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ErrArgSymKind>.NativeClassPtr, 100664865);
		}

		// Token: 0x06000B1C RID: 2844 RVA: 0x00041A77 File Offset: 0x0003FC77
		public ErrArgSymKind(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000B74 RID: 2932
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Symbol_0;
	}
}
