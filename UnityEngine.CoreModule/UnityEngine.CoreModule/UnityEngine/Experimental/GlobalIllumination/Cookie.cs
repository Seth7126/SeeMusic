using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Experimental.GlobalIllumination
{
	// Token: 0x0200099A RID: 2458
	[StructLayout(2)]
	public struct Cookie
	{
		// Token: 0x0600341A RID: 13338 RVA: 0x000A9E48 File Offset: 0x000A8048
		[CallerCount(0)]
		public unsafe static Cookie Defaults()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Cookie.NativeMethodInfoPtr_Defaults_Public_Static_Cookie_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600341B RID: 13339 RVA: 0x000A9E8C File Offset: 0x000A808C
		// Note: this type is marked as 'beforefieldinit'.
		static Cookie()
		{
			Il2CppClassPointerStore<Cookie>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Experimental.GlobalIllumination", "Cookie");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Cookie>.NativeClassPtr);
			Cookie.NativeFieldInfoPtr_instanceID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Cookie>.NativeClassPtr, "instanceID");
			Cookie.NativeFieldInfoPtr_scale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Cookie>.NativeClassPtr, "scale");
			Cookie.NativeFieldInfoPtr_sizes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Cookie>.NativeClassPtr, "sizes");
			Cookie.NativeMethodInfoPtr_Defaults_Public_Static_Cookie_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Cookie>.NativeClassPtr, 100667190);
		}

		// Token: 0x0600341C RID: 13340 RVA: 0x000A9F0C File Offset: 0x000A810C
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Cookie>.NativeClassPtr, ref this));
		}

		// Token: 0x040021B3 RID: 8627
		private static readonly IntPtr NativeFieldInfoPtr_instanceID;

		// Token: 0x040021B4 RID: 8628
		private static readonly IntPtr NativeFieldInfoPtr_scale;

		// Token: 0x040021B5 RID: 8629
		private static readonly IntPtr NativeFieldInfoPtr_sizes;

		// Token: 0x040021B6 RID: 8630
		private static readonly IntPtr NativeMethodInfoPtr_Defaults_Public_Static_Cookie_0;

		// Token: 0x040021B7 RID: 8631
		[FieldOffset(0)]
		public int instanceID;

		// Token: 0x040021B8 RID: 8632
		[FieldOffset(4)]
		public float scale;

		// Token: 0x040021B9 RID: 8633
		[FieldOffset(8)]
		public Vector2 sizes;
	}
}
