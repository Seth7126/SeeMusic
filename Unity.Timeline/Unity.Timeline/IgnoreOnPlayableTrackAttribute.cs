using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Timeline
{
	// Token: 0x0200003D RID: 61
	public class IgnoreOnPlayableTrackAttribute : Attribute
	{
		// Token: 0x0600039E RID: 926 RVA: 0x00014324 File Offset: 0x00012524
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IgnoreOnPlayableTrackAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IgnoreOnPlayableTrackAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IgnoreOnPlayableTrackAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600039F RID: 927 RVA: 0x0001436F File Offset: 0x0001256F
		// Note: this type is marked as 'beforefieldinit'.
		static IgnoreOnPlayableTrackAttribute()
		{
			Il2CppClassPointerStore<IgnoreOnPlayableTrackAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Timeline.dll", "UnityEngine.Timeline", "IgnoreOnPlayableTrackAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IgnoreOnPlayableTrackAttribute>.NativeClassPtr);
			IgnoreOnPlayableTrackAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IgnoreOnPlayableTrackAttribute>.NativeClassPtr, 100663801);
		}

		// Token: 0x060003A0 RID: 928 RVA: 0x0000F988 File Offset: 0x0000DB88
		public IgnoreOnPlayableTrackAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040002E1 RID: 737
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
