using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Linq.Expressions.Interpreter
{
	// Token: 0x020002F9 RID: 761
	public static class ScriptingRuntimeHelpers : Object
	{
		// Token: 0x060018E2 RID: 6370 RVA: 0x0008B238 File Offset: 0x00089438
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 871167, RefRangeEnd = 871169, XrefRangeStart = 871163, XrefRangeEnd = 871167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object Int32ToObject(int i)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref i;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptingRuntimeHelpers.NativeMethodInfoPtr_Int32ToObject_Public_Static_Object_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x060018E3 RID: 6371 RVA: 0x0008B294 File Offset: 0x00089494
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 871217, RefRangeEnd = 871221, XrefRangeStart = 871169, XrefRangeEnd = 871217, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object GetPrimitiveDefaultValue(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptingRuntimeHelpers.NativeMethodInfoPtr_GetPrimitiveDefaultValue_Internal_Static_Object_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x060018E4 RID: 6372 RVA: 0x0008B2F4 File Offset: 0x000894F4
		// Note: this type is marked as 'beforefieldinit'.
		static ScriptingRuntimeHelpers()
		{
			Il2CppClassPointerStore<ScriptingRuntimeHelpers>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions.Interpreter", "ScriptingRuntimeHelpers");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ScriptingRuntimeHelpers>.NativeClassPtr);
			ScriptingRuntimeHelpers.NativeMethodInfoPtr_Int32ToObject_Public_Static_Object_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptingRuntimeHelpers>.NativeClassPtr, 100666340);
			ScriptingRuntimeHelpers.NativeMethodInfoPtr_GetPrimitiveDefaultValue_Internal_Static_Object_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptingRuntimeHelpers>.NativeClassPtr, 100666341);
		}

		// Token: 0x060018E5 RID: 6373 RVA: 0x00002075 File Offset: 0x00000275
		public ScriptingRuntimeHelpers(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040010C4 RID: 4292
		private static readonly IntPtr NativeMethodInfoPtr_Int32ToObject_Public_Static_Object_Int32_0;

		// Token: 0x040010C5 RID: 4293
		private static readonly IntPtr NativeMethodInfoPtr_GetPrimitiveDefaultValue_Internal_Static_Object_Type_0;
	}
}
