using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

namespace CjLib
{
	// Token: 0x020001E3 RID: 483
	public class DrawBase : MonoBehaviour
	{
		// Token: 0x060056CB RID: 22219 RVA: 0x001D73E8 File Offset: 0x001D55E8
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 208034, RefRangeEnd = 208039, XrefRangeStart = 208033, XrefRangeEnd = 208034, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DrawBase()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DrawBase>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DrawBase.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060056CC RID: 22220 RVA: 0x001D7434 File Offset: 0x001D5634
		[CallerCount(0)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DrawBase.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060056CD RID: 22221 RVA: 0x001D7478 File Offset: 0x001D5678
		[CallerCount(0)]
		public unsafe virtual void Method_Protected_Abstract_Virtual_New_Void_Color_EnumNPublicSealedvaWiSoFlSm5vUnique_Boolean_0(Color param_1, ObjectPublicSiPMInIMABInDGDi2InUnique.EnumNPublicSealedvaWiSoFlSm5vUnique param_2, bool param_3)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DrawBase.NativeMethodInfoPtr_Method_Protected_Abstract_Virtual_New_Void_Color_EnumNPublicSealedvaWiSoFlSm5vUnique_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060056CE RID: 22222 RVA: 0x001D7500 File Offset: 0x001D5700
		// Note: this type is marked as 'beforefieldinit'.
		static DrawBase()
		{
			Il2CppClassPointerStore<DrawBase>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "CjLib", "DrawBase");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DrawBase>.NativeClassPtr);
			DrawBase.NativeFieldInfoPtr_WireframeColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DrawBase>.NativeClassPtr, "WireframeColor");
			DrawBase.NativeFieldInfoPtr_ShadededColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DrawBase>.NativeClassPtr, "ShadededColor");
			DrawBase.NativeFieldInfoPtr_Wireframe = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DrawBase>.NativeClassPtr, "Wireframe");
			DrawBase.NativeFieldInfoPtr_Style = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DrawBase>.NativeClassPtr, "Style");
			DrawBase.NativeFieldInfoPtr_DepthTest = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DrawBase>.NativeClassPtr, "DepthTest");
			DrawBase.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DrawBase>.NativeClassPtr, 100677430);
			DrawBase.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DrawBase>.NativeClassPtr, 100677431);
			DrawBase.NativeMethodInfoPtr_Method_Protected_Abstract_Virtual_New_Void_Color_EnumNPublicSealedvaWiSoFlSm5vUnique_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DrawBase>.NativeClassPtr, 100677432);
		}

		// Token: 0x060056CF RID: 22223 RVA: 0x000057FC File Offset: 0x000039FC
		public DrawBase(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700106A RID: 4202
		// (get) Token: 0x060056D0 RID: 22224 RVA: 0x001D75D0 File Offset: 0x001D57D0
		// (set) Token: 0x060056D1 RID: 22225 RVA: 0x001D75F8 File Offset: 0x001D57F8
		public unsafe Color WireframeColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DrawBase.NativeFieldInfoPtr_WireframeColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DrawBase.NativeFieldInfoPtr_WireframeColor)) = value;
			}
		}

		// Token: 0x1700106B RID: 4203
		// (get) Token: 0x060056D2 RID: 22226 RVA: 0x001D761C File Offset: 0x001D581C
		// (set) Token: 0x060056D3 RID: 22227 RVA: 0x001D7644 File Offset: 0x001D5844
		public unsafe Color ShadededColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DrawBase.NativeFieldInfoPtr_ShadededColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DrawBase.NativeFieldInfoPtr_ShadededColor)) = value;
			}
		}

		// Token: 0x1700106C RID: 4204
		// (get) Token: 0x060056D4 RID: 22228 RVA: 0x001D7668 File Offset: 0x001D5868
		// (set) Token: 0x060056D5 RID: 22229 RVA: 0x001D7690 File Offset: 0x001D5890
		public unsafe bool Wireframe
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DrawBase.NativeFieldInfoPtr_Wireframe);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DrawBase.NativeFieldInfoPtr_Wireframe)) = value;
			}
		}

		// Token: 0x1700106D RID: 4205
		// (get) Token: 0x060056D6 RID: 22230 RVA: 0x001D76B4 File Offset: 0x001D58B4
		// (set) Token: 0x060056D7 RID: 22231 RVA: 0x001D76DC File Offset: 0x001D58DC
		public unsafe ObjectPublicSiPMInIMABInDGDi2InUnique.EnumNPublicSealedvaWiSoFlSm5vUnique Style
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DrawBase.NativeFieldInfoPtr_Style);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DrawBase.NativeFieldInfoPtr_Style)) = value;
			}
		}

		// Token: 0x1700106E RID: 4206
		// (get) Token: 0x060056D8 RID: 22232 RVA: 0x001D7700 File Offset: 0x001D5900
		// (set) Token: 0x060056D9 RID: 22233 RVA: 0x001D7728 File Offset: 0x001D5928
		public unsafe bool DepthTest
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DrawBase.NativeFieldInfoPtr_DepthTest);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DrawBase.NativeFieldInfoPtr_DepthTest)) = value;
			}
		}

		// Token: 0x04004768 RID: 18280
		private static readonly IntPtr NativeFieldInfoPtr_WireframeColor;

		// Token: 0x04004769 RID: 18281
		private static readonly IntPtr NativeFieldInfoPtr_ShadededColor;

		// Token: 0x0400476A RID: 18282
		private static readonly IntPtr NativeFieldInfoPtr_Wireframe;

		// Token: 0x0400476B RID: 18283
		private static readonly IntPtr NativeFieldInfoPtr_Style;

		// Token: 0x0400476C RID: 18284
		private static readonly IntPtr NativeFieldInfoPtr_DepthTest;

		// Token: 0x0400476D RID: 18285
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x0400476E RID: 18286
		private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

		// Token: 0x0400476F RID: 18287
		private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Abstract_Virtual_New_Void_Color_EnumNPublicSealedvaWiSoFlSm5vUnique_Boolean_0;
	}
}
