using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Runtime.Remoting.Metadata
{
	// Token: 0x02000478 RID: 1144
	public sealed class SoapParameterAttribute : SoapAttribute
	{
		// Token: 0x06003741 RID: 14145 RVA: 0x00133498 File Offset: 0x00131698
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SoapParameterAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SoapParameterAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SoapParameterAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003742 RID: 14146 RVA: 0x001334E3 File Offset: 0x001316E3
		// Note: this type is marked as 'beforefieldinit'.
		static SoapParameterAttribute()
		{
			Il2CppClassPointerStore<SoapParameterAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting.Metadata", "SoapParameterAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SoapParameterAttribute>.NativeClassPtr);
			SoapParameterAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SoapParameterAttribute>.NativeClassPtr, 100671013);
		}

		// Token: 0x06003743 RID: 14147 RVA: 0x00132FD8 File Offset: 0x001311D8
		public SoapParameterAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002FA9 RID: 12201
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
