using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x0200000C RID: 12
	public class Subsystem : Object
	{
		// Token: 0x0600002E RID: 46 RVA: 0x0000284C File Offset: 0x00000A4C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Subsystem()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Subsystem>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Subsystem.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00002897 File Offset: 0x00000A97
		// Note: this type is marked as 'beforefieldinit'.
		static Subsystem()
		{
			Il2CppClassPointerStore<Subsystem>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.SubsystemsModule.dll", "UnityEngine", "Subsystem");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Subsystem>.NativeClassPtr);
			Subsystem.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Subsystem>.NativeClassPtr, 100663308);
		}

		// Token: 0x06000030 RID: 48 RVA: 0x000022C2 File Offset: 0x000004C2
		public Subsystem(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000031 RID: 49 RVA: 0x000028D0 File Offset: 0x00000AD0
		public void Destroy()
		{
			bool flag = SubsystemManager.RemoveDeprecatedSubsystem(this);
			if (flag)
			{
				this.OnDestroy();
			}
		}

		// Token: 0x04000012 RID: 18
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
