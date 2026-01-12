using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x0200043F RID: 1087
	[StructLayout(2)]
	public struct CombineInstance
	{
		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x0600145E RID: 5214 RVA: 0x00037E5C File Offset: 0x0003605C
		// (set) Token: 0x06001459 RID: 5209 RVA: 0x00037C9C File Offset: 0x00035E9C
		public unsafe Mesh mesh
		{
			get
			{
				return Mesh.FromInstanceID(this.m_MeshInstanceID);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 769132, RefRangeEnd = 769133, XrefRangeStart = 769127, XrefRangeEnd = 769132, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CombineInstance.NativeMethodInfoPtr_set_mesh_Public_set_Void_Mesh_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x0600145F RID: 5215 RVA: 0x00037E7C File Offset: 0x0003607C
		// (set) Token: 0x0600145A RID: 5210 RVA: 0x00037CE8 File Offset: 0x00035EE8
		public unsafe int subMeshIndex
		{
			get
			{
				return this.m_SubMeshIndex;
			}
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 760509, RefRangeEnd = 760527, XrefRangeStart = 760509, XrefRangeEnd = 760527, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CombineInstance.NativeMethodInfoPtr_set_subMeshIndex_Public_set_Void_Int32_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x06001460 RID: 5216 RVA: 0x00037E94 File Offset: 0x00036094
		// (set) Token: 0x0600145B RID: 5211 RVA: 0x00037D30 File Offset: 0x00035F30
		public unsafe Matrix4x4 transform
		{
			get
			{
				return this.m_Transform;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 769133, RefRangeEnd = 769134, XrefRangeStart = 769133, XrefRangeEnd = 769133, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CombineInstance.NativeMethodInfoPtr_set_transform_Public_set_Void_Matrix4x4_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600145C RID: 5212 RVA: 0x00037D78 File Offset: 0x00035F78
		// Note: this type is marked as 'beforefieldinit'.
		static CombineInstance()
		{
			Il2CppClassPointerStore<CombineInstance>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "CombineInstance");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CombineInstance>.NativeClassPtr);
			CombineInstance.NativeFieldInfoPtr_m_MeshInstanceID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CombineInstance>.NativeClassPtr, "m_MeshInstanceID");
			CombineInstance.NativeFieldInfoPtr_m_SubMeshIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CombineInstance>.NativeClassPtr, "m_SubMeshIndex");
			CombineInstance.NativeFieldInfoPtr_m_Transform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CombineInstance>.NativeClassPtr, "m_Transform");
			CombineInstance.NativeFieldInfoPtr_m_LightmapScaleOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CombineInstance>.NativeClassPtr, "m_LightmapScaleOffset");
			CombineInstance.NativeFieldInfoPtr_m_RealtimeLightmapScaleOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CombineInstance>.NativeClassPtr, "m_RealtimeLightmapScaleOffset");
			CombineInstance.NativeMethodInfoPtr_set_mesh_Public_set_Void_Mesh_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CombineInstance>.NativeClassPtr, 100664465);
			CombineInstance.NativeMethodInfoPtr_set_subMeshIndex_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CombineInstance>.NativeClassPtr, 100664466);
			CombineInstance.NativeMethodInfoPtr_set_transform_Public_set_Void_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CombineInstance>.NativeClassPtr, 100664467);
		}

		// Token: 0x0600145D RID: 5213 RVA: 0x00037E48 File Offset: 0x00036048
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CombineInstance>.NativeClassPtr, ref this));
		}

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x06001461 RID: 5217 RVA: 0x00037EAC File Offset: 0x000360AC
		// (set) Token: 0x06001462 RID: 5218 RVA: 0x00037EC4 File Offset: 0x000360C4
		public Vector4 lightmapScaleOffset
		{
			get
			{
				return this.m_LightmapScaleOffset;
			}
			set
			{
				this.m_LightmapScaleOffset = value;
			}
		}

		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x06001463 RID: 5219 RVA: 0x00037ED0 File Offset: 0x000360D0
		// (set) Token: 0x06001464 RID: 5220 RVA: 0x00037EE8 File Offset: 0x000360E8
		public Vector4 realtimeLightmapScaleOffset
		{
			get
			{
				return this.m_RealtimeLightmapScaleOffset;
			}
			set
			{
				this.m_RealtimeLightmapScaleOffset = value;
			}
		}

		// Token: 0x04000B4B RID: 2891
		private static readonly IntPtr NativeFieldInfoPtr_m_MeshInstanceID;

		// Token: 0x04000B4C RID: 2892
		private static readonly IntPtr NativeFieldInfoPtr_m_SubMeshIndex;

		// Token: 0x04000B4D RID: 2893
		private static readonly IntPtr NativeFieldInfoPtr_m_Transform;

		// Token: 0x04000B4E RID: 2894
		private static readonly IntPtr NativeFieldInfoPtr_m_LightmapScaleOffset;

		// Token: 0x04000B4F RID: 2895
		private static readonly IntPtr NativeFieldInfoPtr_m_RealtimeLightmapScaleOffset;

		// Token: 0x04000B50 RID: 2896
		private static readonly IntPtr NativeMethodInfoPtr_set_mesh_Public_set_Void_Mesh_0;

		// Token: 0x04000B51 RID: 2897
		private static readonly IntPtr NativeMethodInfoPtr_set_subMeshIndex_Public_set_Void_Int32_0;

		// Token: 0x04000B52 RID: 2898
		private static readonly IntPtr NativeMethodInfoPtr_set_transform_Public_set_Void_Matrix4x4_0;

		// Token: 0x04000B53 RID: 2899
		[FieldOffset(0)]
		public int m_MeshInstanceID;

		// Token: 0x04000B54 RID: 2900
		[FieldOffset(4)]
		public int m_SubMeshIndex;

		// Token: 0x04000B55 RID: 2901
		[FieldOffset(8)]
		public Matrix4x4 m_Transform;

		// Token: 0x04000B56 RID: 2902
		[FieldOffset(72)]
		public Vector4 m_LightmapScaleOffset;

		// Token: 0x04000B57 RID: 2903
		[FieldOffset(88)]
		public Vector4 m_RealtimeLightmapScaleOffset;
	}
}
