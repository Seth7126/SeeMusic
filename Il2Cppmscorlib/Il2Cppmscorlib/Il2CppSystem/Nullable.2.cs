using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem
{
	// Token: 0x0200012E RID: 302
	public static class Nullable : Object
	{
		// Token: 0x06000F0F RID: 3855 RVA: 0x0005A5DC File Offset: 0x000587DC
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 1239383, RefRangeEnd = 1239403, XrefRangeStart = 1239377, XrefRangeEnd = 1239383, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Type GetUnderlyingType(Type nullableType)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(nullableType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Nullable.NativeMethodInfoPtr_GetUnderlyingType_Public_Static_Type_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x06000F10 RID: 3856 RVA: 0x0005A63A File Offset: 0x0005883A
		// Note: this type is marked as 'beforefieldinit'.
		static Nullable()
		{
			Il2CppClassPointerStore<Nullable>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "Nullable");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Nullable>.NativeClassPtr);
			Nullable.NativeMethodInfoPtr_GetUnderlyingType_Public_Static_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Nullable>.NativeClassPtr, 100665605);
		}

		// Token: 0x06000F11 RID: 3857 RVA: 0x0000215C File Offset: 0x0000035C
		public Nullable(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000DEB RID: 3563
		private static readonly IntPtr NativeMethodInfoPtr_GetUnderlyingType_Public_Static_Type_Type_0;
	}
}
