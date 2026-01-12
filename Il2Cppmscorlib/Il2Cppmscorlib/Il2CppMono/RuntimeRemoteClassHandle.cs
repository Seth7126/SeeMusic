using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Il2CppMono
{
	// Token: 0x02000034 RID: 52
	[StructLayout(2)]
	public struct RuntimeRemoteClassHandle
	{
		// Token: 0x1700000A RID: 10
		// (get) Token: 0x060000C0 RID: 192 RVA: 0x00006C6C File Offset: 0x00004E6C
		public unsafe RuntimeClassHandle ProxyClass
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 560067, RefRangeEnd = 560070, XrefRangeStart = 560067, XrefRangeEnd = 560070, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeRemoteClassHandle.NativeMethodInfoPtr_get_ProxyClass_Internal_get_RuntimeClassHandle_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x00006CB0 File Offset: 0x00004EB0
		// Note: this type is marked as 'beforefieldinit'.
		static RuntimeRemoteClassHandle()
		{
			Il2CppClassPointerStore<RuntimeRemoteClassHandle>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "Mono", "RuntimeRemoteClassHandle");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RuntimeRemoteClassHandle>.NativeClassPtr);
			RuntimeRemoteClassHandle.NativeFieldInfoPtr_value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RuntimeRemoteClassHandle>.NativeClassPtr, "value");
			RuntimeRemoteClassHandle.NativeMethodInfoPtr_get_ProxyClass_Internal_get_RuntimeClassHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeRemoteClassHandle>.NativeClassPtr, 100663403);
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x00006D08 File Offset: 0x00004F08
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<RuntimeRemoteClassHandle>.NativeClassPtr, ref this));
		}

		// Token: 0x040001CE RID: 462
		private static readonly IntPtr NativeFieldInfoPtr_value;

		// Token: 0x040001CF RID: 463
		private static readonly IntPtr NativeMethodInfoPtr_get_ProxyClass_Internal_get_RuntimeClassHandle_0;

		// Token: 0x040001D0 RID: 464
		[FieldOffset(0)]
		public IntPtr value;
	}
}
