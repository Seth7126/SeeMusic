using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x02000571 RID: 1393
	public sealed class ExtensionOfNativeClassAttribute : Attribute
	{
		// Token: 0x06001CEF RID: 7407 RVA: 0x0005BCC4 File Offset: 0x00059EC4
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExtensionOfNativeClassAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExtensionOfNativeClassAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionOfNativeClassAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001CF0 RID: 7408 RVA: 0x0005BD0F File Offset: 0x00059F0F
		// Note: this type is marked as 'beforefieldinit'.
		static ExtensionOfNativeClassAttribute()
		{
			Il2CppClassPointerStore<ExtensionOfNativeClassAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "ExtensionOfNativeClassAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExtensionOfNativeClassAttribute>.NativeClassPtr);
			ExtensionOfNativeClassAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionOfNativeClassAttribute>.NativeClassPtr, 100665380);
		}

		// Token: 0x06001CF1 RID: 7409 RVA: 0x000020D4 File Offset: 0x000002D4
		public ExtensionOfNativeClassAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001216 RID: 4630
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
