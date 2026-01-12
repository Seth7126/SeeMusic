using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.CodeDom.Compiler
{
	// Token: 0x02000368 RID: 872
	[Serializable]
	public class CompilerParameters : Object
	{
		// Token: 0x06003236 RID: 12854 RVA: 0x000FE960 File Offset: 0x000FCB60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619371, XrefRangeEnd = 619374, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CompilerParameters()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CompilerParameters>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CompilerParameters.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003237 RID: 12855 RVA: 0x000FE9AB File Offset: 0x000FCBAB
		// Note: this type is marked as 'beforefieldinit'.
		static CompilerParameters()
		{
			Il2CppClassPointerStore<CompilerParameters>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.CodeDom.Compiler", "CompilerParameters");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CompilerParameters>.NativeClassPtr);
			CompilerParameters.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompilerParameters>.NativeClassPtr, 100669427);
		}

		// Token: 0x06003238 RID: 12856 RVA: 0x0000257C File Offset: 0x0000077C
		public CompilerParameters(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040026CA RID: 9930
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
