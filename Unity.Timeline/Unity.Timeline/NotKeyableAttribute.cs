using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Timeline
{
	// Token: 0x02000039 RID: 57
	public class NotKeyableAttribute : Attribute
	{
		// Token: 0x0600038D RID: 909 RVA: 0x00013F9C File Offset: 0x0001219C
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NotKeyableAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NotKeyableAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NotKeyableAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600038E RID: 910 RVA: 0x00013FE7 File Offset: 0x000121E7
		// Note: this type is marked as 'beforefieldinit'.
		static NotKeyableAttribute()
		{
			Il2CppClassPointerStore<NotKeyableAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Timeline.dll", "UnityEngine.Timeline", "NotKeyableAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NotKeyableAttribute>.NativeClassPtr);
			NotKeyableAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotKeyableAttribute>.NativeClassPtr, 100663798);
		}

		// Token: 0x0600038F RID: 911 RVA: 0x0000F988 File Offset: 0x0000DB88
		public NotKeyableAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040002D6 RID: 726
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
