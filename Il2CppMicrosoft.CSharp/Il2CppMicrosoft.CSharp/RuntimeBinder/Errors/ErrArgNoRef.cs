using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Errors
{
	// Token: 0x020000E2 RID: 226
	public sealed class ErrArgNoRef : ErrArg
	{
		// Token: 0x06000B17 RID: 2839 RVA: 0x00041A80 File Offset: 0x0003FC80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ErrArgNoRef(CType pType)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ErrArgNoRef>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ErrArgNoRef.NativeMethodInfoPtr__ctor_Public_Void_CType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B18 RID: 2840 RVA: 0x00041AE2 File Offset: 0x0003FCE2
		// Note: this type is marked as 'beforefieldinit'.
		static ErrArgNoRef()
		{
			Il2CppClassPointerStore<ErrArgNoRef>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Errors", "ErrArgNoRef");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ErrArgNoRef>.NativeClassPtr);
			ErrArgNoRef.NativeMethodInfoPtr__ctor_Public_Void_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ErrArgNoRef>.NativeClassPtr, 100664864);
		}

		// Token: 0x06000B19 RID: 2841 RVA: 0x00041A77 File Offset: 0x0003FC77
		public ErrArgNoRef(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000B73 RID: 2931
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_CType_0;
	}
}
