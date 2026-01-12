using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x020005A0 RID: 1440
	public class SelectionBaseAttribute : Attribute
	{
		// Token: 0x06001DC9 RID: 7625 RVA: 0x0005F994 File Offset: 0x0005DB94
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SelectionBaseAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SelectionBaseAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SelectionBaseAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001DCA RID: 7626 RVA: 0x0005F9DF File Offset: 0x0005DBDF
		// Note: this type is marked as 'beforefieldinit'.
		static SelectionBaseAttribute()
		{
			Il2CppClassPointerStore<SelectionBaseAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "SelectionBaseAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SelectionBaseAttribute>.NativeClassPtr);
			SelectionBaseAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SelectionBaseAttribute>.NativeClassPtr, 100665482);
		}

		// Token: 0x06001DCB RID: 7627 RVA: 0x000020D4 File Offset: 0x000002D4
		public SelectionBaseAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040012AC RID: 4780
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
