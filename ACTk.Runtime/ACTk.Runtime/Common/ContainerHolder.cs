using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;

namespace CodeStage.AntiCheat.Common
{
	// Token: 0x02000050 RID: 80
	public class ContainerHolder : global::Il2CppSystem.Object
	{
		// Token: 0x060006BD RID: 1725 RVA: 0x00025730 File Offset: 0x00023930
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ContainerHolder()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ContainerHolder>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContainerHolder.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006BE RID: 1726 RVA: 0x0002577C File Offset: 0x0002397C
		// Note: this type is marked as 'beforefieldinit'.
		static ContainerHolder()
		{
			Il2CppClassPointerStore<ContainerHolder>.NativeClassPtr = IL2CPP.GetIl2CppClass("ACTk.Runtime.dll", "CodeStage.AntiCheat.Common", "ContainerHolder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ContainerHolder>.NativeClassPtr);
			ContainerHolder.NativeFieldInfoPtr_ContainerName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContainerHolder>.NativeClassPtr, "ContainerName");
			ContainerHolder.NativeFieldInfoPtr_container = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContainerHolder>.NativeClassPtr, "container");
			ContainerHolder.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContainerHolder>.NativeClassPtr, 100664402);
		}

		// Token: 0x060006BF RID: 1727 RVA: 0x0000222C File Offset: 0x0000042C
		public ContainerHolder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x060006C0 RID: 1728 RVA: 0x000257E8 File Offset: 0x000239E8
		// (set) Token: 0x060006C1 RID: 1729 RVA: 0x00025808 File Offset: 0x00023A08
		public unsafe static string ContainerName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ContainerHolder.NativeFieldInfoPtr_ContainerName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ContainerHolder.NativeFieldInfoPtr_ContainerName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x060006C2 RID: 1730 RVA: 0x00025820 File Offset: 0x00023A20
		// (set) Token: 0x060006C3 RID: 1731 RVA: 0x0002584B File Offset: 0x00023A4B
		public unsafe static GameObject container
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ContainerHolder.NativeFieldInfoPtr_container, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ContainerHolder.NativeFieldInfoPtr_container, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000679 RID: 1657
		private static readonly IntPtr NativeFieldInfoPtr_ContainerName;

		// Token: 0x0400067A RID: 1658
		private static readonly IntPtr NativeFieldInfoPtr_container;

		// Token: 0x0400067B RID: 1659
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
