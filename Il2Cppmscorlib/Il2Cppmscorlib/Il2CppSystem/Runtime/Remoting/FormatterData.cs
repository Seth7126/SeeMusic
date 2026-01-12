using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Runtime.Remoting
{
	// Token: 0x0200042F RID: 1071
	public class FormatterData : ProviderData
	{
		// Token: 0x0600345B RID: 13403 RVA: 0x00125448 File Offset: 0x00123648
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1320105, XrefRangeEnd = 1320106, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FormatterData()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FormatterData>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FormatterData.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600345C RID: 13404 RVA: 0x00125493 File Offset: 0x00123693
		// Note: this type is marked as 'beforefieldinit'.
		static FormatterData()
		{
			Il2CppClassPointerStore<FormatterData>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting", "FormatterData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FormatterData>.NativeClassPtr);
			FormatterData.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FormatterData>.NativeClassPtr, 100670661);
		}

		// Token: 0x0600345D RID: 13405 RVA: 0x001254CC File Offset: 0x001236CC
		public FormatterData(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002DCC RID: 11724
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
