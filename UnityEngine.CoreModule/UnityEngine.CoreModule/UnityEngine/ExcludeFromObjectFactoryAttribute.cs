using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x02000570 RID: 1392
	public class ExcludeFromObjectFactoryAttribute : Attribute
	{
		// Token: 0x06001CEC RID: 7404 RVA: 0x0005BC40 File Offset: 0x00059E40
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExcludeFromObjectFactoryAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExcludeFromObjectFactoryAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExcludeFromObjectFactoryAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001CED RID: 7405 RVA: 0x0005BC8B File Offset: 0x00059E8B
		// Note: this type is marked as 'beforefieldinit'.
		static ExcludeFromObjectFactoryAttribute()
		{
			Il2CppClassPointerStore<ExcludeFromObjectFactoryAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "ExcludeFromObjectFactoryAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExcludeFromObjectFactoryAttribute>.NativeClassPtr);
			ExcludeFromObjectFactoryAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExcludeFromObjectFactoryAttribute>.NativeClassPtr, 100665379);
		}

		// Token: 0x06001CEE RID: 7406 RVA: 0x000020D4 File Offset: 0x000002D4
		public ExcludeFromObjectFactoryAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001215 RID: 4629
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
