using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine.Rendering
{
	// Token: 0x02000184 RID: 388
	[Serializable]
	public class NoInterpColorParameter : VolumeParameter<Color>
	{
		// Token: 0x0600128D RID: 4749 RVA: 0x0005AFA0 File Offset: 0x000591A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 938928, XrefRangeEnd = 938931, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NoInterpColorParameter(Color value, bool overrideState = false)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NoInterpColorParameter>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref overrideState;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoInterpColorParameter.NativeMethodInfoPtr__ctor_Public_Void_Color_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600128E RID: 4750 RVA: 0x0005B010 File Offset: 0x00059210
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 938931, XrefRangeEnd = 938934, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NoInterpColorParameter(Color value, bool hdr, bool showAlpha, bool showEyeDropper, bool overrideState = false)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NoInterpColorParameter>.NativeClassPtr))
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoInterpColorParameter.NativeMethodInfoPtr__ctor_Public_Void_Color_Boolean_Boolean_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600128F RID: 4751 RVA: 0x0005B0BC File Offset: 0x000592BC
		// Note: this type is marked as 'beforefieldinit'.
		static NoInterpColorParameter()
		{
			Il2CppClassPointerStore<NoInterpColorParameter>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "NoInterpColorParameter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NoInterpColorParameter>.NativeClassPtr);
			NoInterpColorParameter.NativeFieldInfoPtr_hdr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoInterpColorParameter>.NativeClassPtr, "hdr");
			NoInterpColorParameter.NativeFieldInfoPtr_showAlpha = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoInterpColorParameter>.NativeClassPtr, "showAlpha");
			NoInterpColorParameter.NativeFieldInfoPtr_showEyeDropper = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoInterpColorParameter>.NativeClassPtr, "showEyeDropper");
			NoInterpColorParameter.NativeMethodInfoPtr__ctor_Public_Void_Color_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoInterpColorParameter>.NativeClassPtr, 100665304);
			NoInterpColorParameter.NativeMethodInfoPtr__ctor_Public_Void_Color_Boolean_Boolean_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoInterpColorParameter>.NativeClassPtr, 100665305);
		}

		// Token: 0x06001290 RID: 4752 RVA: 0x0005AEB0 File Offset: 0x000590B0
		public NoInterpColorParameter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000534 RID: 1332
		// (get) Token: 0x06001291 RID: 4753 RVA: 0x0005B150 File Offset: 0x00059350
		// (set) Token: 0x06001292 RID: 4754 RVA: 0x0005B178 File Offset: 0x00059378
		public unsafe bool hdr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoInterpColorParameter.NativeFieldInfoPtr_hdr);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoInterpColorParameter.NativeFieldInfoPtr_hdr)) = value;
			}
		}

		// Token: 0x17000535 RID: 1333
		// (get) Token: 0x06001293 RID: 4755 RVA: 0x0005B19C File Offset: 0x0005939C
		// (set) Token: 0x06001294 RID: 4756 RVA: 0x0005B1C4 File Offset: 0x000593C4
		public unsafe bool showAlpha
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoInterpColorParameter.NativeFieldInfoPtr_showAlpha);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoInterpColorParameter.NativeFieldInfoPtr_showAlpha)) = value;
			}
		}

		// Token: 0x17000536 RID: 1334
		// (get) Token: 0x06001295 RID: 4757 RVA: 0x0005B1E8 File Offset: 0x000593E8
		// (set) Token: 0x06001296 RID: 4758 RVA: 0x0005B210 File Offset: 0x00059410
		public unsafe bool showEyeDropper
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoInterpColorParameter.NativeFieldInfoPtr_showEyeDropper);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoInterpColorParameter.NativeFieldInfoPtr_showEyeDropper)) = value;
			}
		}

		// Token: 0x04000D96 RID: 3478
		private static readonly IntPtr NativeFieldInfoPtr_hdr;

		// Token: 0x04000D97 RID: 3479
		private static readonly IntPtr NativeFieldInfoPtr_showAlpha;

		// Token: 0x04000D98 RID: 3480
		private static readonly IntPtr NativeFieldInfoPtr_showEyeDropper;

		// Token: 0x04000D99 RID: 3481
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Color_Boolean_0;

		// Token: 0x04000D9A RID: 3482
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Color_Boolean_Boolean_Boolean_Boolean_0;
	}
}
