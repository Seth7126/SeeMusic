using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.UIElements.UIR
{
	// Token: 0x0200032A RID: 810
	public class GradientRemap : LinkedPoolItem<GradientRemap>
	{
		// Token: 0x06002ABB RID: 10939 RVA: 0x000C87E8 File Offset: 0x000C69E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 668038, XrefRangeEnd = 668042, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GradientRemap.NativeMethodInfoPtr_Reset_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002ABC RID: 10940 RVA: 0x000C882C File Offset: 0x000C6A2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 668042, XrefRangeEnd = 668045, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GradientRemap()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GradientRemap>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GradientRemap.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002ABD RID: 10941 RVA: 0x000C8878 File Offset: 0x000C6A78
		// Note: this type is marked as 'beforefieldinit'.
		static GradientRemap()
		{
			Il2CppClassPointerStore<GradientRemap>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements.UIR", "GradientRemap");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GradientRemap>.NativeClassPtr);
			GradientRemap.NativeFieldInfoPtr_origIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GradientRemap>.NativeClassPtr, "origIndex");
			GradientRemap.NativeFieldInfoPtr_destIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GradientRemap>.NativeClassPtr, "destIndex");
			GradientRemap.NativeFieldInfoPtr_location = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GradientRemap>.NativeClassPtr, "location");
			GradientRemap.NativeFieldInfoPtr_next = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GradientRemap>.NativeClassPtr, "next");
			GradientRemap.NativeFieldInfoPtr_atlas = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GradientRemap>.NativeClassPtr, "atlas");
			GradientRemap.NativeMethodInfoPtr_Reset_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GradientRemap>.NativeClassPtr, 100668164);
			GradientRemap.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GradientRemap>.NativeClassPtr, 100668165);
		}

		// Token: 0x06002ABE RID: 10942 RVA: 0x000C8934 File Offset: 0x000C6B34
		public GradientRemap(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000D57 RID: 3415
		// (get) Token: 0x06002ABF RID: 10943 RVA: 0x000C8940 File Offset: 0x000C6B40
		// (set) Token: 0x06002AC0 RID: 10944 RVA: 0x000C8968 File Offset: 0x000C6B68
		public unsafe int origIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GradientRemap.NativeFieldInfoPtr_origIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GradientRemap.NativeFieldInfoPtr_origIndex)) = value;
			}
		}

		// Token: 0x17000D58 RID: 3416
		// (get) Token: 0x06002AC1 RID: 10945 RVA: 0x000C898C File Offset: 0x000C6B8C
		// (set) Token: 0x06002AC2 RID: 10946 RVA: 0x000C89B4 File Offset: 0x000C6BB4
		public unsafe int destIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GradientRemap.NativeFieldInfoPtr_destIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GradientRemap.NativeFieldInfoPtr_destIndex)) = value;
			}
		}

		// Token: 0x17000D59 RID: 3417
		// (get) Token: 0x06002AC3 RID: 10947 RVA: 0x000C89D8 File Offset: 0x000C6BD8
		// (set) Token: 0x06002AC4 RID: 10948 RVA: 0x000C8A00 File Offset: 0x000C6C00
		public unsafe RectInt location
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GradientRemap.NativeFieldInfoPtr_location);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GradientRemap.NativeFieldInfoPtr_location)) = value;
			}
		}

		// Token: 0x17000D5A RID: 3418
		// (get) Token: 0x06002AC5 RID: 10949 RVA: 0x000C8A24 File Offset: 0x000C6C24
		// (set) Token: 0x06002AC6 RID: 10950 RVA: 0x000C8A58 File Offset: 0x000C6C58
		public unsafe GradientRemap next
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GradientRemap.NativeFieldInfoPtr_next);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GradientRemap>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GradientRemap.NativeFieldInfoPtr_next), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D5B RID: 3419
		// (get) Token: 0x06002AC7 RID: 10951 RVA: 0x000C8A80 File Offset: 0x000C6C80
		// (set) Token: 0x06002AC8 RID: 10952 RVA: 0x000C8AA8 File Offset: 0x000C6CA8
		public unsafe TextureId atlas
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GradientRemap.NativeFieldInfoPtr_atlas);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GradientRemap.NativeFieldInfoPtr_atlas)) = value;
			}
		}

		// Token: 0x04001DD4 RID: 7636
		private static readonly IntPtr NativeFieldInfoPtr_origIndex;

		// Token: 0x04001DD5 RID: 7637
		private static readonly IntPtr NativeFieldInfoPtr_destIndex;

		// Token: 0x04001DD6 RID: 7638
		private static readonly IntPtr NativeFieldInfoPtr_location;

		// Token: 0x04001DD7 RID: 7639
		private static readonly IntPtr NativeFieldInfoPtr_next;

		// Token: 0x04001DD8 RID: 7640
		private static readonly IntPtr NativeFieldInfoPtr_atlas;

		// Token: 0x04001DD9 RID: 7641
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Void_0;

		// Token: 0x04001DDA RID: 7642
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
