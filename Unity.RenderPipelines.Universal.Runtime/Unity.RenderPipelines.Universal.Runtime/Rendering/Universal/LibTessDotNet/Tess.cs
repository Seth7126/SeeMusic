using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.Universal.LibTessDotNet
{
	// Token: 0x0200019A RID: 410
	public class Tess : Object
	{
		// Token: 0x0600190F RID: 6415 RVA: 0x0006DA18 File Offset: 0x0006BC18
		[CallerCount(0)]
		public unsafe Tess.ActiveRegion RegionBelow(Tess.ActiveRegion reg)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reg);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tess.NativeMethodInfoPtr_RegionBelow_Private_ActiveRegion_ActiveRegion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Tess.ActiveRegion>(intPtr3) : null;
			}
		}

		// Token: 0x06001910 RID: 6416 RVA: 0x0006DA88 File Offset: 0x0006BC88
		[CallerCount(0)]
		public unsafe Tess.ActiveRegion RegionAbove(Tess.ActiveRegion reg)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reg);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tess.NativeMethodInfoPtr_RegionAbove_Private_ActiveRegion_ActiveRegion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Tess.ActiveRegion>(intPtr3) : null;
			}
		}

		// Token: 0x06001911 RID: 6417 RVA: 0x0006DAF8 File Offset: 0x0006BCF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 740833, XrefRangeEnd = 740836, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool EdgeLeq(Tess.ActiveRegion reg1, Tess.ActiveRegion reg2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reg1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(reg2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tess.NativeMethodInfoPtr_EdgeLeq_Private_Boolean_ActiveRegion_ActiveRegion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001912 RID: 6418 RVA: 0x0006DB78 File Offset: 0x0006BD78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 740836, XrefRangeEnd = 740841, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DeleteRegion(Tess.ActiveRegion reg)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reg);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tess.NativeMethodInfoPtr_DeleteRegion_Private_Void_ActiveRegion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001913 RID: 6419 RVA: 0x0006DBD4 File Offset: 0x0006BDD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 740841, XrefRangeEnd = 740845, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FixUpperEdge(Tess.ActiveRegion reg, MeshUtils.Edge newEdge)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reg);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(newEdge);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tess.NativeMethodInfoPtr_FixUpperEdge_Private_Void_ActiveRegion_Edge_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001914 RID: 6420 RVA: 0x0006DC48 File Offset: 0x0006BE48
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 740849, RefRangeEnd = 740853, XrefRangeStart = 740845, XrefRangeEnd = 740849, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Tess.ActiveRegion TopLeftRegion(Tess.ActiveRegion reg)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reg);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tess.NativeMethodInfoPtr_TopLeftRegion_Private_ActiveRegion_ActiveRegion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Tess.ActiveRegion>(intPtr3) : null;
			}
		}

		// Token: 0x06001915 RID: 6421 RVA: 0x0006DCB8 File Offset: 0x0006BEB8
		[CallerCount(0)]
		public unsafe Tess.ActiveRegion TopRightRegion(Tess.ActiveRegion reg)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reg);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tess.NativeMethodInfoPtr_TopRightRegion_Private_ActiveRegion_ActiveRegion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Tess.ActiveRegion>(intPtr3) : null;
			}
		}

		// Token: 0x06001916 RID: 6422 RVA: 0x0006DD28 File Offset: 0x0006BF28
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 740863, RefRangeEnd = 740865, XrefRangeStart = 740853, XrefRangeEnd = 740863, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Tess.ActiveRegion AddRegionBelow(Tess.ActiveRegion regAbove, MeshUtils.Edge eNewUp)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(regAbove);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(eNewUp);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tess.NativeMethodInfoPtr_AddRegionBelow_Private_ActiveRegion_ActiveRegion_Edge_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Tess.ActiveRegion>(intPtr3) : null;
		}

		// Token: 0x06001917 RID: 6423 RVA: 0x0006DDB0 File Offset: 0x0006BFB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 740865, XrefRangeEnd = 740866, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ComputeWinding(Tess.ActiveRegion reg)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reg);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tess.NativeMethodInfoPtr_ComputeWinding_Private_Void_ActiveRegion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001918 RID: 6424 RVA: 0x0006DE0C File Offset: 0x0006C00C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 740872, RefRangeEnd = 740874, XrefRangeStart = 740866, XrefRangeEnd = 740872, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FinishRegion(Tess.ActiveRegion reg)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reg);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tess.NativeMethodInfoPtr_FinishRegion_Private_Void_ActiveRegion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001919 RID: 6425 RVA: 0x0006DE68 File Offset: 0x0006C068
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 740883, RefRangeEnd = 740889, XrefRangeStart = 740874, XrefRangeEnd = 740883, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MeshUtils.Edge FinishLeftRegions(Tess.ActiveRegion regFirst, Tess.ActiveRegion regLast)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(regFirst);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(regLast);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tess.NativeMethodInfoPtr_FinishLeftRegions_Private_Edge_ActiveRegion_ActiveRegion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MeshUtils.Edge>(intPtr3) : null;
		}

		// Token: 0x0600191A RID: 6426 RVA: 0x0006DEF0 File Offset: 0x0006C0F0
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 740910, RefRangeEnd = 740916, XrefRangeStart = 740889, XrefRangeEnd = 740910, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddRightEdges(Tess.ActiveRegion regUp, MeshUtils.Edge eFirst, MeshUtils.Edge eLast, MeshUtils.Edge eTopLeft, bool cleanUp)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(regUp);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(eFirst);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(eLast);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(eTopLeft);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cleanUp;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tess.NativeMethodInfoPtr_AddRightEdges_Private_Void_ActiveRegion_Edge_Edge_Edge_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600191B RID: 6427 RVA: 0x0006DFA4 File Offset: 0x0006C1A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 740916, XrefRangeEnd = 740918, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SpliceMergeVertices(MeshUtils.Edge e1, MeshUtils.Edge e2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(e2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tess.NativeMethodInfoPtr_SpliceMergeVertices_Private_Void_Edge_Edge_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600191C RID: 6428 RVA: 0x0006E018 File Offset: 0x0006C218
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 740924, RefRangeEnd = 740926, XrefRangeStart = 740918, XrefRangeEnd = 740924, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void VertexWeights(MeshUtils.Vertex isect, MeshUtils.Vertex org, MeshUtils.Vertex dst, out float w0, out float w1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(isect);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(org);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dst);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &w0;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &w1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tess.NativeMethodInfoPtr_VertexWeights_Private_Void_Vertex_Vertex_Vertex_byref_Single_byref_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600191D RID: 6429 RVA: 0x0006E0CC File Offset: 0x0006C2CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 740926, XrefRangeEnd = 740947, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetIntersectData(MeshUtils.Vertex isect, MeshUtils.Vertex orgUp, MeshUtils.Vertex dstUp, MeshUtils.Vertex orgLo, MeshUtils.Vertex dstLo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(isect);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(orgUp);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dstUp);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(orgLo);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dstLo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tess.NativeMethodInfoPtr_GetIntersectData_Private_Void_Vertex_Vertex_Vertex_Vertex_Vertex_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600191E RID: 6430 RVA: 0x0006E188 File Offset: 0x0006C388
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 740956, RefRangeEnd = 740957, XrefRangeStart = 740947, XrefRangeEnd = 740956, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CheckForRightSplice(Tess.ActiveRegion regUp)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(regUp);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tess.NativeMethodInfoPtr_CheckForRightSplice_Private_Boolean_ActiveRegion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600191F RID: 6431 RVA: 0x0006E1F0 File Offset: 0x0006C3F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 740961, RefRangeEnd = 740962, XrefRangeStart = 740957, XrefRangeEnd = 740961, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CheckForLeftSplice(Tess.ActiveRegion regUp)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(regUp);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tess.NativeMethodInfoPtr_CheckForLeftSplice_Private_Boolean_ActiveRegion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001920 RID: 6432 RVA: 0x0006E258 File Offset: 0x0006C458
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 740970, RefRangeEnd = 740973, XrefRangeStart = 740962, XrefRangeEnd = 740970, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CheckForIntersect(Tess.ActiveRegion regUp)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(regUp);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tess.NativeMethodInfoPtr_CheckForIntersect_Private_Boolean_ActiveRegion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001921 RID: 6433 RVA: 0x0006E2C0 File Offset: 0x0006C4C0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 740987, RefRangeEnd = 740989, XrefRangeStart = 740973, XrefRangeEnd = 740987, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WalkDirtyRegions(Tess.ActiveRegion regUp)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(regUp);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tess.NativeMethodInfoPtr_WalkDirtyRegions_Private_Void_ActiveRegion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001922 RID: 6434 RVA: 0x0006E31C File Offset: 0x0006C51C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 740989, XrefRangeEnd = 740996, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ConnectRightVertex(Tess.ActiveRegion regUp, MeshUtils.Edge eBottomLeft)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(regUp);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(eBottomLeft);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tess.NativeMethodInfoPtr_ConnectRightVertex_Private_Void_ActiveRegion_Edge_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001923 RID: 6435 RVA: 0x0006E390 File Offset: 0x0006C590
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 740996, XrefRangeEnd = 741015, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ConnectLeftDegenerate(Tess.ActiveRegion regUp, MeshUtils.Vertex vEvent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(regUp);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(vEvent);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tess.NativeMethodInfoPtr_ConnectLeftDegenerate_Private_Void_ActiveRegion_Vertex_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001924 RID: 6436 RVA: 0x0006E404 File Offset: 0x0006C604
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 741034, RefRangeEnd = 741035, XrefRangeStart = 741015, XrefRangeEnd = 741034, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ConnectLeftVertex(MeshUtils.Vertex vEvent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(vEvent);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tess.NativeMethodInfoPtr_ConnectLeftVertex_Private_Void_Vertex_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001925 RID: 6437 RVA: 0x0006E460 File Offset: 0x0006C660
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 741040, RefRangeEnd = 741045, XrefRangeStart = 741035, XrefRangeEnd = 741040, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SweepEvent(MeshUtils.Vertex vEvent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(vEvent);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tess.NativeMethodInfoPtr_SweepEvent_Private_Void_Vertex_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001926 RID: 6438 RVA: 0x0006E4BC File Offset: 0x0006C6BC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 741060, RefRangeEnd = 741064, XrefRangeStart = 741045, XrefRangeEnd = 741060, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddSentinel(float smin, float smax, float t)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref smin;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref smax;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref t;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tess.NativeMethodInfoPtr_AddSentinel_Private_Void_Single_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001927 RID: 6439 RVA: 0x0006E538 File Offset: 0x0006C738
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 741064, XrefRangeEnd = 741079, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitEdgeDict()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tess.NativeMethodInfoPtr_InitEdgeDict_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001928 RID: 6440 RVA: 0x0006E57C File Offset: 0x0006C77C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 741079, XrefRangeEnd = 741090, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DoneEdgeDict()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tess.NativeMethodInfoPtr_DoneEdgeDict_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001929 RID: 6441 RVA: 0x0006E5C0 File Offset: 0x0006C7C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 741090, XrefRangeEnd = 741094, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveDegenerateEdges()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tess.NativeMethodInfoPtr_RemoveDegenerateEdges_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600192A RID: 6442 RVA: 0x0006E604 File Offset: 0x0006C804
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 741125, RefRangeEnd = 741126, XrefRangeStart = 741094, XrefRangeEnd = 741125, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitPriorityQ()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tess.NativeMethodInfoPtr_InitPriorityQ_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600192B RID: 6443 RVA: 0x0006E648 File Offset: 0x0006C848
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 601519, RefRangeEnd = 601520, XrefRangeStart = 601519, XrefRangeEnd = 601520, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DonePriorityQ()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tess.NativeMethodInfoPtr_DonePriorityQ_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600192C RID: 6444 RVA: 0x0006E68C File Offset: 0x0006C88C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 741128, RefRangeEnd = 741130, XrefRangeStart = 741126, XrefRangeEnd = 741128, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveDegenerateFaces()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tess.NativeMethodInfoPtr_RemoveDegenerateFaces_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600192D RID: 6445 RVA: 0x0006E6D0 File Offset: 0x0006C8D0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 741234, RefRangeEnd = 741235, XrefRangeStart = 741130, XrefRangeEnd = 741234, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ComputeInterior()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tess.NativeMethodInfoPtr_ComputeInterior_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000902 RID: 2306
		// (get) Token: 0x0600192E RID: 6446 RVA: 0x0006E714 File Offset: 0x0006C914
		// (set) Token: 0x0600192F RID: 6447 RVA: 0x0006E764 File Offset: 0x0006C964
		public unsafe Vec3 Normal
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tess.NativeMethodInfoPtr_get_Normal_Public_get_Vec3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tess.NativeMethodInfoPtr_set_Normal_Public_set_Void_Vec3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000903 RID: 2307
		// (get) Token: 0x06001930 RID: 6448 RVA: 0x0006E7B8 File Offset: 0x0006C9B8
		public unsafe Il2CppReferenceArray<ContourVertex> Vertices
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tess.NativeMethodInfoPtr_get_Vertices_Public_get_Il2CppReferenceArray_1_ContourVertex_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ContourVertex>>(intPtr3) : null;
			}
		}

		// Token: 0x17000904 RID: 2308
		// (get) Token: 0x06001931 RID: 6449 RVA: 0x0006E810 File Offset: 0x0006CA10
		public unsafe int VertexCount
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tess.NativeMethodInfoPtr_get_VertexCount_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000905 RID: 2309
		// (get) Token: 0x06001932 RID: 6450 RVA: 0x0006E860 File Offset: 0x0006CA60
		public unsafe Il2CppStructArray<int> Elements
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tess.NativeMethodInfoPtr_get_Elements_Public_get_Il2CppStructArray_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr3) : null;
			}
		}

		// Token: 0x17000906 RID: 2310
		// (get) Token: 0x06001933 RID: 6451 RVA: 0x0006E8B8 File Offset: 0x0006CAB8
		public unsafe int ElementCount
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tess.NativeMethodInfoPtr_get_ElementCount_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001934 RID: 6452 RVA: 0x0006E908 File Offset: 0x0006CB08
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 741243, RefRangeEnd = 741244, XrefRangeStart = 741235, XrefRangeEnd = 741243, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Tess()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Tess>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tess.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001935 RID: 6453 RVA: 0x0006E954 File Offset: 0x0006CB54
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 741289, RefRangeEnd = 741290, XrefRangeStart = 741244, XrefRangeEnd = 741289, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ComputeNormal(ref Vec3 norm)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &norm;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tess.NativeMethodInfoPtr_ComputeNormal_Private_Void_byref_Vec3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001936 RID: 6454 RVA: 0x0006E9AC File Offset: 0x0006CBAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 741290, XrefRangeEnd = 741296, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckOrientation()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tess.NativeMethodInfoPtr_CheckOrientation_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001937 RID: 6455 RVA: 0x0006E9F0 File Offset: 0x0006CBF0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 741326, RefRangeEnd = 741327, XrefRangeStart = 741296, XrefRangeEnd = 741326, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ProjectPolygon()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tess.NativeMethodInfoPtr_ProjectPolygon_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001938 RID: 6456 RVA: 0x0006EA34 File Offset: 0x0006CC34
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 741337, RefRangeEnd = 741339, XrefRangeStart = 741327, XrefRangeEnd = 741337, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TessellateMonoRegion(MeshUtils.Face face)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(face);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tess.NativeMethodInfoPtr_TessellateMonoRegion_Private_Void_Face_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001939 RID: 6457 RVA: 0x0006EA90 File Offset: 0x0006CC90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 741339, XrefRangeEnd = 741341, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TessellateInterior()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tess.NativeMethodInfoPtr_TessellateInterior_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600193A RID: 6458 RVA: 0x0006EAD4 File Offset: 0x0006CCD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 741341, XrefRangeEnd = 741343, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DiscardExterior()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tess.NativeMethodInfoPtr_DiscardExterior_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600193B RID: 6459 RVA: 0x0006EB18 File Offset: 0x0006CD18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 741343, XrefRangeEnd = 741347, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetWindingNumber(int value, bool keepOnlyBoundary)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keepOnlyBoundary;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tess.NativeMethodInfoPtr_SetWindingNumber_Private_Void_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600193C RID: 6460 RVA: 0x0006EB80 File Offset: 0x0006CD80
		[CallerCount(0)]
		public unsafe int GetNeighbourFace(MeshUtils.Edge edge)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(edge);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tess.NativeMethodInfoPtr_GetNeighbourFace_Private_Int32_Edge_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600193D RID: 6461 RVA: 0x0006EBE8 File Offset: 0x0006CDE8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 741369, RefRangeEnd = 741370, XrefRangeStart = 741347, XrefRangeEnd = 741369, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OutputPolymesh(ElementType elementType, int polySize)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref elementType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref polySize;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tess.NativeMethodInfoPtr_OutputPolymesh_Private_Void_ElementType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600193E RID: 6462 RVA: 0x0006EC50 File Offset: 0x0006CE50
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 741381, RefRangeEnd = 741382, XrefRangeStart = 741370, XrefRangeEnd = 741381, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OutputContours()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tess.NativeMethodInfoPtr_OutputContours_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600193F RID: 6463 RVA: 0x0006EC94 File Offset: 0x0006CE94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 741382, XrefRangeEnd = 741383, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float SignedArea(Il2CppReferenceArray<ContourVertex> vertices)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(vertices);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tess.NativeMethodInfoPtr_SignedArea_Private_Single_Il2CppReferenceArray_1_ContourVertex_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001940 RID: 6464 RVA: 0x0006ECFC File Offset: 0x0006CEFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 741383, XrefRangeEnd = 741384, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddContour(Il2CppReferenceArray<ContourVertex> vertices)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(vertices);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tess.NativeMethodInfoPtr_AddContour_Public_Void_Il2CppReferenceArray_1_ContourVertex_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001941 RID: 6465 RVA: 0x0006ED58 File Offset: 0x0006CF58
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 741400, RefRangeEnd = 741402, XrefRangeStart = 741384, XrefRangeEnd = 741400, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddContour(Il2CppReferenceArray<ContourVertex> vertices, ContourOrientation forceOrientation)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(vertices);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref forceOrientation;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tess.NativeMethodInfoPtr_AddContour_Public_Void_Il2CppReferenceArray_1_ContourVertex_ContourOrientation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001942 RID: 6466 RVA: 0x0006EDC4 File Offset: 0x0006CFC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 741402, XrefRangeEnd = 741403, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Tessellate(WindingRule windingRule, ElementType elementType, int polySize)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref windingRule;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementType;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref polySize;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tess.NativeMethodInfoPtr_Tessellate_Public_Void_WindingRule_ElementType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001943 RID: 6467 RVA: 0x0006EE40 File Offset: 0x0006D040
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 741424, RefRangeEnd = 741426, XrefRangeStart = 741403, XrefRangeEnd = 741424, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Tessellate(WindingRule windingRule, ElementType elementType, int polySize, CombineCallback combineCallback)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref windingRule;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementType;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref polySize;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(combineCallback);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tess.NativeMethodInfoPtr_Tessellate_Public_Void_WindingRule_ElementType_Int32_CombineCallback_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001944 RID: 6468 RVA: 0x0006EED4 File Offset: 0x0006D0D4
		// Note: this type is marked as 'beforefieldinit'.
		static Tess()
		{
			Il2CppClassPointerStore<Tess>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal.LibTessDotNet", "Tess");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Tess>.NativeClassPtr);
			Tess.NativeFieldInfoPtr__mesh = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tess>.NativeClassPtr, "_mesh");
			Tess.NativeFieldInfoPtr__normal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tess>.NativeClassPtr, "_normal");
			Tess.NativeFieldInfoPtr__sUnit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tess>.NativeClassPtr, "_sUnit");
			Tess.NativeFieldInfoPtr__tUnit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tess>.NativeClassPtr, "_tUnit");
			Tess.NativeFieldInfoPtr__bminX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tess>.NativeClassPtr, "_bminX");
			Tess.NativeFieldInfoPtr__bminY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tess>.NativeClassPtr, "_bminY");
			Tess.NativeFieldInfoPtr__bmaxX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tess>.NativeClassPtr, "_bmaxX");
			Tess.NativeFieldInfoPtr__bmaxY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tess>.NativeClassPtr, "_bmaxY");
			Tess.NativeFieldInfoPtr__windingRule = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tess>.NativeClassPtr, "_windingRule");
			Tess.NativeFieldInfoPtr__dict = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tess>.NativeClassPtr, "_dict");
			Tess.NativeFieldInfoPtr__pq = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tess>.NativeClassPtr, "_pq");
			Tess.NativeFieldInfoPtr__event = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tess>.NativeClassPtr, "_event");
			Tess.NativeFieldInfoPtr__combineCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tess>.NativeClassPtr, "_combineCallback");
			Tess.NativeFieldInfoPtr__vertices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tess>.NativeClassPtr, "_vertices");
			Tess.NativeFieldInfoPtr__vertexCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tess>.NativeClassPtr, "_vertexCount");
			Tess.NativeFieldInfoPtr__elements = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tess>.NativeClassPtr, "_elements");
			Tess.NativeFieldInfoPtr__elementCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tess>.NativeClassPtr, "_elementCount");
			Tess.NativeFieldInfoPtr_SUnitX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tess>.NativeClassPtr, "SUnitX");
			Tess.NativeFieldInfoPtr_SUnitY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tess>.NativeClassPtr, "SUnitY");
			Tess.NativeFieldInfoPtr_SentinelCoord = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tess>.NativeClassPtr, "SentinelCoord");
			Tess.NativeFieldInfoPtr_NoEmptyPolygons = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tess>.NativeClassPtr, "NoEmptyPolygons");
			Tess.NativeFieldInfoPtr_UsePooling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tess>.NativeClassPtr, "UsePooling");
			Tess.NativeMethodInfoPtr_RegionBelow_Private_ActiveRegion_ActiveRegion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tess>.NativeClassPtr, 100665508);
			Tess.NativeMethodInfoPtr_RegionAbove_Private_ActiveRegion_ActiveRegion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tess>.NativeClassPtr, 100665509);
			Tess.NativeMethodInfoPtr_EdgeLeq_Private_Boolean_ActiveRegion_ActiveRegion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tess>.NativeClassPtr, 100665510);
			Tess.NativeMethodInfoPtr_DeleteRegion_Private_Void_ActiveRegion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tess>.NativeClassPtr, 100665511);
			Tess.NativeMethodInfoPtr_FixUpperEdge_Private_Void_ActiveRegion_Edge_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tess>.NativeClassPtr, 100665512);
			Tess.NativeMethodInfoPtr_TopLeftRegion_Private_ActiveRegion_ActiveRegion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tess>.NativeClassPtr, 100665513);
			Tess.NativeMethodInfoPtr_TopRightRegion_Private_ActiveRegion_ActiveRegion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tess>.NativeClassPtr, 100665514);
			Tess.NativeMethodInfoPtr_AddRegionBelow_Private_ActiveRegion_ActiveRegion_Edge_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tess>.NativeClassPtr, 100665515);
			Tess.NativeMethodInfoPtr_ComputeWinding_Private_Void_ActiveRegion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tess>.NativeClassPtr, 100665516);
			Tess.NativeMethodInfoPtr_FinishRegion_Private_Void_ActiveRegion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tess>.NativeClassPtr, 100665517);
			Tess.NativeMethodInfoPtr_FinishLeftRegions_Private_Edge_ActiveRegion_ActiveRegion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tess>.NativeClassPtr, 100665518);
			Tess.NativeMethodInfoPtr_AddRightEdges_Private_Void_ActiveRegion_Edge_Edge_Edge_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tess>.NativeClassPtr, 100665519);
			Tess.NativeMethodInfoPtr_SpliceMergeVertices_Private_Void_Edge_Edge_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tess>.NativeClassPtr, 100665520);
			Tess.NativeMethodInfoPtr_VertexWeights_Private_Void_Vertex_Vertex_Vertex_byref_Single_byref_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tess>.NativeClassPtr, 100665521);
			Tess.NativeMethodInfoPtr_GetIntersectData_Private_Void_Vertex_Vertex_Vertex_Vertex_Vertex_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tess>.NativeClassPtr, 100665522);
			Tess.NativeMethodInfoPtr_CheckForRightSplice_Private_Boolean_ActiveRegion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tess>.NativeClassPtr, 100665523);
			Tess.NativeMethodInfoPtr_CheckForLeftSplice_Private_Boolean_ActiveRegion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tess>.NativeClassPtr, 100665524);
			Tess.NativeMethodInfoPtr_CheckForIntersect_Private_Boolean_ActiveRegion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tess>.NativeClassPtr, 100665525);
			Tess.NativeMethodInfoPtr_WalkDirtyRegions_Private_Void_ActiveRegion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tess>.NativeClassPtr, 100665526);
			Tess.NativeMethodInfoPtr_ConnectRightVertex_Private_Void_ActiveRegion_Edge_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tess>.NativeClassPtr, 100665527);
			Tess.NativeMethodInfoPtr_ConnectLeftDegenerate_Private_Void_ActiveRegion_Vertex_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tess>.NativeClassPtr, 100665528);
			Tess.NativeMethodInfoPtr_ConnectLeftVertex_Private_Void_Vertex_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tess>.NativeClassPtr, 100665529);
			Tess.NativeMethodInfoPtr_SweepEvent_Private_Void_Vertex_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tess>.NativeClassPtr, 100665530);
			Tess.NativeMethodInfoPtr_AddSentinel_Private_Void_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tess>.NativeClassPtr, 100665531);
			Tess.NativeMethodInfoPtr_InitEdgeDict_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tess>.NativeClassPtr, 100665532);
			Tess.NativeMethodInfoPtr_DoneEdgeDict_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tess>.NativeClassPtr, 100665533);
			Tess.NativeMethodInfoPtr_RemoveDegenerateEdges_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tess>.NativeClassPtr, 100665534);
			Tess.NativeMethodInfoPtr_InitPriorityQ_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tess>.NativeClassPtr, 100665535);
			Tess.NativeMethodInfoPtr_DonePriorityQ_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tess>.NativeClassPtr, 100665536);
			Tess.NativeMethodInfoPtr_RemoveDegenerateFaces_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tess>.NativeClassPtr, 100665537);
			Tess.NativeMethodInfoPtr_ComputeInterior_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tess>.NativeClassPtr, 100665538);
			Tess.NativeMethodInfoPtr_get_Normal_Public_get_Vec3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tess>.NativeClassPtr, 100665539);
			Tess.NativeMethodInfoPtr_set_Normal_Public_set_Void_Vec3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tess>.NativeClassPtr, 100665540);
			Tess.NativeMethodInfoPtr_get_Vertices_Public_get_Il2CppReferenceArray_1_ContourVertex_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tess>.NativeClassPtr, 100665541);
			Tess.NativeMethodInfoPtr_get_VertexCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tess>.NativeClassPtr, 100665542);
			Tess.NativeMethodInfoPtr_get_Elements_Public_get_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tess>.NativeClassPtr, 100665543);
			Tess.NativeMethodInfoPtr_get_ElementCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tess>.NativeClassPtr, 100665544);
			Tess.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tess>.NativeClassPtr, 100665545);
			Tess.NativeMethodInfoPtr_ComputeNormal_Private_Void_byref_Vec3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tess>.NativeClassPtr, 100665546);
			Tess.NativeMethodInfoPtr_CheckOrientation_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tess>.NativeClassPtr, 100665547);
			Tess.NativeMethodInfoPtr_ProjectPolygon_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tess>.NativeClassPtr, 100665548);
			Tess.NativeMethodInfoPtr_TessellateMonoRegion_Private_Void_Face_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tess>.NativeClassPtr, 100665549);
			Tess.NativeMethodInfoPtr_TessellateInterior_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tess>.NativeClassPtr, 100665550);
			Tess.NativeMethodInfoPtr_DiscardExterior_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tess>.NativeClassPtr, 100665551);
			Tess.NativeMethodInfoPtr_SetWindingNumber_Private_Void_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tess>.NativeClassPtr, 100665552);
			Tess.NativeMethodInfoPtr_GetNeighbourFace_Private_Int32_Edge_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tess>.NativeClassPtr, 100665553);
			Tess.NativeMethodInfoPtr_OutputPolymesh_Private_Void_ElementType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tess>.NativeClassPtr, 100665554);
			Tess.NativeMethodInfoPtr_OutputContours_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tess>.NativeClassPtr, 100665555);
			Tess.NativeMethodInfoPtr_SignedArea_Private_Single_Il2CppReferenceArray_1_ContourVertex_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tess>.NativeClassPtr, 100665556);
			Tess.NativeMethodInfoPtr_AddContour_Public_Void_Il2CppReferenceArray_1_ContourVertex_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tess>.NativeClassPtr, 100665557);
			Tess.NativeMethodInfoPtr_AddContour_Public_Void_Il2CppReferenceArray_1_ContourVertex_ContourOrientation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tess>.NativeClassPtr, 100665558);
			Tess.NativeMethodInfoPtr_Tessellate_Public_Void_WindingRule_ElementType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tess>.NativeClassPtr, 100665559);
			Tess.NativeMethodInfoPtr_Tessellate_Public_Void_WindingRule_ElementType_Int32_CombineCallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tess>.NativeClassPtr, 100665560);
		}

		// Token: 0x06001945 RID: 6469 RVA: 0x00003CC3 File Offset: 0x00001EC3
		public Tess(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170008EC RID: 2284
		// (get) Token: 0x06001946 RID: 6470 RVA: 0x0006F4E0 File Offset: 0x0006D6E0
		// (set) Token: 0x06001947 RID: 6471 RVA: 0x0006F514 File Offset: 0x0006D714
		public unsafe Mesh _mesh
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tess.NativeFieldInfoPtr__mesh);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Mesh>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tess.NativeFieldInfoPtr__mesh), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008ED RID: 2285
		// (get) Token: 0x06001948 RID: 6472 RVA: 0x0006F53C File Offset: 0x0006D73C
		// (set) Token: 0x06001949 RID: 6473 RVA: 0x0006F564 File Offset: 0x0006D764
		public unsafe Vec3 _normal
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tess.NativeFieldInfoPtr__normal);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tess.NativeFieldInfoPtr__normal)) = value;
			}
		}

		// Token: 0x170008EE RID: 2286
		// (get) Token: 0x0600194A RID: 6474 RVA: 0x0006F588 File Offset: 0x0006D788
		// (set) Token: 0x0600194B RID: 6475 RVA: 0x0006F5B0 File Offset: 0x0006D7B0
		public unsafe Vec3 _sUnit
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tess.NativeFieldInfoPtr__sUnit);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tess.NativeFieldInfoPtr__sUnit)) = value;
			}
		}

		// Token: 0x170008EF RID: 2287
		// (get) Token: 0x0600194C RID: 6476 RVA: 0x0006F5D4 File Offset: 0x0006D7D4
		// (set) Token: 0x0600194D RID: 6477 RVA: 0x0006F5FC File Offset: 0x0006D7FC
		public unsafe Vec3 _tUnit
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tess.NativeFieldInfoPtr__tUnit);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tess.NativeFieldInfoPtr__tUnit)) = value;
			}
		}

		// Token: 0x170008F0 RID: 2288
		// (get) Token: 0x0600194E RID: 6478 RVA: 0x0006F620 File Offset: 0x0006D820
		// (set) Token: 0x0600194F RID: 6479 RVA: 0x0006F648 File Offset: 0x0006D848
		public unsafe float _bminX
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tess.NativeFieldInfoPtr__bminX);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tess.NativeFieldInfoPtr__bminX)) = value;
			}
		}

		// Token: 0x170008F1 RID: 2289
		// (get) Token: 0x06001950 RID: 6480 RVA: 0x0006F66C File Offset: 0x0006D86C
		// (set) Token: 0x06001951 RID: 6481 RVA: 0x0006F694 File Offset: 0x0006D894
		public unsafe float _bminY
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tess.NativeFieldInfoPtr__bminY);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tess.NativeFieldInfoPtr__bminY)) = value;
			}
		}

		// Token: 0x170008F2 RID: 2290
		// (get) Token: 0x06001952 RID: 6482 RVA: 0x0006F6B8 File Offset: 0x0006D8B8
		// (set) Token: 0x06001953 RID: 6483 RVA: 0x0006F6E0 File Offset: 0x0006D8E0
		public unsafe float _bmaxX
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tess.NativeFieldInfoPtr__bmaxX);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tess.NativeFieldInfoPtr__bmaxX)) = value;
			}
		}

		// Token: 0x170008F3 RID: 2291
		// (get) Token: 0x06001954 RID: 6484 RVA: 0x0006F704 File Offset: 0x0006D904
		// (set) Token: 0x06001955 RID: 6485 RVA: 0x0006F72C File Offset: 0x0006D92C
		public unsafe float _bmaxY
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tess.NativeFieldInfoPtr__bmaxY);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tess.NativeFieldInfoPtr__bmaxY)) = value;
			}
		}

		// Token: 0x170008F4 RID: 2292
		// (get) Token: 0x06001956 RID: 6486 RVA: 0x0006F750 File Offset: 0x0006D950
		// (set) Token: 0x06001957 RID: 6487 RVA: 0x0006F778 File Offset: 0x0006D978
		public unsafe WindingRule _windingRule
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tess.NativeFieldInfoPtr__windingRule);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tess.NativeFieldInfoPtr__windingRule)) = value;
			}
		}

		// Token: 0x170008F5 RID: 2293
		// (get) Token: 0x06001958 RID: 6488 RVA: 0x0006F79C File Offset: 0x0006D99C
		// (set) Token: 0x06001959 RID: 6489 RVA: 0x0006F7D0 File Offset: 0x0006D9D0
		public unsafe Dict<Tess.ActiveRegion> _dict
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tess.NativeFieldInfoPtr__dict);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dict<Tess.ActiveRegion>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tess.NativeFieldInfoPtr__dict), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008F6 RID: 2294
		// (get) Token: 0x0600195A RID: 6490 RVA: 0x0006F7F8 File Offset: 0x0006D9F8
		// (set) Token: 0x0600195B RID: 6491 RVA: 0x0006F82C File Offset: 0x0006DA2C
		public unsafe PriorityQueue<MeshUtils.Vertex> _pq
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tess.NativeFieldInfoPtr__pq);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PriorityQueue<MeshUtils.Vertex>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tess.NativeFieldInfoPtr__pq), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008F7 RID: 2295
		// (get) Token: 0x0600195C RID: 6492 RVA: 0x0006F854 File Offset: 0x0006DA54
		// (set) Token: 0x0600195D RID: 6493 RVA: 0x0006F888 File Offset: 0x0006DA88
		public unsafe MeshUtils.Vertex _event
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tess.NativeFieldInfoPtr__event);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MeshUtils.Vertex>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tess.NativeFieldInfoPtr__event), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008F8 RID: 2296
		// (get) Token: 0x0600195E RID: 6494 RVA: 0x0006F8B0 File Offset: 0x0006DAB0
		// (set) Token: 0x0600195F RID: 6495 RVA: 0x0006F8E4 File Offset: 0x0006DAE4
		public unsafe CombineCallback _combineCallback
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tess.NativeFieldInfoPtr__combineCallback);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CombineCallback>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tess.NativeFieldInfoPtr__combineCallback), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008F9 RID: 2297
		// (get) Token: 0x06001960 RID: 6496 RVA: 0x0006F90C File Offset: 0x0006DB0C
		// (set) Token: 0x06001961 RID: 6497 RVA: 0x0006F940 File Offset: 0x0006DB40
		public unsafe Il2CppReferenceArray<ContourVertex> _vertices
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tess.NativeFieldInfoPtr__vertices);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ContourVertex>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tess.NativeFieldInfoPtr__vertices), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008FA RID: 2298
		// (get) Token: 0x06001962 RID: 6498 RVA: 0x0006F968 File Offset: 0x0006DB68
		// (set) Token: 0x06001963 RID: 6499 RVA: 0x0006F990 File Offset: 0x0006DB90
		public unsafe int _vertexCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tess.NativeFieldInfoPtr__vertexCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tess.NativeFieldInfoPtr__vertexCount)) = value;
			}
		}

		// Token: 0x170008FB RID: 2299
		// (get) Token: 0x06001964 RID: 6500 RVA: 0x0006F9B4 File Offset: 0x0006DBB4
		// (set) Token: 0x06001965 RID: 6501 RVA: 0x0006F9E8 File Offset: 0x0006DBE8
		public unsafe Il2CppStructArray<int> _elements
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tess.NativeFieldInfoPtr__elements);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tess.NativeFieldInfoPtr__elements), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008FC RID: 2300
		// (get) Token: 0x06001966 RID: 6502 RVA: 0x0006FA10 File Offset: 0x0006DC10
		// (set) Token: 0x06001967 RID: 6503 RVA: 0x0006FA38 File Offset: 0x0006DC38
		public unsafe int _elementCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tess.NativeFieldInfoPtr__elementCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tess.NativeFieldInfoPtr__elementCount)) = value;
			}
		}

		// Token: 0x170008FD RID: 2301
		// (get) Token: 0x06001968 RID: 6504 RVA: 0x0006FA5C File Offset: 0x0006DC5C
		// (set) Token: 0x06001969 RID: 6505 RVA: 0x0006FA84 File Offset: 0x0006DC84
		public unsafe float SUnitX
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tess.NativeFieldInfoPtr_SUnitX);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tess.NativeFieldInfoPtr_SUnitX)) = value;
			}
		}

		// Token: 0x170008FE RID: 2302
		// (get) Token: 0x0600196A RID: 6506 RVA: 0x0006FAA8 File Offset: 0x0006DCA8
		// (set) Token: 0x0600196B RID: 6507 RVA: 0x0006FAD0 File Offset: 0x0006DCD0
		public unsafe float SUnitY
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tess.NativeFieldInfoPtr_SUnitY);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tess.NativeFieldInfoPtr_SUnitY)) = value;
			}
		}

		// Token: 0x170008FF RID: 2303
		// (get) Token: 0x0600196C RID: 6508 RVA: 0x0006FAF4 File Offset: 0x0006DCF4
		// (set) Token: 0x0600196D RID: 6509 RVA: 0x0006FB1C File Offset: 0x0006DD1C
		public unsafe float SentinelCoord
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tess.NativeFieldInfoPtr_SentinelCoord);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tess.NativeFieldInfoPtr_SentinelCoord)) = value;
			}
		}

		// Token: 0x17000900 RID: 2304
		// (get) Token: 0x0600196E RID: 6510 RVA: 0x0006FB40 File Offset: 0x0006DD40
		// (set) Token: 0x0600196F RID: 6511 RVA: 0x0006FB68 File Offset: 0x0006DD68
		public unsafe bool NoEmptyPolygons
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tess.NativeFieldInfoPtr_NoEmptyPolygons);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tess.NativeFieldInfoPtr_NoEmptyPolygons)) = value;
			}
		}

		// Token: 0x17000901 RID: 2305
		// (get) Token: 0x06001970 RID: 6512 RVA: 0x0006FB8C File Offset: 0x0006DD8C
		// (set) Token: 0x06001971 RID: 6513 RVA: 0x0006FBB4 File Offset: 0x0006DDB4
		public unsafe bool UsePooling
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tess.NativeFieldInfoPtr_UsePooling);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tess.NativeFieldInfoPtr_UsePooling)) = value;
			}
		}

		// Token: 0x040011CC RID: 4556
		private static readonly IntPtr NativeFieldInfoPtr__mesh;

		// Token: 0x040011CD RID: 4557
		private static readonly IntPtr NativeFieldInfoPtr__normal;

		// Token: 0x040011CE RID: 4558
		private static readonly IntPtr NativeFieldInfoPtr__sUnit;

		// Token: 0x040011CF RID: 4559
		private static readonly IntPtr NativeFieldInfoPtr__tUnit;

		// Token: 0x040011D0 RID: 4560
		private static readonly IntPtr NativeFieldInfoPtr__bminX;

		// Token: 0x040011D1 RID: 4561
		private static readonly IntPtr NativeFieldInfoPtr__bminY;

		// Token: 0x040011D2 RID: 4562
		private static readonly IntPtr NativeFieldInfoPtr__bmaxX;

		// Token: 0x040011D3 RID: 4563
		private static readonly IntPtr NativeFieldInfoPtr__bmaxY;

		// Token: 0x040011D4 RID: 4564
		private static readonly IntPtr NativeFieldInfoPtr__windingRule;

		// Token: 0x040011D5 RID: 4565
		private static readonly IntPtr NativeFieldInfoPtr__dict;

		// Token: 0x040011D6 RID: 4566
		private static readonly IntPtr NativeFieldInfoPtr__pq;

		// Token: 0x040011D7 RID: 4567
		private static readonly IntPtr NativeFieldInfoPtr__event;

		// Token: 0x040011D8 RID: 4568
		private static readonly IntPtr NativeFieldInfoPtr__combineCallback;

		// Token: 0x040011D9 RID: 4569
		private static readonly IntPtr NativeFieldInfoPtr__vertices;

		// Token: 0x040011DA RID: 4570
		private static readonly IntPtr NativeFieldInfoPtr__vertexCount;

		// Token: 0x040011DB RID: 4571
		private static readonly IntPtr NativeFieldInfoPtr__elements;

		// Token: 0x040011DC RID: 4572
		private static readonly IntPtr NativeFieldInfoPtr__elementCount;

		// Token: 0x040011DD RID: 4573
		private static readonly IntPtr NativeFieldInfoPtr_SUnitX;

		// Token: 0x040011DE RID: 4574
		private static readonly IntPtr NativeFieldInfoPtr_SUnitY;

		// Token: 0x040011DF RID: 4575
		private static readonly IntPtr NativeFieldInfoPtr_SentinelCoord;

		// Token: 0x040011E0 RID: 4576
		private static readonly IntPtr NativeFieldInfoPtr_NoEmptyPolygons;

		// Token: 0x040011E1 RID: 4577
		private static readonly IntPtr NativeFieldInfoPtr_UsePooling;

		// Token: 0x040011E2 RID: 4578
		private static readonly IntPtr NativeMethodInfoPtr_RegionBelow_Private_ActiveRegion_ActiveRegion_0;

		// Token: 0x040011E3 RID: 4579
		private static readonly IntPtr NativeMethodInfoPtr_RegionAbove_Private_ActiveRegion_ActiveRegion_0;

		// Token: 0x040011E4 RID: 4580
		private static readonly IntPtr NativeMethodInfoPtr_EdgeLeq_Private_Boolean_ActiveRegion_ActiveRegion_0;

		// Token: 0x040011E5 RID: 4581
		private static readonly IntPtr NativeMethodInfoPtr_DeleteRegion_Private_Void_ActiveRegion_0;

		// Token: 0x040011E6 RID: 4582
		private static readonly IntPtr NativeMethodInfoPtr_FixUpperEdge_Private_Void_ActiveRegion_Edge_0;

		// Token: 0x040011E7 RID: 4583
		private static readonly IntPtr NativeMethodInfoPtr_TopLeftRegion_Private_ActiveRegion_ActiveRegion_0;

		// Token: 0x040011E8 RID: 4584
		private static readonly IntPtr NativeMethodInfoPtr_TopRightRegion_Private_ActiveRegion_ActiveRegion_0;

		// Token: 0x040011E9 RID: 4585
		private static readonly IntPtr NativeMethodInfoPtr_AddRegionBelow_Private_ActiveRegion_ActiveRegion_Edge_0;

		// Token: 0x040011EA RID: 4586
		private static readonly IntPtr NativeMethodInfoPtr_ComputeWinding_Private_Void_ActiveRegion_0;

		// Token: 0x040011EB RID: 4587
		private static readonly IntPtr NativeMethodInfoPtr_FinishRegion_Private_Void_ActiveRegion_0;

		// Token: 0x040011EC RID: 4588
		private static readonly IntPtr NativeMethodInfoPtr_FinishLeftRegions_Private_Edge_ActiveRegion_ActiveRegion_0;

		// Token: 0x040011ED RID: 4589
		private static readonly IntPtr NativeMethodInfoPtr_AddRightEdges_Private_Void_ActiveRegion_Edge_Edge_Edge_Boolean_0;

		// Token: 0x040011EE RID: 4590
		private static readonly IntPtr NativeMethodInfoPtr_SpliceMergeVertices_Private_Void_Edge_Edge_0;

		// Token: 0x040011EF RID: 4591
		private static readonly IntPtr NativeMethodInfoPtr_VertexWeights_Private_Void_Vertex_Vertex_Vertex_byref_Single_byref_Single_0;

		// Token: 0x040011F0 RID: 4592
		private static readonly IntPtr NativeMethodInfoPtr_GetIntersectData_Private_Void_Vertex_Vertex_Vertex_Vertex_Vertex_0;

		// Token: 0x040011F1 RID: 4593
		private static readonly IntPtr NativeMethodInfoPtr_CheckForRightSplice_Private_Boolean_ActiveRegion_0;

		// Token: 0x040011F2 RID: 4594
		private static readonly IntPtr NativeMethodInfoPtr_CheckForLeftSplice_Private_Boolean_ActiveRegion_0;

		// Token: 0x040011F3 RID: 4595
		private static readonly IntPtr NativeMethodInfoPtr_CheckForIntersect_Private_Boolean_ActiveRegion_0;

		// Token: 0x040011F4 RID: 4596
		private static readonly IntPtr NativeMethodInfoPtr_WalkDirtyRegions_Private_Void_ActiveRegion_0;

		// Token: 0x040011F5 RID: 4597
		private static readonly IntPtr NativeMethodInfoPtr_ConnectRightVertex_Private_Void_ActiveRegion_Edge_0;

		// Token: 0x040011F6 RID: 4598
		private static readonly IntPtr NativeMethodInfoPtr_ConnectLeftDegenerate_Private_Void_ActiveRegion_Vertex_0;

		// Token: 0x040011F7 RID: 4599
		private static readonly IntPtr NativeMethodInfoPtr_ConnectLeftVertex_Private_Void_Vertex_0;

		// Token: 0x040011F8 RID: 4600
		private static readonly IntPtr NativeMethodInfoPtr_SweepEvent_Private_Void_Vertex_0;

		// Token: 0x040011F9 RID: 4601
		private static readonly IntPtr NativeMethodInfoPtr_AddSentinel_Private_Void_Single_Single_Single_0;

		// Token: 0x040011FA RID: 4602
		private static readonly IntPtr NativeMethodInfoPtr_InitEdgeDict_Private_Void_0;

		// Token: 0x040011FB RID: 4603
		private static readonly IntPtr NativeMethodInfoPtr_DoneEdgeDict_Private_Void_0;

		// Token: 0x040011FC RID: 4604
		private static readonly IntPtr NativeMethodInfoPtr_RemoveDegenerateEdges_Private_Void_0;

		// Token: 0x040011FD RID: 4605
		private static readonly IntPtr NativeMethodInfoPtr_InitPriorityQ_Private_Void_0;

		// Token: 0x040011FE RID: 4606
		private static readonly IntPtr NativeMethodInfoPtr_DonePriorityQ_Private_Void_0;

		// Token: 0x040011FF RID: 4607
		private static readonly IntPtr NativeMethodInfoPtr_RemoveDegenerateFaces_Private_Void_0;

		// Token: 0x04001200 RID: 4608
		private static readonly IntPtr NativeMethodInfoPtr_ComputeInterior_Protected_Void_0;

		// Token: 0x04001201 RID: 4609
		private static readonly IntPtr NativeMethodInfoPtr_get_Normal_Public_get_Vec3_0;

		// Token: 0x04001202 RID: 4610
		private static readonly IntPtr NativeMethodInfoPtr_set_Normal_Public_set_Void_Vec3_0;

		// Token: 0x04001203 RID: 4611
		private static readonly IntPtr NativeMethodInfoPtr_get_Vertices_Public_get_Il2CppReferenceArray_1_ContourVertex_0;

		// Token: 0x04001204 RID: 4612
		private static readonly IntPtr NativeMethodInfoPtr_get_VertexCount_Public_get_Int32_0;

		// Token: 0x04001205 RID: 4613
		private static readonly IntPtr NativeMethodInfoPtr_get_Elements_Public_get_Il2CppStructArray_1_Int32_0;

		// Token: 0x04001206 RID: 4614
		private static readonly IntPtr NativeMethodInfoPtr_get_ElementCount_Public_get_Int32_0;

		// Token: 0x04001207 RID: 4615
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04001208 RID: 4616
		private static readonly IntPtr NativeMethodInfoPtr_ComputeNormal_Private_Void_byref_Vec3_0;

		// Token: 0x04001209 RID: 4617
		private static readonly IntPtr NativeMethodInfoPtr_CheckOrientation_Private_Void_0;

		// Token: 0x0400120A RID: 4618
		private static readonly IntPtr NativeMethodInfoPtr_ProjectPolygon_Private_Void_0;

		// Token: 0x0400120B RID: 4619
		private static readonly IntPtr NativeMethodInfoPtr_TessellateMonoRegion_Private_Void_Face_0;

		// Token: 0x0400120C RID: 4620
		private static readonly IntPtr NativeMethodInfoPtr_TessellateInterior_Private_Void_0;

		// Token: 0x0400120D RID: 4621
		private static readonly IntPtr NativeMethodInfoPtr_DiscardExterior_Private_Void_0;

		// Token: 0x0400120E RID: 4622
		private static readonly IntPtr NativeMethodInfoPtr_SetWindingNumber_Private_Void_Int32_Boolean_0;

		// Token: 0x0400120F RID: 4623
		private static readonly IntPtr NativeMethodInfoPtr_GetNeighbourFace_Private_Int32_Edge_0;

		// Token: 0x04001210 RID: 4624
		private static readonly IntPtr NativeMethodInfoPtr_OutputPolymesh_Private_Void_ElementType_Int32_0;

		// Token: 0x04001211 RID: 4625
		private static readonly IntPtr NativeMethodInfoPtr_OutputContours_Private_Void_0;

		// Token: 0x04001212 RID: 4626
		private static readonly IntPtr NativeMethodInfoPtr_SignedArea_Private_Single_Il2CppReferenceArray_1_ContourVertex_0;

		// Token: 0x04001213 RID: 4627
		private static readonly IntPtr NativeMethodInfoPtr_AddContour_Public_Void_Il2CppReferenceArray_1_ContourVertex_0;

		// Token: 0x04001214 RID: 4628
		private static readonly IntPtr NativeMethodInfoPtr_AddContour_Public_Void_Il2CppReferenceArray_1_ContourVertex_ContourOrientation_0;

		// Token: 0x04001215 RID: 4629
		private static readonly IntPtr NativeMethodInfoPtr_Tessellate_Public_Void_WindingRule_ElementType_Int32_0;

		// Token: 0x04001216 RID: 4630
		private static readonly IntPtr NativeMethodInfoPtr_Tessellate_Public_Void_WindingRule_ElementType_Int32_CombineCallback_0;

		// Token: 0x0200019B RID: 411
		public class ActiveRegion : Object
		{
			// Token: 0x06001972 RID: 6514 RVA: 0x0006FBD8 File Offset: 0x0006DDD8
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ActiveRegion()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Tess.ActiveRegion>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tess.ActiveRegion.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001973 RID: 6515 RVA: 0x0006FC24 File Offset: 0x0006DE24
			// Note: this type is marked as 'beforefieldinit'.
			static ActiveRegion()
			{
				Il2CppClassPointerStore<Tess.ActiveRegion>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Tess>.NativeClassPtr, "ActiveRegion");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Tess.ActiveRegion>.NativeClassPtr);
				Tess.ActiveRegion.NativeFieldInfoPtr__eUp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tess.ActiveRegion>.NativeClassPtr, "_eUp");
				Tess.ActiveRegion.NativeFieldInfoPtr__nodeUp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tess.ActiveRegion>.NativeClassPtr, "_nodeUp");
				Tess.ActiveRegion.NativeFieldInfoPtr__windingNumber = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tess.ActiveRegion>.NativeClassPtr, "_windingNumber");
				Tess.ActiveRegion.NativeFieldInfoPtr__inside = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tess.ActiveRegion>.NativeClassPtr, "_inside");
				Tess.ActiveRegion.NativeFieldInfoPtr__sentinel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tess.ActiveRegion>.NativeClassPtr, "_sentinel");
				Tess.ActiveRegion.NativeFieldInfoPtr__dirty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tess.ActiveRegion>.NativeClassPtr, "_dirty");
				Tess.ActiveRegion.NativeFieldInfoPtr__fixUpperEdge = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tess.ActiveRegion>.NativeClassPtr, "_fixUpperEdge");
				Tess.ActiveRegion.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tess.ActiveRegion>.NativeClassPtr, 100665561);
			}

			// Token: 0x06001974 RID: 6516 RVA: 0x00003CC3 File Offset: 0x00001EC3
			public ActiveRegion(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000907 RID: 2311
			// (get) Token: 0x06001975 RID: 6517 RVA: 0x0006FCF0 File Offset: 0x0006DEF0
			// (set) Token: 0x06001976 RID: 6518 RVA: 0x0006FD24 File Offset: 0x0006DF24
			public unsafe MeshUtils.Edge _eUp
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tess.ActiveRegion.NativeFieldInfoPtr__eUp);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MeshUtils.Edge>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tess.ActiveRegion.NativeFieldInfoPtr__eUp), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000908 RID: 2312
			// (get) Token: 0x06001977 RID: 6519 RVA: 0x0006FD4C File Offset: 0x0006DF4C
			// (set) Token: 0x06001978 RID: 6520 RVA: 0x0006FD80 File Offset: 0x0006DF80
			public unsafe Dict<Tess.ActiveRegion>.Node _nodeUp
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tess.ActiveRegion.NativeFieldInfoPtr__nodeUp);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dict<Tess.ActiveRegion>.Node>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tess.ActiveRegion.NativeFieldInfoPtr__nodeUp), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000909 RID: 2313
			// (get) Token: 0x06001979 RID: 6521 RVA: 0x0006FDA8 File Offset: 0x0006DFA8
			// (set) Token: 0x0600197A RID: 6522 RVA: 0x0006FDD0 File Offset: 0x0006DFD0
			public unsafe int _windingNumber
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tess.ActiveRegion.NativeFieldInfoPtr__windingNumber);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tess.ActiveRegion.NativeFieldInfoPtr__windingNumber)) = value;
				}
			}

			// Token: 0x1700090A RID: 2314
			// (get) Token: 0x0600197B RID: 6523 RVA: 0x0006FDF4 File Offset: 0x0006DFF4
			// (set) Token: 0x0600197C RID: 6524 RVA: 0x0006FE1C File Offset: 0x0006E01C
			public unsafe bool _inside
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tess.ActiveRegion.NativeFieldInfoPtr__inside);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tess.ActiveRegion.NativeFieldInfoPtr__inside)) = value;
				}
			}

			// Token: 0x1700090B RID: 2315
			// (get) Token: 0x0600197D RID: 6525 RVA: 0x0006FE40 File Offset: 0x0006E040
			// (set) Token: 0x0600197E RID: 6526 RVA: 0x0006FE68 File Offset: 0x0006E068
			public unsafe bool _sentinel
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tess.ActiveRegion.NativeFieldInfoPtr__sentinel);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tess.ActiveRegion.NativeFieldInfoPtr__sentinel)) = value;
				}
			}

			// Token: 0x1700090C RID: 2316
			// (get) Token: 0x0600197F RID: 6527 RVA: 0x0006FE8C File Offset: 0x0006E08C
			// (set) Token: 0x06001980 RID: 6528 RVA: 0x0006FEB4 File Offset: 0x0006E0B4
			public unsafe bool _dirty
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tess.ActiveRegion.NativeFieldInfoPtr__dirty);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tess.ActiveRegion.NativeFieldInfoPtr__dirty)) = value;
				}
			}

			// Token: 0x1700090D RID: 2317
			// (get) Token: 0x06001981 RID: 6529 RVA: 0x0006FED8 File Offset: 0x0006E0D8
			// (set) Token: 0x06001982 RID: 6530 RVA: 0x0006FF00 File Offset: 0x0006E100
			public unsafe bool _fixUpperEdge
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tess.ActiveRegion.NativeFieldInfoPtr__fixUpperEdge);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tess.ActiveRegion.NativeFieldInfoPtr__fixUpperEdge)) = value;
				}
			}

			// Token: 0x04001217 RID: 4631
			private static readonly IntPtr NativeFieldInfoPtr__eUp;

			// Token: 0x04001218 RID: 4632
			private static readonly IntPtr NativeFieldInfoPtr__nodeUp;

			// Token: 0x04001219 RID: 4633
			private static readonly IntPtr NativeFieldInfoPtr__windingNumber;

			// Token: 0x0400121A RID: 4634
			private static readonly IntPtr NativeFieldInfoPtr__inside;

			// Token: 0x0400121B RID: 4635
			private static readonly IntPtr NativeFieldInfoPtr__sentinel;

			// Token: 0x0400121C RID: 4636
			private static readonly IntPtr NativeFieldInfoPtr__dirty;

			// Token: 0x0400121D RID: 4637
			private static readonly IntPtr NativeFieldInfoPtr__fixUpperEdge;

			// Token: 0x0400121E RID: 4638
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
