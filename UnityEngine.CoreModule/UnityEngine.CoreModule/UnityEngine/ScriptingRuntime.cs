using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x0200059D RID: 1437
	public class ScriptingRuntime : Object
	{
		// Token: 0x06001DC1 RID: 7617 RVA: 0x0005F854 File Offset: 0x0005DA54
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 809989, RefRangeEnd = 809990, XrefRangeStart = 809987, XrefRangeEnd = 809989, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStringArray GetAllUserAssemblies()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptingRuntime.NativeMethodInfoPtr_GetAllUserAssemblies_Public_Static_Il2CppStringArray_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x06001DC2 RID: 7618 RVA: 0x0005F89B File Offset: 0x0005DA9B
		// Note: this type is marked as 'beforefieldinit'.
		static ScriptingRuntime()
		{
			Il2CppClassPointerStore<ScriptingRuntime>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "ScriptingRuntime");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ScriptingRuntime>.NativeClassPtr);
			ScriptingRuntime.NativeMethodInfoPtr_GetAllUserAssemblies_Public_Static_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptingRuntime>.NativeClassPtr, 100665480);
		}

		// Token: 0x06001DC3 RID: 7619 RVA: 0x000039F2 File Offset: 0x00001BF2
		public ScriptingRuntime(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040012A8 RID: 4776
		private static readonly IntPtr NativeMethodInfoPtr_GetAllUserAssemblies_Public_Static_Il2CppStringArray_0;
	}
}
