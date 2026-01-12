using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem
{
	// Token: 0x020001E9 RID: 489
	[Serializable]
	public class ReflectionOnlyType : RuntimeType
	{
		// Token: 0x06001814 RID: 6164 RVA: 0x00094A7C File Offset: 0x00092C7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1280652, XrefRangeEnd = 1280656, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ReflectionOnlyType()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ReflectionOnlyType>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionOnlyType.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000422 RID: 1058
		// (get) Token: 0x06001815 RID: 6165 RVA: 0x00094AC8 File Offset: 0x00092CC8
		public unsafe override RuntimeTypeHandle TypeHandle
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1280656, XrefRangeEnd = 1280664, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ReflectionOnlyType.NativeMethodInfoPtr_get_TypeHandle_Public_Virtual_get_RuntimeTypeHandle_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001816 RID: 6166 RVA: 0x00094B24 File Offset: 0x00092D24
		// Note: this type is marked as 'beforefieldinit'.
		static ReflectionOnlyType()
		{
			Il2CppClassPointerStore<ReflectionOnlyType>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "ReflectionOnlyType");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ReflectionOnlyType>.NativeClassPtr);
			ReflectionOnlyType.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionOnlyType>.NativeClassPtr, 100667129);
			ReflectionOnlyType.NativeMethodInfoPtr_get_TypeHandle_Public_Virtual_get_RuntimeTypeHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionOnlyType>.NativeClassPtr, 100667130);
		}

		// Token: 0x06001817 RID: 6167 RVA: 0x00094B7C File Offset: 0x00092D7C
		public ReflectionOnlyType(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001614 RID: 5652
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x04001615 RID: 5653
		private static readonly IntPtr NativeMethodInfoPtr_get_TypeHandle_Public_Virtual_get_RuntimeTypeHandle_0;
	}
}
