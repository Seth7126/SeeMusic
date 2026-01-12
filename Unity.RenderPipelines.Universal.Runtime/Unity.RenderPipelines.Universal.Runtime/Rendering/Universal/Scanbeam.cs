using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x0200001F RID: 31
	public class Scanbeam : Object
	{
		// Token: 0x0600011C RID: 284 RVA: 0x00006E1C File Offset: 0x0000501C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Scanbeam()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Scanbeam>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Scanbeam.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600011D RID: 285 RVA: 0x00006E68 File Offset: 0x00005068
		// Note: this type is marked as 'beforefieldinit'.
		static Scanbeam()
		{
			Il2CppClassPointerStore<Scanbeam>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "Scanbeam");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Scanbeam>.NativeClassPtr);
			Scanbeam.NativeFieldInfoPtr_Y = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Scanbeam>.NativeClassPtr, "Y");
			Scanbeam.NativeFieldInfoPtr_Next = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Scanbeam>.NativeClassPtr, "Next");
			Scanbeam.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Scanbeam>.NativeClassPtr, 100663403);
		}

		// Token: 0x0600011E RID: 286 RVA: 0x00003CC3 File Offset: 0x00001EC3
		public Scanbeam(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x0600011F RID: 287 RVA: 0x00006ED4 File Offset: 0x000050D4
		// (set) Token: 0x06000120 RID: 288 RVA: 0x00006EFC File Offset: 0x000050FC
		public unsafe long Y
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Scanbeam.NativeFieldInfoPtr_Y);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Scanbeam.NativeFieldInfoPtr_Y)) = value;
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000121 RID: 289 RVA: 0x00006F20 File Offset: 0x00005120
		// (set) Token: 0x06000122 RID: 290 RVA: 0x00006F54 File Offset: 0x00005154
		public unsafe Scanbeam Next
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Scanbeam.NativeFieldInfoPtr_Next);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Scanbeam>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Scanbeam.NativeFieldInfoPtr_Next), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040000F5 RID: 245
		private static readonly IntPtr NativeFieldInfoPtr_Y;

		// Token: 0x040000F6 RID: 246
		private static readonly IntPtr NativeFieldInfoPtr_Next;

		// Token: 0x040000F7 RID: 247
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
