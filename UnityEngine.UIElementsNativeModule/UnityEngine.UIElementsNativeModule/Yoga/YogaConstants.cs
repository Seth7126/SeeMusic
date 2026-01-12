using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Yoga
{
	// Token: 0x02000008 RID: 8
	public static class YogaConstants : Object
	{
		// Token: 0x0600002E RID: 46 RVA: 0x000029FC File Offset: 0x00000BFC
		[CallerCount(47)]
		[CachedScanResults(RefRangeStart = 1161308, RefRangeEnd = 1161355, XrefRangeStart = 1161305, XrefRangeEnd = 1161308, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsUndefined(float value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaConstants.NativeMethodInfoPtr_IsUndefined_Public_Static_Boolean_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00002A4F File Offset: 0x00000C4F
		// Note: this type is marked as 'beforefieldinit'.
		static YogaConstants()
		{
			Il2CppClassPointerStore<YogaConstants>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsNativeModule.dll", "UnityEngine.Yoga", "YogaConstants");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<YogaConstants>.NativeClassPtr);
			YogaConstants.NativeMethodInfoPtr_IsUndefined_Public_Static_Boolean_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaConstants>.NativeClassPtr, 100663312);
		}

		// Token: 0x06000030 RID: 48 RVA: 0x000025A7 File Offset: 0x000007A7
		public YogaConstants(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002A88 File Offset: 0x00000C88
		public static bool IsUndefined(YogaValue value)
		{
			return value.Unit == YogaUnit.Undefined;
		}

		// Token: 0x0400001A RID: 26
		private static readonly IntPtr NativeMethodInfoPtr_IsUndefined_Public_Static_Boolean_Single_0;
	}
}
