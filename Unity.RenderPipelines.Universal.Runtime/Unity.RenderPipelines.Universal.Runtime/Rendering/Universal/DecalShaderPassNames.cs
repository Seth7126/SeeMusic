using System;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x020000B8 RID: 184
	public static class DecalShaderPassNames : Object
	{
		// Token: 0x06000AD7 RID: 2775 RVA: 0x00032AA4 File Offset: 0x00030CA4
		// Note: this type is marked as 'beforefieldinit'.
		static DecalShaderPassNames()
		{
			Il2CppClassPointerStore<DecalShaderPassNames>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "DecalShaderPassNames");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DecalShaderPassNames>.NativeClassPtr);
			DecalShaderPassNames.NativeFieldInfoPtr_DecalPreview = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalShaderPassNames>.NativeClassPtr, "DecalPreview");
			DecalShaderPassNames.NativeFieldInfoPtr_DBufferProjector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalShaderPassNames>.NativeClassPtr, "DBufferProjector");
			DecalShaderPassNames.NativeFieldInfoPtr_DecalProjectorForwardEmissive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalShaderPassNames>.NativeClassPtr, "DecalProjectorForwardEmissive");
			DecalShaderPassNames.NativeFieldInfoPtr_DecalScreenSpaceProjector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalShaderPassNames>.NativeClassPtr, "DecalScreenSpaceProjector");
			DecalShaderPassNames.NativeFieldInfoPtr_DecalGBufferProjector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalShaderPassNames>.NativeClassPtr, "DecalGBufferProjector");
			DecalShaderPassNames.NativeFieldInfoPtr_DBufferMesh = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalShaderPassNames>.NativeClassPtr, "DBufferMesh");
			DecalShaderPassNames.NativeFieldInfoPtr_DecalMeshForwardEmissive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalShaderPassNames>.NativeClassPtr, "DecalMeshForwardEmissive");
			DecalShaderPassNames.NativeFieldInfoPtr_DecalScreenSpaceMesh = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalShaderPassNames>.NativeClassPtr, "DecalScreenSpaceMesh");
			DecalShaderPassNames.NativeFieldInfoPtr_DecalGBufferMesh = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalShaderPassNames>.NativeClassPtr, "DecalGBufferMesh");
		}

		// Token: 0x06000AD8 RID: 2776 RVA: 0x00003CC3 File Offset: 0x00001EC3
		public DecalShaderPassNames(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170003D4 RID: 980
		// (get) Token: 0x06000AD9 RID: 2777 RVA: 0x00032B88 File Offset: 0x00030D88
		// (set) Token: 0x06000ADA RID: 2778 RVA: 0x00032BA8 File Offset: 0x00030DA8
		public unsafe static string DecalPreview
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DecalShaderPassNames.NativeFieldInfoPtr_DecalPreview, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DecalShaderPassNames.NativeFieldInfoPtr_DecalPreview, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170003D5 RID: 981
		// (get) Token: 0x06000ADB RID: 2779 RVA: 0x00032BC0 File Offset: 0x00030DC0
		// (set) Token: 0x06000ADC RID: 2780 RVA: 0x00032BE0 File Offset: 0x00030DE0
		public unsafe static string DBufferProjector
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DecalShaderPassNames.NativeFieldInfoPtr_DBufferProjector, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DecalShaderPassNames.NativeFieldInfoPtr_DBufferProjector, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170003D6 RID: 982
		// (get) Token: 0x06000ADD RID: 2781 RVA: 0x00032BF8 File Offset: 0x00030DF8
		// (set) Token: 0x06000ADE RID: 2782 RVA: 0x00032C18 File Offset: 0x00030E18
		public unsafe static string DecalProjectorForwardEmissive
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DecalShaderPassNames.NativeFieldInfoPtr_DecalProjectorForwardEmissive, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DecalShaderPassNames.NativeFieldInfoPtr_DecalProjectorForwardEmissive, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170003D7 RID: 983
		// (get) Token: 0x06000ADF RID: 2783 RVA: 0x00032C30 File Offset: 0x00030E30
		// (set) Token: 0x06000AE0 RID: 2784 RVA: 0x00032C50 File Offset: 0x00030E50
		public unsafe static string DecalScreenSpaceProjector
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DecalShaderPassNames.NativeFieldInfoPtr_DecalScreenSpaceProjector, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DecalShaderPassNames.NativeFieldInfoPtr_DecalScreenSpaceProjector, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170003D8 RID: 984
		// (get) Token: 0x06000AE1 RID: 2785 RVA: 0x00032C68 File Offset: 0x00030E68
		// (set) Token: 0x06000AE2 RID: 2786 RVA: 0x00032C88 File Offset: 0x00030E88
		public unsafe static string DecalGBufferProjector
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DecalShaderPassNames.NativeFieldInfoPtr_DecalGBufferProjector, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DecalShaderPassNames.NativeFieldInfoPtr_DecalGBufferProjector, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170003D9 RID: 985
		// (get) Token: 0x06000AE3 RID: 2787 RVA: 0x00032CA0 File Offset: 0x00030EA0
		// (set) Token: 0x06000AE4 RID: 2788 RVA: 0x00032CC0 File Offset: 0x00030EC0
		public unsafe static string DBufferMesh
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DecalShaderPassNames.NativeFieldInfoPtr_DBufferMesh, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DecalShaderPassNames.NativeFieldInfoPtr_DBufferMesh, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170003DA RID: 986
		// (get) Token: 0x06000AE5 RID: 2789 RVA: 0x00032CD8 File Offset: 0x00030ED8
		// (set) Token: 0x06000AE6 RID: 2790 RVA: 0x00032CF8 File Offset: 0x00030EF8
		public unsafe static string DecalMeshForwardEmissive
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DecalShaderPassNames.NativeFieldInfoPtr_DecalMeshForwardEmissive, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DecalShaderPassNames.NativeFieldInfoPtr_DecalMeshForwardEmissive, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170003DB RID: 987
		// (get) Token: 0x06000AE7 RID: 2791 RVA: 0x00032D10 File Offset: 0x00030F10
		// (set) Token: 0x06000AE8 RID: 2792 RVA: 0x00032D30 File Offset: 0x00030F30
		public unsafe static string DecalScreenSpaceMesh
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DecalShaderPassNames.NativeFieldInfoPtr_DecalScreenSpaceMesh, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DecalShaderPassNames.NativeFieldInfoPtr_DecalScreenSpaceMesh, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170003DC RID: 988
		// (get) Token: 0x06000AE9 RID: 2793 RVA: 0x00032D48 File Offset: 0x00030F48
		// (set) Token: 0x06000AEA RID: 2794 RVA: 0x00032D68 File Offset: 0x00030F68
		public unsafe static string DecalGBufferMesh
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DecalShaderPassNames.NativeFieldInfoPtr_DecalGBufferMesh, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DecalShaderPassNames.NativeFieldInfoPtr_DecalGBufferMesh, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x0400080B RID: 2059
		private static readonly IntPtr NativeFieldInfoPtr_DecalPreview;

		// Token: 0x0400080C RID: 2060
		private static readonly IntPtr NativeFieldInfoPtr_DBufferProjector;

		// Token: 0x0400080D RID: 2061
		private static readonly IntPtr NativeFieldInfoPtr_DecalProjectorForwardEmissive;

		// Token: 0x0400080E RID: 2062
		private static readonly IntPtr NativeFieldInfoPtr_DecalScreenSpaceProjector;

		// Token: 0x0400080F RID: 2063
		private static readonly IntPtr NativeFieldInfoPtr_DecalGBufferProjector;

		// Token: 0x04000810 RID: 2064
		private static readonly IntPtr NativeFieldInfoPtr_DBufferMesh;

		// Token: 0x04000811 RID: 2065
		private static readonly IntPtr NativeFieldInfoPtr_DecalMeshForwardEmissive;

		// Token: 0x04000812 RID: 2066
		private static readonly IntPtr NativeFieldInfoPtr_DecalScreenSpaceMesh;

		// Token: 0x04000813 RID: 2067
		private static readonly IntPtr NativeFieldInfoPtr_DecalGBufferMesh;
	}
}
