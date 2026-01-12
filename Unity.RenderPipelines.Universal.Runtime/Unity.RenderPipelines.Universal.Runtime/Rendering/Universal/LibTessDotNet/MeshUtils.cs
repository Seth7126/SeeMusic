using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.Rendering.Universal.LibTessDotNet
{
	// Token: 0x0200018E RID: 398
	public static class MeshUtils : Object
	{
		// Token: 0x06001855 RID: 6229 RVA: 0x0006A648 File Offset: 0x00068848
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 740695, RefRangeEnd = 740700, XrefRangeStart = 740669, XrefRangeEnd = 740695, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MeshUtils.Edge MakeEdge(MeshUtils.Edge eNext)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(eNext);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshUtils.NativeMethodInfoPtr_MakeEdge_Public_Static_Edge_Edge_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MeshUtils.Edge>(intPtr3) : null;
			}
		}

		// Token: 0x06001856 RID: 6230 RVA: 0x0006A6A8 File Offset: 0x000688A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 740700, XrefRangeEnd = 740705, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Splice(MeshUtils.Edge a, MeshUtils.Edge b)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(a);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(b);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshUtils.NativeMethodInfoPtr_Splice_Public_Static_Void_Edge_Edge_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001857 RID: 6231 RVA: 0x0006A70C File Offset: 0x0006890C
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 740714, RefRangeEnd = 740721, XrefRangeStart = 740705, XrefRangeEnd = 740714, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void MakeVertex(MeshUtils.Edge eOrig, MeshUtils.Vertex vNext)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(eOrig);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(vNext);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshUtils.NativeMethodInfoPtr_MakeVertex_Public_Static_Void_Edge_Vertex_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001858 RID: 6232 RVA: 0x0006A770 File Offset: 0x00068970
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 740731, RefRangeEnd = 740736, XrefRangeStart = 740721, XrefRangeEnd = 740731, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void MakeFace(MeshUtils.Edge eOrig, MeshUtils.Face fNext)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(eOrig);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(fNext);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshUtils.NativeMethodInfoPtr_MakeFace_Public_Static_Void_Edge_Face_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001859 RID: 6233 RVA: 0x0006A7D4 File Offset: 0x000689D4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 740742, RefRangeEnd = 740744, XrefRangeStart = 740736, XrefRangeEnd = 740742, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void KillEdge(MeshUtils.Edge eDel)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(eDel);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshUtils.NativeMethodInfoPtr_KillEdge_Public_Static_Void_Edge_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600185A RID: 6234 RVA: 0x0006A820 File Offset: 0x00068A20
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 740751, RefRangeEnd = 740754, XrefRangeStart = 740744, XrefRangeEnd = 740751, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void KillVertex(MeshUtils.Vertex vDel, MeshUtils.Vertex newOrg)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(vDel);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(newOrg);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshUtils.NativeMethodInfoPtr_KillVertex_Public_Static_Void_Vertex_Vertex_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600185B RID: 6235 RVA: 0x0006A884 File Offset: 0x00068A84
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 740761, RefRangeEnd = 740765, XrefRangeStart = 740754, XrefRangeEnd = 740761, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void KillFace(MeshUtils.Face fDel, MeshUtils.Face newLFace)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(fDel);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(newLFace);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshUtils.NativeMethodInfoPtr_KillFace_Public_Static_Void_Face_Face_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600185C RID: 6236 RVA: 0x0006A8E8 File Offset: 0x00068AE8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 740765, RefRangeEnd = 740769, XrefRangeStart = 740765, XrefRangeEnd = 740765, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float FaceArea(MeshUtils.Face f)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(f);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshUtils.NativeMethodInfoPtr_FaceArea_Public_Static_Single_Face_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600185D RID: 6237 RVA: 0x0006A940 File Offset: 0x00068B40
		// Note: this type is marked as 'beforefieldinit'.
		static MeshUtils()
		{
			Il2CppClassPointerStore<MeshUtils>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal.LibTessDotNet", "MeshUtils");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MeshUtils>.NativeClassPtr);
			MeshUtils.NativeFieldInfoPtr_Undef = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshUtils>.NativeClassPtr, "Undef");
			MeshUtils.NativeMethodInfoPtr_MakeEdge_Public_Static_Edge_Edge_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshUtils>.NativeClassPtr, 100665445);
			MeshUtils.NativeMethodInfoPtr_Splice_Public_Static_Void_Edge_Edge_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshUtils>.NativeClassPtr, 100665446);
			MeshUtils.NativeMethodInfoPtr_MakeVertex_Public_Static_Void_Edge_Vertex_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshUtils>.NativeClassPtr, 100665447);
			MeshUtils.NativeMethodInfoPtr_MakeFace_Public_Static_Void_Edge_Face_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshUtils>.NativeClassPtr, 100665448);
			MeshUtils.NativeMethodInfoPtr_KillEdge_Public_Static_Void_Edge_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshUtils>.NativeClassPtr, 100665449);
			MeshUtils.NativeMethodInfoPtr_KillVertex_Public_Static_Void_Vertex_Vertex_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshUtils>.NativeClassPtr, 100665450);
			MeshUtils.NativeMethodInfoPtr_KillFace_Public_Static_Void_Face_Face_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshUtils>.NativeClassPtr, 100665451);
			MeshUtils.NativeMethodInfoPtr_FaceArea_Public_Static_Single_Face_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshUtils>.NativeClassPtr, 100665452);
		}

		// Token: 0x0600185E RID: 6238 RVA: 0x00003CC3 File Offset: 0x00001EC3
		public MeshUtils(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170008B1 RID: 2225
		// (get) Token: 0x0600185F RID: 6239 RVA: 0x0006AA24 File Offset: 0x00068C24
		// (set) Token: 0x06001860 RID: 6240 RVA: 0x0006AA42 File Offset: 0x00068C42
		public unsafe static int Undef
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(MeshUtils.NativeFieldInfoPtr_Undef, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MeshUtils.NativeFieldInfoPtr_Undef, (void*)(&value));
			}
		}

		// Token: 0x0400115C RID: 4444
		private static readonly IntPtr NativeFieldInfoPtr_Undef;

		// Token: 0x0400115D RID: 4445
		private static readonly IntPtr NativeMethodInfoPtr_MakeEdge_Public_Static_Edge_Edge_0;

		// Token: 0x0400115E RID: 4446
		private static readonly IntPtr NativeMethodInfoPtr_Splice_Public_Static_Void_Edge_Edge_0;

		// Token: 0x0400115F RID: 4447
		private static readonly IntPtr NativeMethodInfoPtr_MakeVertex_Public_Static_Void_Edge_Vertex_0;

		// Token: 0x04001160 RID: 4448
		private static readonly IntPtr NativeMethodInfoPtr_MakeFace_Public_Static_Void_Edge_Face_0;

		// Token: 0x04001161 RID: 4449
		private static readonly IntPtr NativeMethodInfoPtr_KillEdge_Public_Static_Void_Edge_0;

		// Token: 0x04001162 RID: 4450
		private static readonly IntPtr NativeMethodInfoPtr_KillVertex_Public_Static_Void_Vertex_Vertex_0;

		// Token: 0x04001163 RID: 4451
		private static readonly IntPtr NativeMethodInfoPtr_KillFace_Public_Static_Void_Face_Face_0;

		// Token: 0x04001164 RID: 4452
		private static readonly IntPtr NativeMethodInfoPtr_FaceArea_Public_Static_Single_Face_0;

		// Token: 0x0200018F RID: 399
		public class Pooled<T> : Object where T : MeshUtils.Pooled<T>, new()
		{
			// Token: 0x06001861 RID: 6241 RVA: 0x0006AA54 File Offset: 0x00068C54
			[CallerCount(0)]
			public unsafe virtual void Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MeshUtils.Pooled<T>.NativeMethodInfoPtr_Reset_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001862 RID: 6242 RVA: 0x0006AAA4 File Offset: 0x00068CA4
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void OnFree()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MeshUtils.Pooled<T>.NativeMethodInfoPtr_OnFree_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001863 RID: 6243 RVA: 0x0006AAF4 File Offset: 0x00068CF4
			[CallerCount(10)]
			[CachedScanResults(RefRangeStart = 740580, RefRangeEnd = 740590, XrefRangeStart = 740567, XrefRangeEnd = 740580, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static T Create()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshUtils.Pooled<T>.NativeMethodInfoPtr_Create_Public_Static_T_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}

			// Token: 0x06001864 RID: 6244 RVA: 0x0006AB34 File Offset: 0x00068D34
			[CallerCount(10)]
			[CachedScanResults(RefRangeStart = 740601, RefRangeEnd = 740611, XrefRangeStart = 740590, XrefRangeEnd = 740601, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Free()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshUtils.Pooled<T>.NativeMethodInfoPtr_Free_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001865 RID: 6245 RVA: 0x0006AB78 File Offset: 0x00068D78
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Pooled()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MeshUtils.Pooled<T>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshUtils.Pooled<T>.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001866 RID: 6246 RVA: 0x0006ABC4 File Offset: 0x00068DC4
			// Note: this type is marked as 'beforefieldinit'.
			static Pooled()
			{
				Il2CppClassPointerStore<MeshUtils.Pooled<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MeshUtils>.NativeClassPtr, "Pooled`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MeshUtils.Pooled<T>>.NativeClassPtr);
				MeshUtils.Pooled<T>.NativeFieldInfoPtr__stack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshUtils.Pooled<T>>.NativeClassPtr, "_stack");
				MeshUtils.Pooled<T>.NativeMethodInfoPtr_Reset_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshUtils.Pooled<T>>.NativeClassPtr, 100665453);
				MeshUtils.Pooled<T>.NativeMethodInfoPtr_OnFree_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshUtils.Pooled<T>>.NativeClassPtr, 100665454);
				MeshUtils.Pooled<T>.NativeMethodInfoPtr_Create_Public_Static_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshUtils.Pooled<T>>.NativeClassPtr, 100665455);
				MeshUtils.Pooled<T>.NativeMethodInfoPtr_Free_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshUtils.Pooled<T>>.NativeClassPtr, 100665456);
				MeshUtils.Pooled<T>.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshUtils.Pooled<T>>.NativeClassPtr, 100665457);
			}

			// Token: 0x06001867 RID: 6247 RVA: 0x00003CC3 File Offset: 0x00001EC3
			public Pooled(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170008B2 RID: 2226
			// (get) Token: 0x06001868 RID: 6248 RVA: 0x0006ACA4 File Offset: 0x00068EA4
			// (set) Token: 0x06001869 RID: 6249 RVA: 0x0006ACCF File Offset: 0x00068ECF
			public unsafe static Stack<T> _stack
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(MeshUtils.Pooled<T>.NativeFieldInfoPtr__stack, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stack<T>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MeshUtils.Pooled<T>.NativeFieldInfoPtr__stack, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001165 RID: 4453
			private static readonly IntPtr NativeFieldInfoPtr__stack;

			// Token: 0x04001166 RID: 4454
			private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Abstract_Virtual_New_Void_0;

			// Token: 0x04001167 RID: 4455
			private static readonly IntPtr NativeMethodInfoPtr_OnFree_Public_Virtual_New_Void_0;

			// Token: 0x04001168 RID: 4456
			private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_T_0;

			// Token: 0x04001169 RID: 4457
			private static readonly IntPtr NativeMethodInfoPtr_Free_Public_Void_0;

			// Token: 0x0400116A RID: 4458
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
		}

		// Token: 0x02000190 RID: 400
		public class Vertex : MeshUtils.Pooled<MeshUtils.Vertex>
		{
			// Token: 0x0600186A RID: 6250 RVA: 0x0006ACE4 File Offset: 0x00068EE4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 740611, XrefRangeEnd = 740619, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MeshUtils.Vertex.NativeMethodInfoPtr_Reset_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600186B RID: 6251 RVA: 0x0006AD34 File Offset: 0x00068F34
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 740619, XrefRangeEnd = 740622, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Vertex()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MeshUtils.Vertex>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshUtils.Vertex.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600186C RID: 6252 RVA: 0x0006AD80 File Offset: 0x00068F80
			// Note: this type is marked as 'beforefieldinit'.
			static Vertex()
			{
				Il2CppClassPointerStore<MeshUtils.Vertex>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MeshUtils>.NativeClassPtr, "Vertex");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MeshUtils.Vertex>.NativeClassPtr);
				MeshUtils.Vertex.NativeFieldInfoPtr__prev = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshUtils.Vertex>.NativeClassPtr, "_prev");
				MeshUtils.Vertex.NativeFieldInfoPtr__next = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshUtils.Vertex>.NativeClassPtr, "_next");
				MeshUtils.Vertex.NativeFieldInfoPtr__anEdge = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshUtils.Vertex>.NativeClassPtr, "_anEdge");
				MeshUtils.Vertex.NativeFieldInfoPtr__coords = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshUtils.Vertex>.NativeClassPtr, "_coords");
				MeshUtils.Vertex.NativeFieldInfoPtr__s = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshUtils.Vertex>.NativeClassPtr, "_s");
				MeshUtils.Vertex.NativeFieldInfoPtr__t = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshUtils.Vertex>.NativeClassPtr, "_t");
				MeshUtils.Vertex.NativeFieldInfoPtr__pqHandle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshUtils.Vertex>.NativeClassPtr, "_pqHandle");
				MeshUtils.Vertex.NativeFieldInfoPtr__n = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshUtils.Vertex>.NativeClassPtr, "_n");
				MeshUtils.Vertex.NativeFieldInfoPtr__data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshUtils.Vertex>.NativeClassPtr, "_data");
				MeshUtils.Vertex.NativeMethodInfoPtr_Reset_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshUtils.Vertex>.NativeClassPtr, 100665458);
				MeshUtils.Vertex.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshUtils.Vertex>.NativeClassPtr, 100665459);
			}

			// Token: 0x0600186D RID: 6253 RVA: 0x0006AE87 File Offset: 0x00069087
			public Vertex(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170008B3 RID: 2227
			// (get) Token: 0x0600186E RID: 6254 RVA: 0x0006AE90 File Offset: 0x00069090
			// (set) Token: 0x0600186F RID: 6255 RVA: 0x0006AEC4 File Offset: 0x000690C4
			public unsafe MeshUtils.Vertex _prev
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshUtils.Vertex.NativeFieldInfoPtr__prev);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MeshUtils.Vertex>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshUtils.Vertex.NativeFieldInfoPtr__prev), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170008B4 RID: 2228
			// (get) Token: 0x06001870 RID: 6256 RVA: 0x0006AEEC File Offset: 0x000690EC
			// (set) Token: 0x06001871 RID: 6257 RVA: 0x0006AF20 File Offset: 0x00069120
			public unsafe MeshUtils.Vertex _next
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshUtils.Vertex.NativeFieldInfoPtr__next);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MeshUtils.Vertex>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshUtils.Vertex.NativeFieldInfoPtr__next), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170008B5 RID: 2229
			// (get) Token: 0x06001872 RID: 6258 RVA: 0x0006AF48 File Offset: 0x00069148
			// (set) Token: 0x06001873 RID: 6259 RVA: 0x0006AF7C File Offset: 0x0006917C
			public unsafe MeshUtils.Edge _anEdge
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshUtils.Vertex.NativeFieldInfoPtr__anEdge);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MeshUtils.Edge>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshUtils.Vertex.NativeFieldInfoPtr__anEdge), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170008B6 RID: 2230
			// (get) Token: 0x06001874 RID: 6260 RVA: 0x0006AFA4 File Offset: 0x000691A4
			// (set) Token: 0x06001875 RID: 6261 RVA: 0x0006AFCC File Offset: 0x000691CC
			public unsafe Vec3 _coords
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshUtils.Vertex.NativeFieldInfoPtr__coords);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshUtils.Vertex.NativeFieldInfoPtr__coords)) = value;
				}
			}

			// Token: 0x170008B7 RID: 2231
			// (get) Token: 0x06001876 RID: 6262 RVA: 0x0006AFF0 File Offset: 0x000691F0
			// (set) Token: 0x06001877 RID: 6263 RVA: 0x0006B018 File Offset: 0x00069218
			public unsafe float _s
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshUtils.Vertex.NativeFieldInfoPtr__s);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshUtils.Vertex.NativeFieldInfoPtr__s)) = value;
				}
			}

			// Token: 0x170008B8 RID: 2232
			// (get) Token: 0x06001878 RID: 6264 RVA: 0x0006B03C File Offset: 0x0006923C
			// (set) Token: 0x06001879 RID: 6265 RVA: 0x0006B064 File Offset: 0x00069264
			public unsafe float _t
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshUtils.Vertex.NativeFieldInfoPtr__t);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshUtils.Vertex.NativeFieldInfoPtr__t)) = value;
				}
			}

			// Token: 0x170008B9 RID: 2233
			// (get) Token: 0x0600187A RID: 6266 RVA: 0x0006B088 File Offset: 0x00069288
			// (set) Token: 0x0600187B RID: 6267 RVA: 0x0006B0B0 File Offset: 0x000692B0
			public unsafe PQHandle _pqHandle
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshUtils.Vertex.NativeFieldInfoPtr__pqHandle);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshUtils.Vertex.NativeFieldInfoPtr__pqHandle)) = value;
				}
			}

			// Token: 0x170008BA RID: 2234
			// (get) Token: 0x0600187C RID: 6268 RVA: 0x0006B0D4 File Offset: 0x000692D4
			// (set) Token: 0x0600187D RID: 6269 RVA: 0x0006B0FC File Offset: 0x000692FC
			public unsafe int _n
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshUtils.Vertex.NativeFieldInfoPtr__n);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshUtils.Vertex.NativeFieldInfoPtr__n)) = value;
				}
			}

			// Token: 0x170008BB RID: 2235
			// (get) Token: 0x0600187E RID: 6270 RVA: 0x0006B120 File Offset: 0x00069320
			// (set) Token: 0x0600187F RID: 6271 RVA: 0x0006B154 File Offset: 0x00069354
			public unsafe Object _data
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshUtils.Vertex.NativeFieldInfoPtr__data);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshUtils.Vertex.NativeFieldInfoPtr__data), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400116B RID: 4459
			private static readonly IntPtr NativeFieldInfoPtr__prev;

			// Token: 0x0400116C RID: 4460
			private static readonly IntPtr NativeFieldInfoPtr__next;

			// Token: 0x0400116D RID: 4461
			private static readonly IntPtr NativeFieldInfoPtr__anEdge;

			// Token: 0x0400116E RID: 4462
			private static readonly IntPtr NativeFieldInfoPtr__coords;

			// Token: 0x0400116F RID: 4463
			private static readonly IntPtr NativeFieldInfoPtr__s;

			// Token: 0x04001170 RID: 4464
			private static readonly IntPtr NativeFieldInfoPtr__t;

			// Token: 0x04001171 RID: 4465
			private static readonly IntPtr NativeFieldInfoPtr__pqHandle;

			// Token: 0x04001172 RID: 4466
			private static readonly IntPtr NativeFieldInfoPtr__n;

			// Token: 0x04001173 RID: 4467
			private static readonly IntPtr NativeFieldInfoPtr__data;

			// Token: 0x04001174 RID: 4468
			private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Virtual_Void_0;

			// Token: 0x04001175 RID: 4469
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000191 RID: 401
		public class Face : MeshUtils.Pooled<MeshUtils.Face>
		{
			// Token: 0x170008C3 RID: 2243
			// (get) Token: 0x06001880 RID: 6272 RVA: 0x0006B17C File Offset: 0x0006937C
			public unsafe int VertsCount
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshUtils.Face.NativeMethodInfoPtr_get_VertsCount_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001881 RID: 6273 RVA: 0x0006B1CC File Offset: 0x000693CC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 740622, XrefRangeEnd = 740626, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MeshUtils.Face.NativeMethodInfoPtr_Reset_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001882 RID: 6274 RVA: 0x0006B21C File Offset: 0x0006941C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 740626, XrefRangeEnd = 740629, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Face()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MeshUtils.Face>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshUtils.Face.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001883 RID: 6275 RVA: 0x0006B268 File Offset: 0x00069468
			// Note: this type is marked as 'beforefieldinit'.
			static Face()
			{
				Il2CppClassPointerStore<MeshUtils.Face>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MeshUtils>.NativeClassPtr, "Face");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MeshUtils.Face>.NativeClassPtr);
				MeshUtils.Face.NativeFieldInfoPtr__prev = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshUtils.Face>.NativeClassPtr, "_prev");
				MeshUtils.Face.NativeFieldInfoPtr__next = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshUtils.Face>.NativeClassPtr, "_next");
				MeshUtils.Face.NativeFieldInfoPtr__anEdge = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshUtils.Face>.NativeClassPtr, "_anEdge");
				MeshUtils.Face.NativeFieldInfoPtr__trail = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshUtils.Face>.NativeClassPtr, "_trail");
				MeshUtils.Face.NativeFieldInfoPtr__n = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshUtils.Face>.NativeClassPtr, "_n");
				MeshUtils.Face.NativeFieldInfoPtr__marked = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshUtils.Face>.NativeClassPtr, "_marked");
				MeshUtils.Face.NativeFieldInfoPtr__inside = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshUtils.Face>.NativeClassPtr, "_inside");
				MeshUtils.Face.NativeMethodInfoPtr_get_VertsCount_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshUtils.Face>.NativeClassPtr, 100665460);
				MeshUtils.Face.NativeMethodInfoPtr_Reset_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshUtils.Face>.NativeClassPtr, 100665461);
				MeshUtils.Face.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshUtils.Face>.NativeClassPtr, 100665462);
			}

			// Token: 0x06001884 RID: 6276 RVA: 0x0006B35B File Offset: 0x0006955B
			public Face(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170008BC RID: 2236
			// (get) Token: 0x06001885 RID: 6277 RVA: 0x0006B364 File Offset: 0x00069564
			// (set) Token: 0x06001886 RID: 6278 RVA: 0x0006B398 File Offset: 0x00069598
			public unsafe MeshUtils.Face _prev
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshUtils.Face.NativeFieldInfoPtr__prev);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MeshUtils.Face>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshUtils.Face.NativeFieldInfoPtr__prev), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170008BD RID: 2237
			// (get) Token: 0x06001887 RID: 6279 RVA: 0x0006B3C0 File Offset: 0x000695C0
			// (set) Token: 0x06001888 RID: 6280 RVA: 0x0006B3F4 File Offset: 0x000695F4
			public unsafe MeshUtils.Face _next
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshUtils.Face.NativeFieldInfoPtr__next);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MeshUtils.Face>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshUtils.Face.NativeFieldInfoPtr__next), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170008BE RID: 2238
			// (get) Token: 0x06001889 RID: 6281 RVA: 0x0006B41C File Offset: 0x0006961C
			// (set) Token: 0x0600188A RID: 6282 RVA: 0x0006B450 File Offset: 0x00069650
			public unsafe MeshUtils.Edge _anEdge
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshUtils.Face.NativeFieldInfoPtr__anEdge);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MeshUtils.Edge>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshUtils.Face.NativeFieldInfoPtr__anEdge), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170008BF RID: 2239
			// (get) Token: 0x0600188B RID: 6283 RVA: 0x0006B478 File Offset: 0x00069678
			// (set) Token: 0x0600188C RID: 6284 RVA: 0x0006B4AC File Offset: 0x000696AC
			public unsafe MeshUtils.Face _trail
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshUtils.Face.NativeFieldInfoPtr__trail);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MeshUtils.Face>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshUtils.Face.NativeFieldInfoPtr__trail), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170008C0 RID: 2240
			// (get) Token: 0x0600188D RID: 6285 RVA: 0x0006B4D4 File Offset: 0x000696D4
			// (set) Token: 0x0600188E RID: 6286 RVA: 0x0006B4FC File Offset: 0x000696FC
			public unsafe int _n
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshUtils.Face.NativeFieldInfoPtr__n);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshUtils.Face.NativeFieldInfoPtr__n)) = value;
				}
			}

			// Token: 0x170008C1 RID: 2241
			// (get) Token: 0x0600188F RID: 6287 RVA: 0x0006B520 File Offset: 0x00069720
			// (set) Token: 0x06001890 RID: 6288 RVA: 0x0006B548 File Offset: 0x00069748
			public unsafe bool _marked
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshUtils.Face.NativeFieldInfoPtr__marked);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshUtils.Face.NativeFieldInfoPtr__marked)) = value;
				}
			}

			// Token: 0x170008C2 RID: 2242
			// (get) Token: 0x06001891 RID: 6289 RVA: 0x0006B56C File Offset: 0x0006976C
			// (set) Token: 0x06001892 RID: 6290 RVA: 0x0006B594 File Offset: 0x00069794
			public unsafe bool _inside
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshUtils.Face.NativeFieldInfoPtr__inside);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshUtils.Face.NativeFieldInfoPtr__inside)) = value;
				}
			}

			// Token: 0x04001176 RID: 4470
			private static readonly IntPtr NativeFieldInfoPtr__prev;

			// Token: 0x04001177 RID: 4471
			private static readonly IntPtr NativeFieldInfoPtr__next;

			// Token: 0x04001178 RID: 4472
			private static readonly IntPtr NativeFieldInfoPtr__anEdge;

			// Token: 0x04001179 RID: 4473
			private static readonly IntPtr NativeFieldInfoPtr__trail;

			// Token: 0x0400117A RID: 4474
			private static readonly IntPtr NativeFieldInfoPtr__n;

			// Token: 0x0400117B RID: 4475
			private static readonly IntPtr NativeFieldInfoPtr__marked;

			// Token: 0x0400117C RID: 4476
			private static readonly IntPtr NativeFieldInfoPtr__inside;

			// Token: 0x0400117D RID: 4477
			private static readonly IntPtr NativeMethodInfoPtr_get_VertsCount_Internal_get_Int32_0;

			// Token: 0x0400117E RID: 4478
			private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Virtual_Void_0;

			// Token: 0x0400117F RID: 4479
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000192 RID: 402
		public sealed class EdgePair : ValueType
		{
			// Token: 0x06001893 RID: 6291 RVA: 0x0006B5B8 File Offset: 0x000697B8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 740629, XrefRangeEnd = 740638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static MeshUtils.EdgePair Create()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshUtils.EdgePair.NativeMethodInfoPtr_Create_Public_Static_EdgePair_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new MeshUtils.EdgePair(intPtr);
			}

			// Token: 0x06001894 RID: 6292 RVA: 0x0006B5F4 File Offset: 0x000697F4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 740638, XrefRangeEnd = 740640, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshUtils.EdgePair.NativeMethodInfoPtr_Reset_Public_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001895 RID: 6293 RVA: 0x0006B63C File Offset: 0x0006983C
			// Note: this type is marked as 'beforefieldinit'.
			static EdgePair()
			{
				Il2CppClassPointerStore<MeshUtils.EdgePair>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MeshUtils>.NativeClassPtr, "EdgePair");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MeshUtils.EdgePair>.NativeClassPtr);
				MeshUtils.EdgePair.NativeFieldInfoPtr__e = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshUtils.EdgePair>.NativeClassPtr, "_e");
				MeshUtils.EdgePair.NativeFieldInfoPtr__eSym = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshUtils.EdgePair>.NativeClassPtr, "_eSym");
				MeshUtils.EdgePair.NativeMethodInfoPtr_Create_Public_Static_EdgePair_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshUtils.EdgePair>.NativeClassPtr, 100665463);
				MeshUtils.EdgePair.NativeMethodInfoPtr_Reset_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshUtils.EdgePair>.NativeClassPtr, 100665464);
			}

			// Token: 0x06001896 RID: 6294 RVA: 0x0001105C File Offset: 0x0000F25C
			public EdgePair(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06001897 RID: 6295 RVA: 0x0006B6B7 File Offset: 0x000698B7
			public EdgePair()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MeshUtils.EdgePair>.NativeClassPtr))
			{
			}

			// Token: 0x170008C4 RID: 2244
			// (get) Token: 0x06001898 RID: 6296 RVA: 0x0006B6CC File Offset: 0x000698CC
			// (set) Token: 0x06001899 RID: 6297 RVA: 0x0006B700 File Offset: 0x00069900
			public unsafe MeshUtils.Edge _e
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshUtils.EdgePair.NativeFieldInfoPtr__e);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MeshUtils.Edge>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshUtils.EdgePair.NativeFieldInfoPtr__e), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170008C5 RID: 2245
			// (get) Token: 0x0600189A RID: 6298 RVA: 0x0006B728 File Offset: 0x00069928
			// (set) Token: 0x0600189B RID: 6299 RVA: 0x0006B75C File Offset: 0x0006995C
			public unsafe MeshUtils.Edge _eSym
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshUtils.EdgePair.NativeFieldInfoPtr__eSym);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MeshUtils.Edge>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshUtils.EdgePair.NativeFieldInfoPtr__eSym), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001180 RID: 4480
			private static readonly IntPtr NativeFieldInfoPtr__e;

			// Token: 0x04001181 RID: 4481
			private static readonly IntPtr NativeFieldInfoPtr__eSym;

			// Token: 0x04001182 RID: 4482
			private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_EdgePair_0;

			// Token: 0x04001183 RID: 4483
			private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Void_0;
		}

		// Token: 0x02000193 RID: 403
		public class Edge : MeshUtils.Pooled<MeshUtils.Edge>
		{
			// Token: 0x170008CF RID: 2255
			// (get) Token: 0x0600189C RID: 6300 RVA: 0x0006B784 File Offset: 0x00069984
			// (set) Token: 0x0600189D RID: 6301 RVA: 0x0006B7DC File Offset: 0x000699DC
			public unsafe MeshUtils.Face _Rface
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshUtils.Edge.NativeMethodInfoPtr_get__Rface_Internal_get_Face_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<MeshUtils.Face>(intPtr3) : null;
				}
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 740640, XrefRangeEnd = 740642, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshUtils.Edge.NativeMethodInfoPtr_set__Rface_Internal_set_Void_Face_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x170008D0 RID: 2256
			// (get) Token: 0x0600189E RID: 6302 RVA: 0x0006B838 File Offset: 0x00069A38
			// (set) Token: 0x0600189F RID: 6303 RVA: 0x0006B890 File Offset: 0x00069A90
			public unsafe MeshUtils.Vertex _Dst
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshUtils.Edge.NativeMethodInfoPtr_get__Dst_Internal_get_Vertex_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<MeshUtils.Vertex>(intPtr3) : null;
				}
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 740642, XrefRangeEnd = 740644, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshUtils.Edge.NativeMethodInfoPtr_set__Dst_Internal_set_Void_Vertex_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x170008D1 RID: 2257
			// (get) Token: 0x060018A0 RID: 6304 RVA: 0x0006B8EC File Offset: 0x00069AEC
			// (set) Token: 0x060018A1 RID: 6305 RVA: 0x0006B944 File Offset: 0x00069B44
			public unsafe MeshUtils.Edge _Oprev
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshUtils.Edge.NativeMethodInfoPtr_get__Oprev_Internal_get_Edge_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<MeshUtils.Edge>(intPtr3) : null;
				}
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 740644, XrefRangeEnd = 740646, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshUtils.Edge.NativeMethodInfoPtr_set__Oprev_Internal_set_Void_Edge_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x170008D2 RID: 2258
			// (get) Token: 0x060018A2 RID: 6306 RVA: 0x0006B9A0 File Offset: 0x00069BA0
			// (set) Token: 0x060018A3 RID: 6307 RVA: 0x0006B9F8 File Offset: 0x00069BF8
			public unsafe MeshUtils.Edge _Lprev
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshUtils.Edge.NativeMethodInfoPtr_get__Lprev_Internal_get_Edge_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<MeshUtils.Edge>(intPtr3) : null;
				}
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 740646, XrefRangeEnd = 740648, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshUtils.Edge.NativeMethodInfoPtr_set__Lprev_Internal_set_Void_Edge_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x170008D3 RID: 2259
			// (get) Token: 0x060018A4 RID: 6308 RVA: 0x0006BA54 File Offset: 0x00069C54
			// (set) Token: 0x060018A5 RID: 6309 RVA: 0x0006BAAC File Offset: 0x00069CAC
			public unsafe MeshUtils.Edge _Dprev
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshUtils.Edge.NativeMethodInfoPtr_get__Dprev_Internal_get_Edge_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<MeshUtils.Edge>(intPtr3) : null;
				}
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 740648, XrefRangeEnd = 740650, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshUtils.Edge.NativeMethodInfoPtr_set__Dprev_Internal_set_Void_Edge_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x170008D4 RID: 2260
			// (get) Token: 0x060018A6 RID: 6310 RVA: 0x0006BB08 File Offset: 0x00069D08
			// (set) Token: 0x060018A7 RID: 6311 RVA: 0x0006BB60 File Offset: 0x00069D60
			public unsafe MeshUtils.Edge _Rprev
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshUtils.Edge.NativeMethodInfoPtr_get__Rprev_Internal_get_Edge_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<MeshUtils.Edge>(intPtr3) : null;
				}
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 740650, XrefRangeEnd = 740652, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshUtils.Edge.NativeMethodInfoPtr_set__Rprev_Internal_set_Void_Edge_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x170008D5 RID: 2261
			// (get) Token: 0x060018A8 RID: 6312 RVA: 0x0006BBBC File Offset: 0x00069DBC
			// (set) Token: 0x060018A9 RID: 6313 RVA: 0x0006BC14 File Offset: 0x00069E14
			public unsafe MeshUtils.Edge _Dnext
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshUtils.Edge.NativeMethodInfoPtr_get__Dnext_Internal_get_Edge_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<MeshUtils.Edge>(intPtr3) : null;
				}
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 740652, XrefRangeEnd = 740654, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshUtils.Edge.NativeMethodInfoPtr_set__Dnext_Internal_set_Void_Edge_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x170008D6 RID: 2262
			// (get) Token: 0x060018AA RID: 6314 RVA: 0x0006BC70 File Offset: 0x00069E70
			// (set) Token: 0x060018AB RID: 6315 RVA: 0x0006BCC8 File Offset: 0x00069EC8
			public unsafe MeshUtils.Edge _Rnext
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshUtils.Edge.NativeMethodInfoPtr_get__Rnext_Internal_get_Edge_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<MeshUtils.Edge>(intPtr3) : null;
				}
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 740654, XrefRangeEnd = 740656, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshUtils.Edge.NativeMethodInfoPtr_set__Rnext_Internal_set_Void_Edge_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x060018AC RID: 6316 RVA: 0x0006BD24 File Offset: 0x00069F24
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 740656, XrefRangeEnd = 740657, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void EnsureFirst(ref MeshUtils.Edge e)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(e);
					ptr2 = &intPtr;
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(MeshUtils.Edge.NativeMethodInfoPtr_EnsureFirst_Internal_Static_Void_byref_Edge_0, 0, (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
					IntPtr intPtr4 = intPtr;
					e = ((intPtr4 == 0) ? null : new MeshUtils.Edge(intPtr4));
				}
			}

			// Token: 0x060018AD RID: 6317 RVA: 0x0006BD90 File Offset: 0x00069F90
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 740657, XrefRangeEnd = 740666, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MeshUtils.Edge.NativeMethodInfoPtr_Reset_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060018AE RID: 6318 RVA: 0x0006BDE0 File Offset: 0x00069FE0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 740666, XrefRangeEnd = 740669, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Edge()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MeshUtils.Edge>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshUtils.Edge.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060018AF RID: 6319 RVA: 0x0006BE2C File Offset: 0x0006A02C
			// Note: this type is marked as 'beforefieldinit'.
			static Edge()
			{
				Il2CppClassPointerStore<MeshUtils.Edge>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MeshUtils>.NativeClassPtr, "Edge");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MeshUtils.Edge>.NativeClassPtr);
				MeshUtils.Edge.NativeFieldInfoPtr__pair = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshUtils.Edge>.NativeClassPtr, "_pair");
				MeshUtils.Edge.NativeFieldInfoPtr__next = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshUtils.Edge>.NativeClassPtr, "_next");
				MeshUtils.Edge.NativeFieldInfoPtr__Sym = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshUtils.Edge>.NativeClassPtr, "_Sym");
				MeshUtils.Edge.NativeFieldInfoPtr__Onext = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshUtils.Edge>.NativeClassPtr, "_Onext");
				MeshUtils.Edge.NativeFieldInfoPtr__Lnext = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshUtils.Edge>.NativeClassPtr, "_Lnext");
				MeshUtils.Edge.NativeFieldInfoPtr__Org = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshUtils.Edge>.NativeClassPtr, "_Org");
				MeshUtils.Edge.NativeFieldInfoPtr__Lface = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshUtils.Edge>.NativeClassPtr, "_Lface");
				MeshUtils.Edge.NativeFieldInfoPtr__activeRegion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshUtils.Edge>.NativeClassPtr, "_activeRegion");
				MeshUtils.Edge.NativeFieldInfoPtr__winding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshUtils.Edge>.NativeClassPtr, "_winding");
				MeshUtils.Edge.NativeMethodInfoPtr_get__Rface_Internal_get_Face_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshUtils.Edge>.NativeClassPtr, 100665465);
				MeshUtils.Edge.NativeMethodInfoPtr_set__Rface_Internal_set_Void_Face_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshUtils.Edge>.NativeClassPtr, 100665466);
				MeshUtils.Edge.NativeMethodInfoPtr_get__Dst_Internal_get_Vertex_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshUtils.Edge>.NativeClassPtr, 100665467);
				MeshUtils.Edge.NativeMethodInfoPtr_set__Dst_Internal_set_Void_Vertex_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshUtils.Edge>.NativeClassPtr, 100665468);
				MeshUtils.Edge.NativeMethodInfoPtr_get__Oprev_Internal_get_Edge_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshUtils.Edge>.NativeClassPtr, 100665469);
				MeshUtils.Edge.NativeMethodInfoPtr_set__Oprev_Internal_set_Void_Edge_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshUtils.Edge>.NativeClassPtr, 100665470);
				MeshUtils.Edge.NativeMethodInfoPtr_get__Lprev_Internal_get_Edge_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshUtils.Edge>.NativeClassPtr, 100665471);
				MeshUtils.Edge.NativeMethodInfoPtr_set__Lprev_Internal_set_Void_Edge_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshUtils.Edge>.NativeClassPtr, 100665472);
				MeshUtils.Edge.NativeMethodInfoPtr_get__Dprev_Internal_get_Edge_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshUtils.Edge>.NativeClassPtr, 100665473);
				MeshUtils.Edge.NativeMethodInfoPtr_set__Dprev_Internal_set_Void_Edge_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshUtils.Edge>.NativeClassPtr, 100665474);
				MeshUtils.Edge.NativeMethodInfoPtr_get__Rprev_Internal_get_Edge_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshUtils.Edge>.NativeClassPtr, 100665475);
				MeshUtils.Edge.NativeMethodInfoPtr_set__Rprev_Internal_set_Void_Edge_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshUtils.Edge>.NativeClassPtr, 100665476);
				MeshUtils.Edge.NativeMethodInfoPtr_get__Dnext_Internal_get_Edge_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshUtils.Edge>.NativeClassPtr, 100665477);
				MeshUtils.Edge.NativeMethodInfoPtr_set__Dnext_Internal_set_Void_Edge_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshUtils.Edge>.NativeClassPtr, 100665478);
				MeshUtils.Edge.NativeMethodInfoPtr_get__Rnext_Internal_get_Edge_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshUtils.Edge>.NativeClassPtr, 100665479);
				MeshUtils.Edge.NativeMethodInfoPtr_set__Rnext_Internal_set_Void_Edge_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshUtils.Edge>.NativeClassPtr, 100665480);
				MeshUtils.Edge.NativeMethodInfoPtr_EnsureFirst_Internal_Static_Void_byref_Edge_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshUtils.Edge>.NativeClassPtr, 100665481);
				MeshUtils.Edge.NativeMethodInfoPtr_Reset_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshUtils.Edge>.NativeClassPtr, 100665482);
				MeshUtils.Edge.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshUtils.Edge>.NativeClassPtr, 100665483);
			}

			// Token: 0x060018B0 RID: 6320 RVA: 0x0006C087 File Offset: 0x0006A287
			public Edge(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170008C6 RID: 2246
			// (get) Token: 0x060018B1 RID: 6321 RVA: 0x0006C090 File Offset: 0x0006A290
			// (set) Token: 0x060018B2 RID: 6322 RVA: 0x0006C0C2 File Offset: 0x0006A2C2
			public MeshUtils.EdgePair _pair
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshUtils.Edge.NativeFieldInfoPtr__pair);
					return new MeshUtils.EdgePair(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<MeshUtils.EdgePair>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshUtils.Edge.NativeFieldInfoPtr__pair), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<MeshUtils.EdgePair>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x170008C7 RID: 2247
			// (get) Token: 0x060018B3 RID: 6323 RVA: 0x0006C0F8 File Offset: 0x0006A2F8
			// (set) Token: 0x060018B4 RID: 6324 RVA: 0x0006C12C File Offset: 0x0006A32C
			public unsafe MeshUtils.Edge _next
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshUtils.Edge.NativeFieldInfoPtr__next);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MeshUtils.Edge>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshUtils.Edge.NativeFieldInfoPtr__next), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170008C8 RID: 2248
			// (get) Token: 0x060018B5 RID: 6325 RVA: 0x0006C154 File Offset: 0x0006A354
			// (set) Token: 0x060018B6 RID: 6326 RVA: 0x0006C188 File Offset: 0x0006A388
			public unsafe MeshUtils.Edge _Sym
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshUtils.Edge.NativeFieldInfoPtr__Sym);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MeshUtils.Edge>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshUtils.Edge.NativeFieldInfoPtr__Sym), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170008C9 RID: 2249
			// (get) Token: 0x060018B7 RID: 6327 RVA: 0x0006C1B0 File Offset: 0x0006A3B0
			// (set) Token: 0x060018B8 RID: 6328 RVA: 0x0006C1E4 File Offset: 0x0006A3E4
			public unsafe MeshUtils.Edge _Onext
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshUtils.Edge.NativeFieldInfoPtr__Onext);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MeshUtils.Edge>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshUtils.Edge.NativeFieldInfoPtr__Onext), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170008CA RID: 2250
			// (get) Token: 0x060018B9 RID: 6329 RVA: 0x0006C20C File Offset: 0x0006A40C
			// (set) Token: 0x060018BA RID: 6330 RVA: 0x0006C240 File Offset: 0x0006A440
			public unsafe MeshUtils.Edge _Lnext
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshUtils.Edge.NativeFieldInfoPtr__Lnext);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MeshUtils.Edge>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshUtils.Edge.NativeFieldInfoPtr__Lnext), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170008CB RID: 2251
			// (get) Token: 0x060018BB RID: 6331 RVA: 0x0006C268 File Offset: 0x0006A468
			// (set) Token: 0x060018BC RID: 6332 RVA: 0x0006C29C File Offset: 0x0006A49C
			public unsafe MeshUtils.Vertex _Org
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshUtils.Edge.NativeFieldInfoPtr__Org);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MeshUtils.Vertex>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshUtils.Edge.NativeFieldInfoPtr__Org), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170008CC RID: 2252
			// (get) Token: 0x060018BD RID: 6333 RVA: 0x0006C2C4 File Offset: 0x0006A4C4
			// (set) Token: 0x060018BE RID: 6334 RVA: 0x0006C2F8 File Offset: 0x0006A4F8
			public unsafe MeshUtils.Face _Lface
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshUtils.Edge.NativeFieldInfoPtr__Lface);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MeshUtils.Face>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshUtils.Edge.NativeFieldInfoPtr__Lface), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170008CD RID: 2253
			// (get) Token: 0x060018BF RID: 6335 RVA: 0x0006C320 File Offset: 0x0006A520
			// (set) Token: 0x060018C0 RID: 6336 RVA: 0x0006C354 File Offset: 0x0006A554
			public unsafe Tess.ActiveRegion _activeRegion
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshUtils.Edge.NativeFieldInfoPtr__activeRegion);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Tess.ActiveRegion>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshUtils.Edge.NativeFieldInfoPtr__activeRegion), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170008CE RID: 2254
			// (get) Token: 0x060018C1 RID: 6337 RVA: 0x0006C37C File Offset: 0x0006A57C
			// (set) Token: 0x060018C2 RID: 6338 RVA: 0x0006C3A4 File Offset: 0x0006A5A4
			public unsafe int _winding
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshUtils.Edge.NativeFieldInfoPtr__winding);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshUtils.Edge.NativeFieldInfoPtr__winding)) = value;
				}
			}

			// Token: 0x04001184 RID: 4484
			private static readonly IntPtr NativeFieldInfoPtr__pair;

			// Token: 0x04001185 RID: 4485
			private static readonly IntPtr NativeFieldInfoPtr__next;

			// Token: 0x04001186 RID: 4486
			private static readonly IntPtr NativeFieldInfoPtr__Sym;

			// Token: 0x04001187 RID: 4487
			private static readonly IntPtr NativeFieldInfoPtr__Onext;

			// Token: 0x04001188 RID: 4488
			private static readonly IntPtr NativeFieldInfoPtr__Lnext;

			// Token: 0x04001189 RID: 4489
			private static readonly IntPtr NativeFieldInfoPtr__Org;

			// Token: 0x0400118A RID: 4490
			private static readonly IntPtr NativeFieldInfoPtr__Lface;

			// Token: 0x0400118B RID: 4491
			private static readonly IntPtr NativeFieldInfoPtr__activeRegion;

			// Token: 0x0400118C RID: 4492
			private static readonly IntPtr NativeFieldInfoPtr__winding;

			// Token: 0x0400118D RID: 4493
			private static readonly IntPtr NativeMethodInfoPtr_get__Rface_Internal_get_Face_0;

			// Token: 0x0400118E RID: 4494
			private static readonly IntPtr NativeMethodInfoPtr_set__Rface_Internal_set_Void_Face_0;

			// Token: 0x0400118F RID: 4495
			private static readonly IntPtr NativeMethodInfoPtr_get__Dst_Internal_get_Vertex_0;

			// Token: 0x04001190 RID: 4496
			private static readonly IntPtr NativeMethodInfoPtr_set__Dst_Internal_set_Void_Vertex_0;

			// Token: 0x04001191 RID: 4497
			private static readonly IntPtr NativeMethodInfoPtr_get__Oprev_Internal_get_Edge_0;

			// Token: 0x04001192 RID: 4498
			private static readonly IntPtr NativeMethodInfoPtr_set__Oprev_Internal_set_Void_Edge_0;

			// Token: 0x04001193 RID: 4499
			private static readonly IntPtr NativeMethodInfoPtr_get__Lprev_Internal_get_Edge_0;

			// Token: 0x04001194 RID: 4500
			private static readonly IntPtr NativeMethodInfoPtr_set__Lprev_Internal_set_Void_Edge_0;

			// Token: 0x04001195 RID: 4501
			private static readonly IntPtr NativeMethodInfoPtr_get__Dprev_Internal_get_Edge_0;

			// Token: 0x04001196 RID: 4502
			private static readonly IntPtr NativeMethodInfoPtr_set__Dprev_Internal_set_Void_Edge_0;

			// Token: 0x04001197 RID: 4503
			private static readonly IntPtr NativeMethodInfoPtr_get__Rprev_Internal_get_Edge_0;

			// Token: 0x04001198 RID: 4504
			private static readonly IntPtr NativeMethodInfoPtr_set__Rprev_Internal_set_Void_Edge_0;

			// Token: 0x04001199 RID: 4505
			private static readonly IntPtr NativeMethodInfoPtr_get__Dnext_Internal_get_Edge_0;

			// Token: 0x0400119A RID: 4506
			private static readonly IntPtr NativeMethodInfoPtr_set__Dnext_Internal_set_Void_Edge_0;

			// Token: 0x0400119B RID: 4507
			private static readonly IntPtr NativeMethodInfoPtr_get__Rnext_Internal_get_Edge_0;

			// Token: 0x0400119C RID: 4508
			private static readonly IntPtr NativeMethodInfoPtr_set__Rnext_Internal_set_Void_Edge_0;

			// Token: 0x0400119D RID: 4509
			private static readonly IntPtr NativeMethodInfoPtr_EnsureFirst_Internal_Static_Void_byref_Edge_0;

			// Token: 0x0400119E RID: 4510
			private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Virtual_Void_0;

			// Token: 0x0400119F RID: 4511
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
