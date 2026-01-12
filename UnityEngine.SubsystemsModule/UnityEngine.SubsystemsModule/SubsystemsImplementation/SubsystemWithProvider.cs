using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.SubsystemsImplementation
{
	// Token: 0x02000017 RID: 23
	public class SubsystemWithProvider : Object
	{
		// Token: 0x06000082 RID: 130 RVA: 0x000036D8 File Offset: 0x000018D8
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SubsystemWithProvider()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SubsystemWithProvider>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SubsystemWithProvider.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000083 RID: 131 RVA: 0x00003723 File Offset: 0x00001923
		// Note: this type is marked as 'beforefieldinit'.
		static SubsystemWithProvider()
		{
			Il2CppClassPointerStore<SubsystemWithProvider>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.SubsystemsModule.dll", "UnityEngine.SubsystemsImplementation", "SubsystemWithProvider");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SubsystemWithProvider>.NativeClassPtr);
			SubsystemWithProvider.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SubsystemWithProvider>.NativeClassPtr, 100663330);
		}

		// Token: 0x06000084 RID: 132 RVA: 0x000022C2 File Offset: 0x000004C2
		public SubsystemWithProvider(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000085 RID: 133 RVA: 0x000026DC File Offset: 0x000008DC
		public void Start()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000086 RID: 134 RVA: 0x000026DC File Offset: 0x000008DC
		public void Stop()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000087 RID: 135 RVA: 0x0000375C File Offset: 0x0000195C
		public void Destroy()
		{
			this.Stop();
			bool flag = SubsystemManager.RemoveStandaloneSubsystem(this);
			if (flag)
			{
				this.OnDestroy();
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000088 RID: 136 RVA: 0x000026DC File Offset: 0x000008DC
		// (set) Token: 0x06000089 RID: 137 RVA: 0x000026DC File Offset: 0x000008DC
		public bool running
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600008A RID: 138 RVA: 0x000026DC File Offset: 0x000008DC
		// (set) Token: 0x0600008B RID: 139 RVA: 0x000026DC File Offset: 0x000008DC
		public SubsystemProvider providerBase
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x04000037 RID: 55
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
