using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.Rendering
{
	// Token: 0x02000157 RID: 343
	public class MeshGizmo : Object
	{
		// Token: 0x060010E5 RID: 4325 RVA: 0x0005301C File Offset: 0x0005121C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 937065, XrefRangeEnd = 937095, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MeshGizmo(int capacity = 0)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MeshGizmo>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref capacity;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshGizmo.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060010E6 RID: 4326 RVA: 0x0005307C File Offset: 0x0005127C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 937095, XrefRangeEnd = 937098, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Clear()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshGizmo.NativeMethodInfoPtr_Clear_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060010E7 RID: 4327 RVA: 0x000530C0 File Offset: 0x000512C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 937098, XrefRangeEnd = 937111, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddWireCube(Vector3 center, Vector3 size, Color color)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref center;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref color;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshGizmo.NativeMethodInfoPtr_AddWireCube_Public_Void_Vector3_Vector3_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060010E8 RID: 4328 RVA: 0x0005313C File Offset: 0x0005133C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 937111, XrefRangeEnd = 937130, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DrawMesh(Matrix4x4 trs, Material mat, MeshTopology topology, CompareFunction depthTest, string gizmoName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref trs;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mat);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref topology;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthTest;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(gizmoName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshGizmo.NativeMethodInfoPtr_DrawMesh_Private_Void_Matrix4x4_Material_MeshTopology_CompareFunction_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060010E9 RID: 4329 RVA: 0x000531E8 File Offset: 0x000513E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 937130, XrefRangeEnd = 937149, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RenderWireframe(Matrix4x4 trs, CompareFunction depthTest = CompareFunction.LessEqual, string gizmoName = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref trs;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthTest;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(gizmoName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshGizmo.NativeMethodInfoPtr_RenderWireframe_Public_Void_Matrix4x4_CompareFunction_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060010EA RID: 4330 RVA: 0x00053268 File Offset: 0x00051468
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 937149, XrefRangeEnd = 937153, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshGizmo.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060010EB RID: 4331 RVA: 0x000532AC File Offset: 0x000514AC
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 937168, RefRangeEnd = 937180, XrefRangeStart = 937153, XrefRangeEnd = 937168, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void _AddWireCube_g__AddEdge_10_0(Vector3 p1, Vector3 p2, ref MeshGizmo.ValueTypeCompilerGeneratedNPrivateSealedMeCocoUnique A_3)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref p1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref p2;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(A_3);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshGizmo.NativeMethodInfoPtr__AddWireCube_g__AddEdge_10_0_Private_Void_Vector3_Vector3_byref_ValueTypeCompilerGeneratedNPrivateSealedMeCocoUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060010EC RID: 4332 RVA: 0x0005332C File Offset: 0x0005152C
		// Note: this type is marked as 'beforefieldinit'.
		static MeshGizmo()
		{
			Il2CppClassPointerStore<MeshGizmo>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "MeshGizmo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MeshGizmo>.NativeClassPtr);
			MeshGizmo.NativeFieldInfoPtr_vertexCountPerCube = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGizmo>.NativeClassPtr, "vertexCountPerCube");
			MeshGizmo.NativeFieldInfoPtr_mesh = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGizmo>.NativeClassPtr, "mesh");
			MeshGizmo.NativeFieldInfoPtr_vertices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGizmo>.NativeClassPtr, "vertices");
			MeshGizmo.NativeFieldInfoPtr_indices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGizmo>.NativeClassPtr, "indices");
			MeshGizmo.NativeFieldInfoPtr_colors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGizmo>.NativeClassPtr, "colors");
			MeshGizmo.NativeFieldInfoPtr_wireMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGizmo>.NativeClassPtr, "wireMaterial");
			MeshGizmo.NativeFieldInfoPtr_dottedWireMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGizmo>.NativeClassPtr, "dottedWireMaterial");
			MeshGizmo.NativeFieldInfoPtr_solidMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGizmo>.NativeClassPtr, "solidMaterial");
			MeshGizmo.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshGizmo>.NativeClassPtr, 100665118);
			MeshGizmo.NativeMethodInfoPtr_Clear_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshGizmo>.NativeClassPtr, 100665119);
			MeshGizmo.NativeMethodInfoPtr_AddWireCube_Public_Void_Vector3_Vector3_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshGizmo>.NativeClassPtr, 100665120);
			MeshGizmo.NativeMethodInfoPtr_DrawMesh_Private_Void_Matrix4x4_Material_MeshTopology_CompareFunction_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshGizmo>.NativeClassPtr, 100665121);
			MeshGizmo.NativeMethodInfoPtr_RenderWireframe_Public_Void_Matrix4x4_CompareFunction_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshGizmo>.NativeClassPtr, 100665122);
			MeshGizmo.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshGizmo>.NativeClassPtr, 100665123);
			MeshGizmo.NativeMethodInfoPtr__AddWireCube_g__AddEdge_10_0_Private_Void_Vector3_Vector3_byref_ValueTypeCompilerGeneratedNPrivateSealedMeCocoUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshGizmo>.NativeClassPtr, 100665125);
		}

		// Token: 0x060010ED RID: 4333 RVA: 0x00003BB0 File Offset: 0x00001DB0
		public MeshGizmo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170004C8 RID: 1224
		// (get) Token: 0x060010EE RID: 4334 RVA: 0x00053488 File Offset: 0x00051688
		// (set) Token: 0x060010EF RID: 4335 RVA: 0x000534A6 File Offset: 0x000516A6
		public unsafe static int vertexCountPerCube
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(MeshGizmo.NativeFieldInfoPtr_vertexCountPerCube, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MeshGizmo.NativeFieldInfoPtr_vertexCountPerCube, (void*)(&value));
			}
		}

		// Token: 0x170004C9 RID: 1225
		// (get) Token: 0x060010F0 RID: 4336 RVA: 0x000534B8 File Offset: 0x000516B8
		// (set) Token: 0x060010F1 RID: 4337 RVA: 0x000534EC File Offset: 0x000516EC
		public unsafe Mesh mesh
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGizmo.NativeFieldInfoPtr_mesh);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Mesh>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGizmo.NativeFieldInfoPtr_mesh), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004CA RID: 1226
		// (get) Token: 0x060010F2 RID: 4338 RVA: 0x00053514 File Offset: 0x00051714
		// (set) Token: 0x060010F3 RID: 4339 RVA: 0x00053548 File Offset: 0x00051748
		public unsafe List<Vector3> vertices
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGizmo.NativeFieldInfoPtr_vertices);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Vector3>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGizmo.NativeFieldInfoPtr_vertices), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004CB RID: 1227
		// (get) Token: 0x060010F4 RID: 4340 RVA: 0x00053570 File Offset: 0x00051770
		// (set) Token: 0x060010F5 RID: 4341 RVA: 0x000535A4 File Offset: 0x000517A4
		public unsafe List<int> indices
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGizmo.NativeFieldInfoPtr_indices);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGizmo.NativeFieldInfoPtr_indices), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004CC RID: 1228
		// (get) Token: 0x060010F6 RID: 4342 RVA: 0x000535CC File Offset: 0x000517CC
		// (set) Token: 0x060010F7 RID: 4343 RVA: 0x00053600 File Offset: 0x00051800
		public unsafe List<Color> colors
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGizmo.NativeFieldInfoPtr_colors);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Color>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGizmo.NativeFieldInfoPtr_colors), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004CD RID: 1229
		// (get) Token: 0x060010F8 RID: 4344 RVA: 0x00053628 File Offset: 0x00051828
		// (set) Token: 0x060010F9 RID: 4345 RVA: 0x0005365C File Offset: 0x0005185C
		public unsafe Material wireMaterial
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGizmo.NativeFieldInfoPtr_wireMaterial);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGizmo.NativeFieldInfoPtr_wireMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004CE RID: 1230
		// (get) Token: 0x060010FA RID: 4346 RVA: 0x00053684 File Offset: 0x00051884
		// (set) Token: 0x060010FB RID: 4347 RVA: 0x000536B8 File Offset: 0x000518B8
		public unsafe Material dottedWireMaterial
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGizmo.NativeFieldInfoPtr_dottedWireMaterial);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGizmo.NativeFieldInfoPtr_dottedWireMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004CF RID: 1231
		// (get) Token: 0x060010FC RID: 4348 RVA: 0x000536E0 File Offset: 0x000518E0
		// (set) Token: 0x060010FD RID: 4349 RVA: 0x00053714 File Offset: 0x00051914
		public unsafe Material solidMaterial
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGizmo.NativeFieldInfoPtr_solidMaterial);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGizmo.NativeFieldInfoPtr_solidMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000C8E RID: 3214
		private static readonly IntPtr NativeFieldInfoPtr_vertexCountPerCube;

		// Token: 0x04000C8F RID: 3215
		private static readonly IntPtr NativeFieldInfoPtr_mesh;

		// Token: 0x04000C90 RID: 3216
		private static readonly IntPtr NativeFieldInfoPtr_vertices;

		// Token: 0x04000C91 RID: 3217
		private static readonly IntPtr NativeFieldInfoPtr_indices;

		// Token: 0x04000C92 RID: 3218
		private static readonly IntPtr NativeFieldInfoPtr_colors;

		// Token: 0x04000C93 RID: 3219
		private static readonly IntPtr NativeFieldInfoPtr_wireMaterial;

		// Token: 0x04000C94 RID: 3220
		private static readonly IntPtr NativeFieldInfoPtr_dottedWireMaterial;

		// Token: 0x04000C95 RID: 3221
		private static readonly IntPtr NativeFieldInfoPtr_solidMaterial;

		// Token: 0x04000C96 RID: 3222
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x04000C97 RID: 3223
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Public_Void_0;

		// Token: 0x04000C98 RID: 3224
		private static readonly IntPtr NativeMethodInfoPtr_AddWireCube_Public_Void_Vector3_Vector3_Color_0;

		// Token: 0x04000C99 RID: 3225
		private static readonly IntPtr NativeMethodInfoPtr_DrawMesh_Private_Void_Matrix4x4_Material_MeshTopology_CompareFunction_String_0;

		// Token: 0x04000C9A RID: 3226
		private static readonly IntPtr NativeMethodInfoPtr_RenderWireframe_Public_Void_Matrix4x4_CompareFunction_String_0;

		// Token: 0x04000C9B RID: 3227
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x04000C9C RID: 3228
		private static readonly IntPtr NativeMethodInfoPtr__AddWireCube_g__AddEdge_10_0_Private_Void_Vector3_Vector3_byref_ValueTypeCompilerGeneratedNPrivateSealedMeCocoUnique_0;

		// Token: 0x02000158 RID: 344
		[ObfuscatedName("UnityEngine.Rendering.MeshGizmo/<>c__DisplayClass10_0")]
		public sealed class ValueTypeCompilerGeneratedNPrivateSealedMeCocoUnique : ValueType
		{
			// Token: 0x060010FE RID: 4350 RVA: 0x0005373C File Offset: 0x0005193C
			// Note: this type is marked as 'beforefieldinit'.
			static ValueTypeCompilerGeneratedNPrivateSealedMeCocoUnique()
			{
				Il2CppClassPointerStore<MeshGizmo.ValueTypeCompilerGeneratedNPrivateSealedMeCocoUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MeshGizmo>.NativeClassPtr, "<>c__DisplayClass10_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MeshGizmo.ValueTypeCompilerGeneratedNPrivateSealedMeCocoUnique>.NativeClassPtr);
				MeshGizmo.ValueTypeCompilerGeneratedNPrivateSealedMeCocoUnique.NativeFieldInfoPtr_field_Public_MeshGizmo_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGizmo.ValueTypeCompilerGeneratedNPrivateSealedMeCocoUnique>.NativeClassPtr, "<>4__this");
				MeshGizmo.ValueTypeCompilerGeneratedNPrivateSealedMeCocoUnique.NativeFieldInfoPtr_color = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGizmo.ValueTypeCompilerGeneratedNPrivateSealedMeCocoUnique>.NativeClassPtr, "color");
			}

			// Token: 0x060010FF RID: 4351 RVA: 0x0000415B File Offset: 0x0000235B
			public ValueTypeCompilerGeneratedNPrivateSealedMeCocoUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06001100 RID: 4352 RVA: 0x0005378F File Offset: 0x0005198F
			public ValueTypeCompilerGeneratedNPrivateSealedMeCocoUnique()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MeshGizmo.ValueTypeCompilerGeneratedNPrivateSealedMeCocoUnique>.NativeClassPtr))
			{
			}

			// Token: 0x170004D0 RID: 1232
			// (get) Token: 0x06001101 RID: 4353 RVA: 0x000537A4 File Offset: 0x000519A4
			// (set) Token: 0x06001102 RID: 4354 RVA: 0x000537D8 File Offset: 0x000519D8
			public unsafe MeshGizmo field_Public_MeshGizmo_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGizmo.ValueTypeCompilerGeneratedNPrivateSealedMeCocoUnique.NativeFieldInfoPtr_field_Public_MeshGizmo_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MeshGizmo>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGizmo.ValueTypeCompilerGeneratedNPrivateSealedMeCocoUnique.NativeFieldInfoPtr_field_Public_MeshGizmo_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170004D1 RID: 1233
			// (get) Token: 0x06001103 RID: 4355 RVA: 0x00053800 File Offset: 0x00051A00
			// (set) Token: 0x06001104 RID: 4356 RVA: 0x00053828 File Offset: 0x00051A28
			public unsafe Color color
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGizmo.ValueTypeCompilerGeneratedNPrivateSealedMeCocoUnique.NativeFieldInfoPtr_color);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGizmo.ValueTypeCompilerGeneratedNPrivateSealedMeCocoUnique.NativeFieldInfoPtr_color)) = value;
				}
			}

			// Token: 0x04000C9D RID: 3229
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_MeshGizmo_0;

			// Token: 0x04000C9E RID: 3230
			private static readonly IntPtr NativeFieldInfoPtr_color;
		}
	}
}
