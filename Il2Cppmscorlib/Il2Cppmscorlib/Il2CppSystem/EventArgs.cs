using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem
{
	// Token: 0x020000DC RID: 220
	[Serializable]
	public class EventArgs : Object
	{
		// Token: 0x06000BC6 RID: 3014 RVA: 0x000464CC File Offset: 0x000446CC
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EventArgs()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EventArgs>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventArgs.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BC7 RID: 3015 RVA: 0x00046518 File Offset: 0x00044718
		// Note: this type is marked as 'beforefieldinit'.
		static EventArgs()
		{
			Il2CppClassPointerStore<EventArgs>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "EventArgs");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EventArgs>.NativeClassPtr);
			EventArgs.NativeFieldInfoPtr_Empty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventArgs>.NativeClassPtr, "Empty");
			EventArgs.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventArgs>.NativeClassPtr, 100665068);
		}

		// Token: 0x06000BC8 RID: 3016 RVA: 0x0000215C File Offset: 0x0000035C
		public EventArgs(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x06000BC9 RID: 3017 RVA: 0x00046570 File Offset: 0x00044770
		// (set) Token: 0x06000BCA RID: 3018 RVA: 0x0004659B File Offset: 0x0004479B
		public unsafe static EventArgs Empty
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EventArgs.NativeFieldInfoPtr_Empty, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventArgs>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EventArgs.NativeFieldInfoPtr_Empty, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000A9D RID: 2717
		private static readonly IntPtr NativeFieldInfoPtr_Empty;

		// Token: 0x04000A9E RID: 2718
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
