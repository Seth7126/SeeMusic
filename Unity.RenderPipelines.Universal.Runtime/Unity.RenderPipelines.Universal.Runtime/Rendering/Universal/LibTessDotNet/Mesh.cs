using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.Rendering.Universal.LibTessDotNet
{
	// Token: 0x0200018C RID: 396
	public class Mesh : MeshUtils.Pooled<Mesh>
	{
		// Token: 0x06001833 RID: 6195 RVA: 0x00069ADC File Offset: 0x00067CDC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 740350, RefRangeEnd = 740351, XrefRangeStart = 740303, XrefRangeEnd = 740350, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Mesh()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Mesh>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001834 RID: 6196 RVA: 0x00069B28 File Offset: 0x00067D28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 740351, XrefRangeEnd = 740355, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Mesh.NativeMethodInfoPtr_Reset_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001835 RID: 6197 RVA: 0x00069B78 File Offset: 0x00067D78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 740355, XrefRangeEnd = 740364, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnFree()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Mesh.NativeMethodInfoPtr_OnFree_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001836 RID: 6198 RVA: 0x00069BC8 File Offset: 0x00067DC8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 740368, RefRangeEnd = 740369, XrefRangeStart = 740364, XrefRangeEnd = 740368, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MeshUtils.Edge MakeEdge()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_MakeEdge_Public_Edge_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MeshUtils.Edge>(intPtr3) : null;
		}

		// Token: 0x06001837 RID: 6199 RVA: 0x00069C20 File Offset: 0x00067E20
		[CallerCount(18)]
		[CachedScanResults(RefRangeStart = 740379, RefRangeEnd = 740397, XrefRangeStart = 740369, XrefRangeEnd = 740379, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Splice(MeshUtils.Edge eOrg, MeshUtils.Edge eDst)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(eOrg);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(eDst);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_Splice_Public_Void_Edge_Edge_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001838 RID: 6200 RVA: 0x00069C94 File Offset: 0x00067E94
		[CallerCount(19)]
		[CachedScanResults(RefRangeStart = 740418, RefRangeEnd = 740437, XrefRangeStart = 740397, XrefRangeEnd = 740418, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Delete(MeshUtils.Edge eDel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(eDel);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_Delete_Public_Void_Edge_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001839 RID: 6201 RVA: 0x00069CF0 File Offset: 0x00067EF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 740437, XrefRangeEnd = 740446, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MeshUtils.Edge AddEdgeVertex(MeshUtils.Edge eOrg)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(eOrg);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_AddEdgeVertex_Public_Edge_Edge_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MeshUtils.Edge>(intPtr3) : null;
			}
		}

		// Token: 0x0600183A RID: 6202 RVA: 0x00069D60 File Offset: 0x00067F60
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 740466, RefRangeEnd = 740472, XrefRangeStart = 740446, XrefRangeEnd = 740466, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MeshUtils.Edge SplitEdge(MeshUtils.Edge eOrg)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(eOrg);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_SplitEdge_Public_Edge_Edge_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MeshUtils.Edge>(intPtr3) : null;
			}
		}

		// Token: 0x0600183B RID: 6203 RVA: 0x00069DD0 File Offset: 0x00067FD0
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 740488, RefRangeEnd = 740498, XrefRangeStart = 740472, XrefRangeEnd = 740488, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MeshUtils.Edge Connect(MeshUtils.Edge eOrg, MeshUtils.Edge eDst)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(eOrg);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(eDst);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_Connect_Public_Edge_Edge_Edge_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MeshUtils.Edge>(intPtr3) : null;
		}

		// Token: 0x0600183C RID: 6204 RVA: 0x00069E58 File Offset: 0x00068058
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 740530, RefRangeEnd = 740531, XrefRangeStart = 740498, XrefRangeEnd = 740530, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ZapFace(MeshUtils.Face fZap)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(fZap);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_ZapFace_Public_Void_Face_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600183D RID: 6205 RVA: 0x00069EB4 File Offset: 0x000680B4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 740534, RefRangeEnd = 740535, XrefRangeStart = 740531, XrefRangeEnd = 740534, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MergeConvexFaces(int maxVertsPerFace)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref maxVertsPerFace;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_MergeConvexFaces_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600183E RID: 6206 RVA: 0x00069F08 File Offset: 0x00068108
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 740535, XrefRangeEnd = 740538, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Check()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Mesh.NativeMethodInfoPtr_Check_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600183F RID: 6207 RVA: 0x00069F4C File Offset: 0x0006814C
		// Note: this type is marked as 'beforefieldinit'.
		static Mesh()
		{
			Il2CppClassPointerStore<Mesh>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal.LibTessDotNet", "Mesh");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Mesh>.NativeClassPtr);
			Mesh.NativeFieldInfoPtr__vHead = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Mesh>.NativeClassPtr, "_vHead");
			Mesh.NativeFieldInfoPtr__fHead = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Mesh>.NativeClassPtr, "_fHead");
			Mesh.NativeFieldInfoPtr__eHead = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Mesh>.NativeClassPtr, "_eHead");
			Mesh.NativeFieldInfoPtr__eHeadSym = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Mesh>.NativeClassPtr, "_eHeadSym");
			Mesh.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100665424);
			Mesh.NativeMethodInfoPtr_Reset_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100665425);
			Mesh.NativeMethodInfoPtr_OnFree_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100665426);
			Mesh.NativeMethodInfoPtr_MakeEdge_Public_Edge_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100665427);
			Mesh.NativeMethodInfoPtr_Splice_Public_Void_Edge_Edge_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100665428);
			Mesh.NativeMethodInfoPtr_Delete_Public_Void_Edge_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100665429);
			Mesh.NativeMethodInfoPtr_AddEdgeVertex_Public_Edge_Edge_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100665430);
			Mesh.NativeMethodInfoPtr_SplitEdge_Public_Edge_Edge_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100665431);
			Mesh.NativeMethodInfoPtr_Connect_Public_Edge_Edge_Edge_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100665432);
			Mesh.NativeMethodInfoPtr_ZapFace_Public_Void_Face_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100665433);
			Mesh.NativeMethodInfoPtr_MergeConvexFaces_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100665434);
			Mesh.NativeMethodInfoPtr_Check_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mesh>.NativeClassPtr, 100665435);
		}

		// Token: 0x06001840 RID: 6208 RVA: 0x0006A0BC File Offset: 0x000682BC
		public Mesh(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170008AB RID: 2219
		// (get) Token: 0x06001841 RID: 6209 RVA: 0x0006A0C8 File Offset: 0x000682C8
		// (set) Token: 0x06001842 RID: 6210 RVA: 0x0006A0FC File Offset: 0x000682FC
		public unsafe MeshUtils.Vertex _vHead
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Mesh.NativeFieldInfoPtr__vHead);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MeshUtils.Vertex>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Mesh.NativeFieldInfoPtr__vHead), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008AC RID: 2220
		// (get) Token: 0x06001843 RID: 6211 RVA: 0x0006A124 File Offset: 0x00068324
		// (set) Token: 0x06001844 RID: 6212 RVA: 0x0006A158 File Offset: 0x00068358
		public unsafe MeshUtils.Face _fHead
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Mesh.NativeFieldInfoPtr__fHead);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MeshUtils.Face>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Mesh.NativeFieldInfoPtr__fHead), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008AD RID: 2221
		// (get) Token: 0x06001845 RID: 6213 RVA: 0x0006A180 File Offset: 0x00068380
		// (set) Token: 0x06001846 RID: 6214 RVA: 0x0006A1B4 File Offset: 0x000683B4
		public unsafe MeshUtils.Edge _eHead
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Mesh.NativeFieldInfoPtr__eHead);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MeshUtils.Edge>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Mesh.NativeFieldInfoPtr__eHead), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008AE RID: 2222
		// (get) Token: 0x06001847 RID: 6215 RVA: 0x0006A1DC File Offset: 0x000683DC
		// (set) Token: 0x06001848 RID: 6216 RVA: 0x0006A210 File Offset: 0x00068410
		public unsafe MeshUtils.Edge _eHeadSym
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Mesh.NativeFieldInfoPtr__eHeadSym);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MeshUtils.Edge>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Mesh.NativeFieldInfoPtr__eHeadSym), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400113D RID: 4413
		private static readonly IntPtr NativeFieldInfoPtr__vHead;

		// Token: 0x0400113E RID: 4414
		private static readonly IntPtr NativeFieldInfoPtr__fHead;

		// Token: 0x0400113F RID: 4415
		private static readonly IntPtr NativeFieldInfoPtr__eHead;

		// Token: 0x04001140 RID: 4416
		private static readonly IntPtr NativeFieldInfoPtr__eHeadSym;

		// Token: 0x04001141 RID: 4417
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04001142 RID: 4418
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Virtual_Void_0;

		// Token: 0x04001143 RID: 4419
		private static readonly IntPtr NativeMethodInfoPtr_OnFree_Public_Virtual_Void_0;

		// Token: 0x04001144 RID: 4420
		private static readonly IntPtr NativeMethodInfoPtr_MakeEdge_Public_Edge_0;

		// Token: 0x04001145 RID: 4421
		private static readonly IntPtr NativeMethodInfoPtr_Splice_Public_Void_Edge_Edge_0;

		// Token: 0x04001146 RID: 4422
		private static readonly IntPtr NativeMethodInfoPtr_Delete_Public_Void_Edge_0;

		// Token: 0x04001147 RID: 4423
		private static readonly IntPtr NativeMethodInfoPtr_AddEdgeVertex_Public_Edge_Edge_0;

		// Token: 0x04001148 RID: 4424
		private static readonly IntPtr NativeMethodInfoPtr_SplitEdge_Public_Edge_Edge_0;

		// Token: 0x04001149 RID: 4425
		private static readonly IntPtr NativeMethodInfoPtr_Connect_Public_Edge_Edge_Edge_0;

		// Token: 0x0400114A RID: 4426
		private static readonly IntPtr NativeMethodInfoPtr_ZapFace_Public_Void_Face_0;

		// Token: 0x0400114B RID: 4427
		private static readonly IntPtr NativeMethodInfoPtr_MergeConvexFaces_Public_Void_Int32_0;

		// Token: 0x0400114C RID: 4428
		private static readonly IntPtr NativeMethodInfoPtr_Check_Public_Void_0;
	}
}
