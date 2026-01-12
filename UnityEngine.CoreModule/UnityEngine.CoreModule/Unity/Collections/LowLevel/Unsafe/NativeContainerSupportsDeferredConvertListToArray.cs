using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Unity.Collections.LowLevel.Unsafe
{
	// Token: 0x02000085 RID: 133
	public sealed class NativeContainerSupportsDeferredConvertListToArray : Attribute
	{
		// Token: 0x06000298 RID: 664 RVA: 0x0000A1FC File Offset: 0x000083FC
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NativeContainerSupportsDeferredConvertListToArray()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NativeContainerSupportsDeferredConvertListToArray>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeContainerSupportsDeferredConvertListToArray.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000299 RID: 665 RVA: 0x0000A247 File Offset: 0x00008447
		// Note: this type is marked as 'beforefieldinit'.
		static NativeContainerSupportsDeferredConvertListToArray()
		{
			Il2CppClassPointerStore<NativeContainerSupportsDeferredConvertListToArray>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "Unity.Collections.LowLevel.Unsafe", "NativeContainerSupportsDeferredConvertListToArray");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NativeContainerSupportsDeferredConvertListToArray>.NativeClassPtr);
			NativeContainerSupportsDeferredConvertListToArray.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeContainerSupportsDeferredConvertListToArray>.NativeClassPtr, 100663466);
		}

		// Token: 0x0600029A RID: 666 RVA: 0x000020D4 File Offset: 0x000002D4
		public NativeContainerSupportsDeferredConvertListToArray(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040001B3 RID: 435
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
