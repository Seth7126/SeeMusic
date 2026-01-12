using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x02000020 RID: 32
	public class Maxima : Object
	{
		// Token: 0x06000123 RID: 291 RVA: 0x00006F7C File Offset: 0x0000517C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Maxima()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Maxima>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Maxima.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000124 RID: 292 RVA: 0x00006FC8 File Offset: 0x000051C8
		// Note: this type is marked as 'beforefieldinit'.
		static Maxima()
		{
			Il2CppClassPointerStore<Maxima>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "Maxima");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Maxima>.NativeClassPtr);
			Maxima.NativeFieldInfoPtr_X = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Maxima>.NativeClassPtr, "X");
			Maxima.NativeFieldInfoPtr_Next = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Maxima>.NativeClassPtr, "Next");
			Maxima.NativeFieldInfoPtr_Prev = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Maxima>.NativeClassPtr, "Prev");
			Maxima.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Maxima>.NativeClassPtr, 100663404);
		}

		// Token: 0x06000125 RID: 293 RVA: 0x00003CC3 File Offset: 0x00001EC3
		public Maxima(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000126 RID: 294 RVA: 0x00007048 File Offset: 0x00005248
		// (set) Token: 0x06000127 RID: 295 RVA: 0x00007070 File Offset: 0x00005270
		public unsafe long X
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Maxima.NativeFieldInfoPtr_X);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Maxima.NativeFieldInfoPtr_X)) = value;
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000128 RID: 296 RVA: 0x00007094 File Offset: 0x00005294
		// (set) Token: 0x06000129 RID: 297 RVA: 0x000070C8 File Offset: 0x000052C8
		public unsafe Maxima Next
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Maxima.NativeFieldInfoPtr_Next);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Maxima>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Maxima.NativeFieldInfoPtr_Next), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x0600012A RID: 298 RVA: 0x000070F0 File Offset: 0x000052F0
		// (set) Token: 0x0600012B RID: 299 RVA: 0x00007124 File Offset: 0x00005324
		public unsafe Maxima Prev
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Maxima.NativeFieldInfoPtr_Prev);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Maxima>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Maxima.NativeFieldInfoPtr_Prev), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040000F8 RID: 248
		private static readonly IntPtr NativeFieldInfoPtr_X;

		// Token: 0x040000F9 RID: 249
		private static readonly IntPtr NativeFieldInfoPtr_Next;

		// Token: 0x040000FA RID: 250
		private static readonly IntPtr NativeFieldInfoPtr_Prev;

		// Token: 0x040000FB RID: 251
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
