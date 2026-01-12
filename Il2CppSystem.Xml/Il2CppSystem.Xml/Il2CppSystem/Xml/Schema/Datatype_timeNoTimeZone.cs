using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x0200018E RID: 398
	public class Datatype_timeNoTimeZone : Datatype_dateTimeBase
	{
		// Token: 0x06001ED0 RID: 7888 RVA: 0x000A860C File Offset: 0x000A680C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 525995, XrefRangeEnd = 525999, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Datatype_timeNoTimeZone()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Datatype_timeNoTimeZone>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Datatype_timeNoTimeZone.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001ED1 RID: 7889 RVA: 0x000A8657 File Offset: 0x000A6857
		// Note: this type is marked as 'beforefieldinit'.
		static Datatype_timeNoTimeZone()
		{
			Il2CppClassPointerStore<Datatype_timeNoTimeZone>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "Datatype_timeNoTimeZone");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Datatype_timeNoTimeZone>.NativeClassPtr);
			Datatype_timeNoTimeZone.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Datatype_timeNoTimeZone>.NativeClassPtr, 100667479);
		}

		// Token: 0x06001ED2 RID: 7890 RVA: 0x000A84F8 File Offset: 0x000A66F8
		public Datatype_timeNoTimeZone(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400186A RID: 6250
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;
	}
}
