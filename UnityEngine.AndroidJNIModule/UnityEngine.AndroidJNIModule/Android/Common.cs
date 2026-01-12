using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Android
{
	// Token: 0x02000054 RID: 84
	public static class Common : Object
	{
		// Token: 0x0600023E RID: 574 RVA: 0x0000D744 File Offset: 0x0000B944
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1151685, RefRangeEnd = 1151686, XrefRangeStart = 1151662, XrefRangeEnd = 1151685, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AndroidJavaObject GetActivity()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Common.NativeMethodInfoPtr_GetActivity_Public_Static_AndroidJavaObject_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AndroidJavaObject>(intPtr3) : null;
		}

		// Token: 0x0600023F RID: 575 RVA: 0x0000D78C File Offset: 0x0000B98C
		// Note: this type is marked as 'beforefieldinit'.
		static Common()
		{
			Il2CppClassPointerStore<Common>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.AndroidJNIModule.dll", "UnityEngine.Android", "Common");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Common>.NativeClassPtr);
			Common.NativeFieldInfoPtr_m_Activity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Common>.NativeClassPtr, "m_Activity");
			Common.NativeMethodInfoPtr_GetActivity_Public_Static_AndroidJavaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Common>.NativeClassPtr, 100663614);
		}

		// Token: 0x06000240 RID: 576 RVA: 0x0000249C File Offset: 0x0000069C
		public Common(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000241 RID: 577 RVA: 0x0000D7E4 File Offset: 0x0000B9E4
		// (set) Token: 0x06000242 RID: 578 RVA: 0x0000D80F File Offset: 0x0000BA0F
		public unsafe static AndroidJavaObject m_Activity
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Common.NativeFieldInfoPtr_m_Activity, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AndroidJavaObject>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Common.NativeFieldInfoPtr_m_Activity, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040001A3 RID: 419
		private static readonly IntPtr NativeFieldInfoPtr_m_Activity;

		// Token: 0x040001A4 RID: 420
		private static readonly IntPtr NativeMethodInfoPtr_GetActivity_Public_Static_AndroidJavaObject_0;
	}
}
