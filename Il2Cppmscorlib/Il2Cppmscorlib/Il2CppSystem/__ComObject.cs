using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem
{
	// Token: 0x0200023A RID: 570
	public class __ComObject : Object
	{
		// Token: 0x06001C15 RID: 7189 RVA: 0x000A88E8 File Offset: 0x000A6AE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1287453, XrefRangeEnd = 1287465, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe __ComObject()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<__ComObject>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__ComObject.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C16 RID: 7190 RVA: 0x000A8933 File Offset: 0x000A6B33
		// Note: this type is marked as 'beforefieldinit'.
		static __ComObject()
		{
			Il2CppClassPointerStore<__ComObject>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "__ComObject");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<__ComObject>.NativeClassPtr);
			__ComObject.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__ComObject>.NativeClassPtr, 100667621);
		}

		// Token: 0x06001C17 RID: 7191 RVA: 0x0000215C File Offset: 0x0000035C
		public __ComObject(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001B8B RID: 7051
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;
	}
}
