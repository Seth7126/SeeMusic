using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x0200018D RID: 397
	public class Datatype_dateTime : Datatype_dateTimeBase
	{
		// Token: 0x06001ECD RID: 7885 RVA: 0x000A8588 File Offset: 0x000A6788
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 525991, XrefRangeEnd = 525995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Datatype_dateTime()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Datatype_dateTime>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Datatype_dateTime.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001ECE RID: 7886 RVA: 0x000A85D3 File Offset: 0x000A67D3
		// Note: this type is marked as 'beforefieldinit'.
		static Datatype_dateTime()
		{
			Il2CppClassPointerStore<Datatype_dateTime>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "Datatype_dateTime");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Datatype_dateTime>.NativeClassPtr);
			Datatype_dateTime.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Datatype_dateTime>.NativeClassPtr, 100667478);
		}

		// Token: 0x06001ECF RID: 7887 RVA: 0x000A84F8 File Offset: 0x000A66F8
		public Datatype_dateTime(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001869 RID: 6249
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;
	}
}
