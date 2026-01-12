using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x020000CD RID: 205
	public class DebugShapes : Object
	{
		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x060009DF RID: 2527 RVA: 0x0002F744 File Offset: 0x0002D944
		public unsafe static DebugShapes instance
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 929933, XrefRangeEnd = 929941, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugShapes.NativeMethodInfoPtr_get_instance_Public_Static_get_DebugShapes_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DebugShapes>(intPtr3) : null;
			}
		}

		// Token: 0x060009E0 RID: 2528 RVA: 0x0002F78C File Offset: 0x0002D98C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 929983, RefRangeEnd = 929985, XrefRangeStart = 929941, XrefRangeEnd = 929983, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BuildSphere(ref Mesh outputMesh, float radius, uint longSubdiv, uint latSubdiv)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.Il2CppObjectBaseToPtr(outputMesh);
				ptr2 = &intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref radius;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref longSubdiv;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref latSubdiv;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(DebugShapes.NativeMethodInfoPtr_BuildSphere_Private_Void_byref_Mesh_Single_UInt32_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			outputMesh = ((intPtr4 == 0) ? null : new Mesh(intPtr4));
		}

		// Token: 0x060009E1 RID: 2529 RVA: 0x0002F840 File Offset: 0x0002DA40
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 930019, RefRangeEnd = 930021, XrefRangeStart = 929985, XrefRangeEnd = 930019, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BuildBox(ref Mesh outputMesh, float length, float width, float height)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.Il2CppObjectBaseToPtr(outputMesh);
				ptr2 = &intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref width;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(DebugShapes.NativeMethodInfoPtr_BuildBox_Private_Void_byref_Mesh_Single_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			outputMesh = ((intPtr4 == 0) ? null : new Mesh(intPtr4));
		}

		// Token: 0x060009E2 RID: 2530 RVA: 0x0002F8F4 File Offset: 0x0002DAF4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 930056, RefRangeEnd = 930058, XrefRangeStart = 930021, XrefRangeEnd = 930056, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BuildCone(ref Mesh outputMesh, float height, float topRadius, float bottomRadius, int nbSides)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.Il2CppObjectBaseToPtr(outputMesh);
				ptr2 = &intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref topRadius;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bottomRadius;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nbSides;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(DebugShapes.NativeMethodInfoPtr_BuildCone_Private_Void_byref_Mesh_Single_Single_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			outputMesh = ((intPtr4 == 0) ? null : new Mesh(intPtr4));
		}

		// Token: 0x060009E3 RID: 2531 RVA: 0x0002F9BC File Offset: 0x0002DBBC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 930077, RefRangeEnd = 930079, XrefRangeStart = 930058, XrefRangeEnd = 930077, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BuildPyramid(ref Mesh outputMesh, float width, float height, float depth)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.Il2CppObjectBaseToPtr(outputMesh);
				ptr2 = &intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref width;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depth;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(DebugShapes.NativeMethodInfoPtr_BuildPyramid_Private_Void_byref_Mesh_Single_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			outputMesh = ((intPtr4 == 0) ? null : new Mesh(intPtr4));
		}

		// Token: 0x060009E4 RID: 2532 RVA: 0x0002FA70 File Offset: 0x0002DC70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 930079, XrefRangeEnd = 930100, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BuildShapes()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugShapes.NativeMethodInfoPtr_BuildShapes_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060009E5 RID: 2533 RVA: 0x0002FAB4 File Offset: 0x0002DCB4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 930134, RefRangeEnd = 930138, XrefRangeStart = 930100, XrefRangeEnd = 930134, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RebuildResources()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugShapes.NativeMethodInfoPtr_RebuildResources_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060009E6 RID: 2534 RVA: 0x0002FAF8 File Offset: 0x0002DCF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 930138, XrefRangeEnd = 930139, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Mesh RequestSphereMesh()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugShapes.NativeMethodInfoPtr_RequestSphereMesh_Public_Mesh_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Mesh>(intPtr3) : null;
		}

		// Token: 0x060009E7 RID: 2535 RVA: 0x0002FB50 File Offset: 0x0002DD50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 930139, XrefRangeEnd = 930140, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Mesh RequestBoxMesh()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugShapes.NativeMethodInfoPtr_RequestBoxMesh_Public_Mesh_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Mesh>(intPtr3) : null;
		}

		// Token: 0x060009E8 RID: 2536 RVA: 0x0002FBA8 File Offset: 0x0002DDA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 930140, XrefRangeEnd = 930141, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Mesh RequestConeMesh()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugShapes.NativeMethodInfoPtr_RequestConeMesh_Public_Mesh_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Mesh>(intPtr3) : null;
		}

		// Token: 0x060009E9 RID: 2537 RVA: 0x0002FC00 File Offset: 0x0002DE00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 930141, XrefRangeEnd = 930142, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Mesh RequestPyramidMesh()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugShapes.NativeMethodInfoPtr_RequestPyramidMesh_Public_Mesh_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Mesh>(intPtr3) : null;
		}

		// Token: 0x060009EA RID: 2538 RVA: 0x0002FC58 File Offset: 0x0002DE58
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DebugShapes()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugShapes>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugShapes.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060009EB RID: 2539 RVA: 0x0002FCA4 File Offset: 0x0002DEA4
		// Note: this type is marked as 'beforefieldinit'.
		static DebugShapes()
		{
			Il2CppClassPointerStore<DebugShapes>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "DebugShapes");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugShapes>.NativeClassPtr);
			DebugShapes.NativeFieldInfoPtr_s_Instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugShapes>.NativeClassPtr, "s_Instance");
			DebugShapes.NativeFieldInfoPtr_m_sphereMesh = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugShapes>.NativeClassPtr, "m_sphereMesh");
			DebugShapes.NativeFieldInfoPtr_m_boxMesh = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugShapes>.NativeClassPtr, "m_boxMesh");
			DebugShapes.NativeFieldInfoPtr_m_coneMesh = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugShapes>.NativeClassPtr, "m_coneMesh");
			DebugShapes.NativeFieldInfoPtr_m_pyramidMesh = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugShapes>.NativeClassPtr, "m_pyramidMesh");
			DebugShapes.NativeMethodInfoPtr_get_instance_Public_Static_get_DebugShapes_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugShapes>.NativeClassPtr, 100664290);
			DebugShapes.NativeMethodInfoPtr_BuildSphere_Private_Void_byref_Mesh_Single_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugShapes>.NativeClassPtr, 100664291);
			DebugShapes.NativeMethodInfoPtr_BuildBox_Private_Void_byref_Mesh_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugShapes>.NativeClassPtr, 100664292);
			DebugShapes.NativeMethodInfoPtr_BuildCone_Private_Void_byref_Mesh_Single_Single_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugShapes>.NativeClassPtr, 100664293);
			DebugShapes.NativeMethodInfoPtr_BuildPyramid_Private_Void_byref_Mesh_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugShapes>.NativeClassPtr, 100664294);
			DebugShapes.NativeMethodInfoPtr_BuildShapes_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugShapes>.NativeClassPtr, 100664295);
			DebugShapes.NativeMethodInfoPtr_RebuildResources_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugShapes>.NativeClassPtr, 100664296);
			DebugShapes.NativeMethodInfoPtr_RequestSphereMesh_Public_Mesh_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugShapes>.NativeClassPtr, 100664297);
			DebugShapes.NativeMethodInfoPtr_RequestBoxMesh_Public_Mesh_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugShapes>.NativeClassPtr, 100664298);
			DebugShapes.NativeMethodInfoPtr_RequestConeMesh_Public_Mesh_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugShapes>.NativeClassPtr, 100664299);
			DebugShapes.NativeMethodInfoPtr_RequestPyramidMesh_Public_Mesh_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugShapes>.NativeClassPtr, 100664300);
			DebugShapes.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugShapes>.NativeClassPtr, 100664301);
		}

		// Token: 0x060009EC RID: 2540 RVA: 0x00003BB0 File Offset: 0x00001DB0
		public DebugShapes(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002BB RID: 699
		// (get) Token: 0x060009ED RID: 2541 RVA: 0x0002FE28 File Offset: 0x0002E028
		// (set) Token: 0x060009EE RID: 2542 RVA: 0x0002FE53 File Offset: 0x0002E053
		public unsafe static DebugShapes s_Instance
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DebugShapes.NativeFieldInfoPtr_s_Instance, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DebugShapes>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DebugShapes.NativeFieldInfoPtr_s_Instance, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x060009EF RID: 2543 RVA: 0x0002FE68 File Offset: 0x0002E068
		// (set) Token: 0x060009F0 RID: 2544 RVA: 0x0002FE9C File Offset: 0x0002E09C
		public unsafe Mesh m_sphereMesh
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugShapes.NativeFieldInfoPtr_m_sphereMesh);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Mesh>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugShapes.NativeFieldInfoPtr_m_sphereMesh), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x060009F1 RID: 2545 RVA: 0x0002FEC4 File Offset: 0x0002E0C4
		// (set) Token: 0x060009F2 RID: 2546 RVA: 0x0002FEF8 File Offset: 0x0002E0F8
		public unsafe Mesh m_boxMesh
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugShapes.NativeFieldInfoPtr_m_boxMesh);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Mesh>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugShapes.NativeFieldInfoPtr_m_boxMesh), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x060009F3 RID: 2547 RVA: 0x0002FF20 File Offset: 0x0002E120
		// (set) Token: 0x060009F4 RID: 2548 RVA: 0x0002FF54 File Offset: 0x0002E154
		public unsafe Mesh m_coneMesh
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugShapes.NativeFieldInfoPtr_m_coneMesh);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Mesh>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugShapes.NativeFieldInfoPtr_m_coneMesh), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x060009F5 RID: 2549 RVA: 0x0002FF7C File Offset: 0x0002E17C
		// (set) Token: 0x060009F6 RID: 2550 RVA: 0x0002FFB0 File Offset: 0x0002E1B0
		public unsafe Mesh m_pyramidMesh
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugShapes.NativeFieldInfoPtr_m_pyramidMesh);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Mesh>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugShapes.NativeFieldInfoPtr_m_pyramidMesh), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000736 RID: 1846
		private static readonly IntPtr NativeFieldInfoPtr_s_Instance;

		// Token: 0x04000737 RID: 1847
		private static readonly IntPtr NativeFieldInfoPtr_m_sphereMesh;

		// Token: 0x04000738 RID: 1848
		private static readonly IntPtr NativeFieldInfoPtr_m_boxMesh;

		// Token: 0x04000739 RID: 1849
		private static readonly IntPtr NativeFieldInfoPtr_m_coneMesh;

		// Token: 0x0400073A RID: 1850
		private static readonly IntPtr NativeFieldInfoPtr_m_pyramidMesh;

		// Token: 0x0400073B RID: 1851
		private static readonly IntPtr NativeMethodInfoPtr_get_instance_Public_Static_get_DebugShapes_0;

		// Token: 0x0400073C RID: 1852
		private static readonly IntPtr NativeMethodInfoPtr_BuildSphere_Private_Void_byref_Mesh_Single_UInt32_UInt32_0;

		// Token: 0x0400073D RID: 1853
		private static readonly IntPtr NativeMethodInfoPtr_BuildBox_Private_Void_byref_Mesh_Single_Single_Single_0;

		// Token: 0x0400073E RID: 1854
		private static readonly IntPtr NativeMethodInfoPtr_BuildCone_Private_Void_byref_Mesh_Single_Single_Single_Int32_0;

		// Token: 0x0400073F RID: 1855
		private static readonly IntPtr NativeMethodInfoPtr_BuildPyramid_Private_Void_byref_Mesh_Single_Single_Single_0;

		// Token: 0x04000740 RID: 1856
		private static readonly IntPtr NativeMethodInfoPtr_BuildShapes_Private_Void_0;

		// Token: 0x04000741 RID: 1857
		private static readonly IntPtr NativeMethodInfoPtr_RebuildResources_Private_Void_0;

		// Token: 0x04000742 RID: 1858
		private static readonly IntPtr NativeMethodInfoPtr_RequestSphereMesh_Public_Mesh_0;

		// Token: 0x04000743 RID: 1859
		private static readonly IntPtr NativeMethodInfoPtr_RequestBoxMesh_Public_Mesh_0;

		// Token: 0x04000744 RID: 1860
		private static readonly IntPtr NativeMethodInfoPtr_RequestConeMesh_Public_Mesh_0;

		// Token: 0x04000745 RID: 1861
		private static readonly IntPtr NativeMethodInfoPtr_RequestPyramidMesh_Public_Mesh_0;

		// Token: 0x04000746 RID: 1862
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
