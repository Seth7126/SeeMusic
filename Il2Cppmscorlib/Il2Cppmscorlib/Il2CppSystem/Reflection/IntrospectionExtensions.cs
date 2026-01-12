using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Reflection
{
	// Token: 0x020005F7 RID: 1527
	public static class IntrospectionExtensions : Object
	{
		// Token: 0x060046A0 RID: 18080 RVA: 0x0017B820 File Offset: 0x00179A20
		[CallerCount(80)]
		[CachedScanResults(RefRangeStart = 1340522, RefRangeEnd = 1340602, XrefRangeStart = 1340503, XrefRangeEnd = 1340522, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TypeInfo GetTypeInfo(this Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IntrospectionExtensions.NativeMethodInfoPtr_GetTypeInfo_Public_Static_TypeInfo_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeInfo>(intPtr3) : null;
			}
		}

		// Token: 0x060046A1 RID: 18081 RVA: 0x0017B87E File Offset: 0x00179A7E
		// Note: this type is marked as 'beforefieldinit'.
		static IntrospectionExtensions()
		{
			Il2CppClassPointerStore<IntrospectionExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Reflection", "IntrospectionExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IntrospectionExtensions>.NativeClassPtr);
			IntrospectionExtensions.NativeMethodInfoPtr_GetTypeInfo_Public_Static_TypeInfo_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IntrospectionExtensions>.NativeClassPtr, 100672600);
		}

		// Token: 0x060046A2 RID: 18082 RVA: 0x0000215C File Offset: 0x0000035C
		public IntrospectionExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04003ABE RID: 15038
		private static readonly IntPtr NativeMethodInfoPtr_GetTypeInfo_Public_Static_TypeInfo_Type_0;
	}
}
