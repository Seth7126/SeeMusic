using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Net.Cache
{
	// Token: 0x02000241 RID: 577
	public class RequestCache : Object
	{
		// Token: 0x060022DA RID: 8922 RVA: 0x000AD3DD File Offset: 0x000AB5DD
		// Note: this type is marked as 'beforefieldinit'.
		static RequestCache()
		{
			Il2CppClassPointerStore<RequestCache>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net.Cache", "RequestCache");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RequestCache>.NativeClassPtr);
			RequestCache.NativeFieldInfoPtr_LineSplits = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RequestCache>.NativeClassPtr, "LineSplits");
		}

		// Token: 0x060022DB RID: 8923 RVA: 0x0000257C File Offset: 0x0000077C
		public RequestCache(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000B14 RID: 2836
		// (get) Token: 0x060022DC RID: 8924 RVA: 0x000AD418 File Offset: 0x000AB618
		// (set) Token: 0x060022DD RID: 8925 RVA: 0x000AD443 File Offset: 0x000AB643
		public unsafe static Il2CppStructArray<char> LineSplits
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RequestCache.NativeFieldInfoPtr_LineSplits, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RequestCache.NativeFieldInfoPtr_LineSplits, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001B28 RID: 6952
		private static readonly IntPtr NativeFieldInfoPtr_LineSplits;
	}
}
