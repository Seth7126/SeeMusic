using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Unity.Collections
{
	// Token: 0x02000068 RID: 104
	public sealed class WriteOnlyAttribute : Attribute
	{
		// Token: 0x060001F5 RID: 501 RVA: 0x00007040 File Offset: 0x00005240
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WriteOnlyAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WriteOnlyAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WriteOnlyAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x0000708B File Offset: 0x0000528B
		// Note: this type is marked as 'beforefieldinit'.
		static WriteOnlyAttribute()
		{
			Il2CppClassPointerStore<WriteOnlyAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "Unity.Collections", "WriteOnlyAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WriteOnlyAttribute>.NativeClassPtr);
			WriteOnlyAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WriteOnlyAttribute>.NativeClassPtr, 100663391);
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x000020D4 File Offset: 0x000002D4
		public WriteOnlyAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000142 RID: 322
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
