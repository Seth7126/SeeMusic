using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Linq.Expressions.Interpreter
{
	// Token: 0x02000155 RID: 341
	public static class ConvertHelper : Object
	{
		// Token: 0x06000CB7 RID: 3255 RVA: 0x0004E148 File Offset: 0x0004C348
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 861105, RefRangeEnd = 861109, XrefRangeStart = 861098, XrefRangeEnd = 861105, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ToInt32NoNull(Object val)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(val);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConvertHelper.NativeMethodInfoPtr_ToInt32NoNull_Public_Static_Int32_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000CB8 RID: 3256 RVA: 0x0004E1A0 File Offset: 0x0004C3A0
		// Note: this type is marked as 'beforefieldinit'.
		static ConvertHelper()
		{
			Il2CppClassPointerStore<ConvertHelper>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions.Interpreter", "ConvertHelper");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ConvertHelper>.NativeClassPtr);
			ConvertHelper.NativeMethodInfoPtr_ToInt32NoNull_Public_Static_Int32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConvertHelper>.NativeClassPtr, 100664980);
		}

		// Token: 0x06000CB9 RID: 3257 RVA: 0x00002075 File Offset: 0x00000275
		public ConvertHelper(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000942 RID: 2370
		private static readonly IntPtr NativeMethodInfoPtr_ToInt32NoNull_Public_Static_Int32_Object_0;
	}
}
