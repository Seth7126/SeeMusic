using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.Rendering
{
	// Token: 0x020000C9 RID: 201
	public class DebugActionDesc : Object
	{
		// Token: 0x060009B2 RID: 2482 RVA: 0x0002EC00 File Offset: 0x0002CE00
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 929879, RefRangeEnd = 929888, XrefRangeStart = 929859, XrefRangeEnd = 929879, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DebugActionDesc()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugActionDesc>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugActionDesc.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060009B3 RID: 2483 RVA: 0x0002EC4C File Offset: 0x0002CE4C
		// Note: this type is marked as 'beforefieldinit'.
		static DebugActionDesc()
		{
			Il2CppClassPointerStore<DebugActionDesc>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "DebugActionDesc");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugActionDesc>.NativeClassPtr);
			DebugActionDesc.NativeFieldInfoPtr_axisTrigger = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugActionDesc>.NativeClassPtr, "axisTrigger");
			DebugActionDesc.NativeFieldInfoPtr_buttonTriggerList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugActionDesc>.NativeClassPtr, "buttonTriggerList");
			DebugActionDesc.NativeFieldInfoPtr_keyTriggerList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugActionDesc>.NativeClassPtr, "keyTriggerList");
			DebugActionDesc.NativeFieldInfoPtr_repeatMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugActionDesc>.NativeClassPtr, "repeatMode");
			DebugActionDesc.NativeFieldInfoPtr_repeatDelay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugActionDesc>.NativeClassPtr, "repeatDelay");
			DebugActionDesc.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugActionDesc>.NativeClassPtr, 100664277);
		}

		// Token: 0x060009B4 RID: 2484 RVA: 0x00003BB0 File Offset: 0x00001DB0
		public DebugActionDesc(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002AC RID: 684
		// (get) Token: 0x060009B5 RID: 2485 RVA: 0x0002ECF4 File Offset: 0x0002CEF4
		// (set) Token: 0x060009B6 RID: 2486 RVA: 0x0002ED1D File Offset: 0x0002CF1D
		public unsafe string axisTrigger
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugActionDesc.NativeFieldInfoPtr_axisTrigger);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugActionDesc.NativeFieldInfoPtr_axisTrigger), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002AD RID: 685
		// (get) Token: 0x060009B7 RID: 2487 RVA: 0x0002ED44 File Offset: 0x0002CF44
		// (set) Token: 0x060009B8 RID: 2488 RVA: 0x0002ED78 File Offset: 0x0002CF78
		public unsafe List<Il2CppStringArray> buttonTriggerList
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugActionDesc.NativeFieldInfoPtr_buttonTriggerList);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Il2CppStringArray>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugActionDesc.NativeFieldInfoPtr_buttonTriggerList), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002AE RID: 686
		// (get) Token: 0x060009B9 RID: 2489 RVA: 0x0002EDA0 File Offset: 0x0002CFA0
		// (set) Token: 0x060009BA RID: 2490 RVA: 0x0002EDD4 File Offset: 0x0002CFD4
		public unsafe List<Il2CppStructArray<KeyCode>> keyTriggerList
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugActionDesc.NativeFieldInfoPtr_keyTriggerList);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Il2CppStructArray<KeyCode>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugActionDesc.NativeFieldInfoPtr_keyTriggerList), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002AF RID: 687
		// (get) Token: 0x060009BB RID: 2491 RVA: 0x0002EDFC File Offset: 0x0002CFFC
		// (set) Token: 0x060009BC RID: 2492 RVA: 0x0002EE24 File Offset: 0x0002D024
		public unsafe DebugActionRepeatMode repeatMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugActionDesc.NativeFieldInfoPtr_repeatMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugActionDesc.NativeFieldInfoPtr_repeatMode)) = value;
			}
		}

		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x060009BD RID: 2493 RVA: 0x0002EE48 File Offset: 0x0002D048
		// (set) Token: 0x060009BE RID: 2494 RVA: 0x0002EE70 File Offset: 0x0002D070
		public unsafe float repeatDelay
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugActionDesc.NativeFieldInfoPtr_repeatDelay);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugActionDesc.NativeFieldInfoPtr_repeatDelay)) = value;
			}
		}

		// Token: 0x04000718 RID: 1816
		private static readonly IntPtr NativeFieldInfoPtr_axisTrigger;

		// Token: 0x04000719 RID: 1817
		private static readonly IntPtr NativeFieldInfoPtr_buttonTriggerList;

		// Token: 0x0400071A RID: 1818
		private static readonly IntPtr NativeFieldInfoPtr_keyTriggerList;

		// Token: 0x0400071B RID: 1819
		private static readonly IntPtr NativeFieldInfoPtr_repeatMode;

		// Token: 0x0400071C RID: 1820
		private static readonly IntPtr NativeFieldInfoPtr_repeatDelay;

		// Token: 0x0400071D RID: 1821
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
