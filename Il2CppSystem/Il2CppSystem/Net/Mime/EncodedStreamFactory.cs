using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Net.Mime
{
	// Token: 0x0200026B RID: 619
	public class EncodedStreamFactory : Object
	{
		// Token: 0x060025AC RID: 9644 RVA: 0x000BB974 File Offset: 0x000B9B74
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EncodedStreamFactory()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EncodedStreamFactory>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EncodedStreamFactory.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060025AD RID: 9645 RVA: 0x000BB9BF File Offset: 0x000B9BBF
		// Note: this type is marked as 'beforefieldinit'.
		static EncodedStreamFactory()
		{
			Il2CppClassPointerStore<EncodedStreamFactory>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net.Mime", "EncodedStreamFactory");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EncodedStreamFactory>.NativeClassPtr);
			EncodedStreamFactory.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncodedStreamFactory>.NativeClassPtr, 100667751);
		}

		// Token: 0x060025AE RID: 9646 RVA: 0x0000257C File Offset: 0x0000077C
		public EncodedStreamFactory(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001E1D RID: 7709
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
