using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine.Rendering
{
	// Token: 0x02000183 RID: 387
	[Serializable]
	public class ColorParameter : VolumeParameter<Color>
	{
		// Token: 0x06001282 RID: 4738 RVA: 0x0005AC64 File Offset: 0x00058E64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 938917, XrefRangeEnd = 938920, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ColorParameter(Color value, bool overrideState = false)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ColorParameter>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref overrideState;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorParameter.NativeMethodInfoPtr__ctor_Public_Void_Color_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001283 RID: 4739 RVA: 0x0005ACD4 File Offset: 0x00058ED4
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 938923, RefRangeEnd = 938928, XrefRangeStart = 938920, XrefRangeEnd = 938923, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ColorParameter(Color value, bool hdr, bool showAlpha, bool showEyeDropper, bool overrideState = false)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ColorParameter>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hdr;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref showAlpha;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref showEyeDropper;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref overrideState;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorParameter.NativeMethodInfoPtr__ctor_Public_Void_Color_Boolean_Boolean_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001284 RID: 4740 RVA: 0x0005AD80 File Offset: 0x00058F80
		[CallerCount(0)]
		public unsafe override void Interp(Color from, Color to, float t)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref from;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref to;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref t;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ColorParameter.NativeMethodInfoPtr_Interp_Public_Virtual_Void_Color_Color_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001285 RID: 4741 RVA: 0x0005AE08 File Offset: 0x00059008
		// Note: this type is marked as 'beforefieldinit'.
		static ColorParameter()
		{
			Il2CppClassPointerStore<ColorParameter>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "ColorParameter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ColorParameter>.NativeClassPtr);
			ColorParameter.NativeFieldInfoPtr_hdr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorParameter>.NativeClassPtr, "hdr");
			ColorParameter.NativeFieldInfoPtr_showAlpha = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorParameter>.NativeClassPtr, "showAlpha");
			ColorParameter.NativeFieldInfoPtr_showEyeDropper = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorParameter>.NativeClassPtr, "showEyeDropper");
			ColorParameter.NativeMethodInfoPtr__ctor_Public_Void_Color_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorParameter>.NativeClassPtr, 100665301);
			ColorParameter.NativeMethodInfoPtr__ctor_Public_Void_Color_Boolean_Boolean_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorParameter>.NativeClassPtr, 100665302);
			ColorParameter.NativeMethodInfoPtr_Interp_Public_Virtual_Void_Color_Color_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorParameter>.NativeClassPtr, 100665303);
		}

		// Token: 0x06001286 RID: 4742 RVA: 0x0005AEB0 File Offset: 0x000590B0
		public ColorParameter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000531 RID: 1329
		// (get) Token: 0x06001287 RID: 4743 RVA: 0x0005AEBC File Offset: 0x000590BC
		// (set) Token: 0x06001288 RID: 4744 RVA: 0x0005AEE4 File Offset: 0x000590E4
		public unsafe bool hdr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorParameter.NativeFieldInfoPtr_hdr);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorParameter.NativeFieldInfoPtr_hdr)) = value;
			}
		}

		// Token: 0x17000532 RID: 1330
		// (get) Token: 0x06001289 RID: 4745 RVA: 0x0005AF08 File Offset: 0x00059108
		// (set) Token: 0x0600128A RID: 4746 RVA: 0x0005AF30 File Offset: 0x00059130
		public unsafe bool showAlpha
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorParameter.NativeFieldInfoPtr_showAlpha);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorParameter.NativeFieldInfoPtr_showAlpha)) = value;
			}
		}

		// Token: 0x17000533 RID: 1331
		// (get) Token: 0x0600128B RID: 4747 RVA: 0x0005AF54 File Offset: 0x00059154
		// (set) Token: 0x0600128C RID: 4748 RVA: 0x0005AF7C File Offset: 0x0005917C
		public unsafe bool showEyeDropper
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorParameter.NativeFieldInfoPtr_showEyeDropper);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorParameter.NativeFieldInfoPtr_showEyeDropper)) = value;
			}
		}

		// Token: 0x04000D90 RID: 3472
		private static readonly IntPtr NativeFieldInfoPtr_hdr;

		// Token: 0x04000D91 RID: 3473
		private static readonly IntPtr NativeFieldInfoPtr_showAlpha;

		// Token: 0x04000D92 RID: 3474
		private static readonly IntPtr NativeFieldInfoPtr_showEyeDropper;

		// Token: 0x04000D93 RID: 3475
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Color_Boolean_0;

		// Token: 0x04000D94 RID: 3476
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Color_Boolean_Boolean_Boolean_Boolean_0;

		// Token: 0x04000D95 RID: 3477
		private static readonly IntPtr NativeMethodInfoPtr_Interp_Public_Virtual_Void_Color_Color_Single_0;
	}
}
