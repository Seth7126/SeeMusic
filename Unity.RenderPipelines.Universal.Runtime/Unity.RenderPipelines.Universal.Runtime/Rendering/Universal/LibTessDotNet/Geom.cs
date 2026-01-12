using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.Universal.LibTessDotNet
{
	// Token: 0x0200018B RID: 395
	public static class Geom : Object
	{
		// Token: 0x06001821 RID: 6177 RVA: 0x000691AC File Offset: 0x000673AC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 740266, RefRangeEnd = 740270, XrefRangeStart = 740266, XrefRangeEnd = 740266, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsWindingInside(WindingRule rule, int n)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref rule;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref n;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Geom.NativeMethodInfoPtr_IsWindingInside_Public_Static_Boolean_WindingRule_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001822 RID: 6178 RVA: 0x00069214 File Offset: 0x00067414
		[CallerCount(0)]
		public unsafe static bool VertCCW(MeshUtils.Vertex u, MeshUtils.Vertex v, MeshUtils.Vertex w)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(u);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(v);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(w);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Geom.NativeMethodInfoPtr_VertCCW_Public_Static_Boolean_Vertex_Vertex_Vertex_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001823 RID: 6179 RVA: 0x0006929C File Offset: 0x0006749C
		[CallerCount(0)]
		public unsafe static bool VertEq(MeshUtils.Vertex lhs, MeshUtils.Vertex rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(lhs);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rhs);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Geom.NativeMethodInfoPtr_VertEq_Public_Static_Boolean_Vertex_Vertex_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001824 RID: 6180 RVA: 0x0006930C File Offset: 0x0006750C
		[CallerCount(0)]
		public unsafe static bool VertLeq(MeshUtils.Vertex lhs, MeshUtils.Vertex rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(lhs);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rhs);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Geom.NativeMethodInfoPtr_VertLeq_Public_Static_Boolean_Vertex_Vertex_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001825 RID: 6181 RVA: 0x0006937C File Offset: 0x0006757C
		[CallerCount(0)]
		public unsafe static float EdgeEval(MeshUtils.Vertex u, MeshUtils.Vertex v, MeshUtils.Vertex w)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(u);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(v);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(w);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Geom.NativeMethodInfoPtr_EdgeEval_Public_Static_Single_Vertex_Vertex_Vertex_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001826 RID: 6182 RVA: 0x00069404 File Offset: 0x00067604
		[CallerCount(0)]
		public unsafe static float EdgeSign(MeshUtils.Vertex u, MeshUtils.Vertex v, MeshUtils.Vertex w)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(u);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(v);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(w);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Geom.NativeMethodInfoPtr_EdgeSign_Public_Static_Single_Vertex_Vertex_Vertex_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001827 RID: 6183 RVA: 0x0006948C File Offset: 0x0006768C
		[CallerCount(0)]
		public unsafe static bool TransLeq(MeshUtils.Vertex lhs, MeshUtils.Vertex rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(lhs);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rhs);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Geom.NativeMethodInfoPtr_TransLeq_Public_Static_Boolean_Vertex_Vertex_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001828 RID: 6184 RVA: 0x000694FC File Offset: 0x000676FC
		[CallerCount(0)]
		public unsafe static float TransEval(MeshUtils.Vertex u, MeshUtils.Vertex v, MeshUtils.Vertex w)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(u);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(v);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(w);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Geom.NativeMethodInfoPtr_TransEval_Public_Static_Single_Vertex_Vertex_Vertex_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001829 RID: 6185 RVA: 0x00069584 File Offset: 0x00067784
		[CallerCount(0)]
		public unsafe static float TransSign(MeshUtils.Vertex u, MeshUtils.Vertex v, MeshUtils.Vertex w)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(u);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(v);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(w);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Geom.NativeMethodInfoPtr_TransSign_Public_Static_Single_Vertex_Vertex_Vertex_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600182A RID: 6186 RVA: 0x0006960C File Offset: 0x0006780C
		[CallerCount(0)]
		public unsafe static bool EdgeGoesLeft(MeshUtils.Edge e)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Geom.NativeMethodInfoPtr_EdgeGoesLeft_Public_Static_Boolean_Edge_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600182B RID: 6187 RVA: 0x00069664 File Offset: 0x00067864
		[CallerCount(0)]
		public unsafe static bool EdgeGoesRight(MeshUtils.Edge e)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Geom.NativeMethodInfoPtr_EdgeGoesRight_Public_Static_Boolean_Edge_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600182C RID: 6188 RVA: 0x000696BC File Offset: 0x000678BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 740270, XrefRangeEnd = 740273, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float VertL1dist(MeshUtils.Vertex u, MeshUtils.Vertex v)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(u);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(v);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Geom.NativeMethodInfoPtr_VertL1dist_Public_Static_Single_Vertex_Vertex_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600182D RID: 6189 RVA: 0x0006972C File Offset: 0x0006792C
		[CallerCount(0)]
		public unsafe static void AddWinding(MeshUtils.Edge eDst, MeshUtils.Edge eSrc)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(eDst);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(eSrc);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Geom.NativeMethodInfoPtr_AddWinding_Public_Static_Void_Edge_Edge_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600182E RID: 6190 RVA: 0x00069790 File Offset: 0x00067990
		[CallerCount(0)]
		public unsafe static float Interpolate(float a, float x, float b, float y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref a;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Geom.NativeMethodInfoPtr_Interpolate_Public_Static_Single_Single_Single_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600182F RID: 6191 RVA: 0x0006981C File Offset: 0x00067A1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 740273, XrefRangeEnd = 740275, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Swap(ref MeshUtils.Vertex a, ref MeshUtils.Vertex b)
		{
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.Il2CppObjectBaseToPtr(a);
				ptr2 = &intPtr;
			}
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = IL2CPP.Il2CppObjectBaseToPtr(b);
			ptr3 = &intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(Geom.NativeMethodInfoPtr_Swap_Private_Static_Void_byref_Vertex_byref_Vertex_0, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			a = ((intPtr5 == 0) ? null : new MeshUtils.Vertex(intPtr5));
			IntPtr intPtr6 = intPtr2;
			b = ((intPtr6 == 0) ? null : new MeshUtils.Vertex(intPtr6));
		}

		// Token: 0x06001830 RID: 6192 RVA: 0x000698C0 File Offset: 0x00067AC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 740275, XrefRangeEnd = 740303, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void EdgeIntersect(MeshUtils.Vertex o1, MeshUtils.Vertex d1, MeshUtils.Vertex o2, MeshUtils.Vertex d2, MeshUtils.Vertex v)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(o1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(d1);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(o2);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(d2);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(v);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Geom.NativeMethodInfoPtr_EdgeIntersect_Public_Static_Void_Vertex_Vertex_Vertex_Vertex_Vertex_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001831 RID: 6193 RVA: 0x0006996C File Offset: 0x00067B6C
		// Note: this type is marked as 'beforefieldinit'.
		static Geom()
		{
			Il2CppClassPointerStore<Geom>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal.LibTessDotNet", "Geom");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Geom>.NativeClassPtr);
			Geom.NativeMethodInfoPtr_IsWindingInside_Public_Static_Boolean_WindingRule_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Geom>.NativeClassPtr, 100665408);
			Geom.NativeMethodInfoPtr_VertCCW_Public_Static_Boolean_Vertex_Vertex_Vertex_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Geom>.NativeClassPtr, 100665409);
			Geom.NativeMethodInfoPtr_VertEq_Public_Static_Boolean_Vertex_Vertex_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Geom>.NativeClassPtr, 100665410);
			Geom.NativeMethodInfoPtr_VertLeq_Public_Static_Boolean_Vertex_Vertex_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Geom>.NativeClassPtr, 100665411);
			Geom.NativeMethodInfoPtr_EdgeEval_Public_Static_Single_Vertex_Vertex_Vertex_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Geom>.NativeClassPtr, 100665412);
			Geom.NativeMethodInfoPtr_EdgeSign_Public_Static_Single_Vertex_Vertex_Vertex_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Geom>.NativeClassPtr, 100665413);
			Geom.NativeMethodInfoPtr_TransLeq_Public_Static_Boolean_Vertex_Vertex_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Geom>.NativeClassPtr, 100665414);
			Geom.NativeMethodInfoPtr_TransEval_Public_Static_Single_Vertex_Vertex_Vertex_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Geom>.NativeClassPtr, 100665415);
			Geom.NativeMethodInfoPtr_TransSign_Public_Static_Single_Vertex_Vertex_Vertex_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Geom>.NativeClassPtr, 100665416);
			Geom.NativeMethodInfoPtr_EdgeGoesLeft_Public_Static_Boolean_Edge_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Geom>.NativeClassPtr, 100665417);
			Geom.NativeMethodInfoPtr_EdgeGoesRight_Public_Static_Boolean_Edge_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Geom>.NativeClassPtr, 100665418);
			Geom.NativeMethodInfoPtr_VertL1dist_Public_Static_Single_Vertex_Vertex_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Geom>.NativeClassPtr, 100665419);
			Geom.NativeMethodInfoPtr_AddWinding_Public_Static_Void_Edge_Edge_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Geom>.NativeClassPtr, 100665420);
			Geom.NativeMethodInfoPtr_Interpolate_Public_Static_Single_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Geom>.NativeClassPtr, 100665421);
			Geom.NativeMethodInfoPtr_Swap_Private_Static_Void_byref_Vertex_byref_Vertex_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Geom>.NativeClassPtr, 100665422);
			Geom.NativeMethodInfoPtr_EdgeIntersect_Public_Static_Void_Vertex_Vertex_Vertex_Vertex_Vertex_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Geom>.NativeClassPtr, 100665423);
		}

		// Token: 0x06001832 RID: 6194 RVA: 0x00003CC3 File Offset: 0x00001EC3
		public Geom(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400112D RID: 4397
		private static readonly IntPtr NativeMethodInfoPtr_IsWindingInside_Public_Static_Boolean_WindingRule_Int32_0;

		// Token: 0x0400112E RID: 4398
		private static readonly IntPtr NativeMethodInfoPtr_VertCCW_Public_Static_Boolean_Vertex_Vertex_Vertex_0;

		// Token: 0x0400112F RID: 4399
		private static readonly IntPtr NativeMethodInfoPtr_VertEq_Public_Static_Boolean_Vertex_Vertex_0;

		// Token: 0x04001130 RID: 4400
		private static readonly IntPtr NativeMethodInfoPtr_VertLeq_Public_Static_Boolean_Vertex_Vertex_0;

		// Token: 0x04001131 RID: 4401
		private static readonly IntPtr NativeMethodInfoPtr_EdgeEval_Public_Static_Single_Vertex_Vertex_Vertex_0;

		// Token: 0x04001132 RID: 4402
		private static readonly IntPtr NativeMethodInfoPtr_EdgeSign_Public_Static_Single_Vertex_Vertex_Vertex_0;

		// Token: 0x04001133 RID: 4403
		private static readonly IntPtr NativeMethodInfoPtr_TransLeq_Public_Static_Boolean_Vertex_Vertex_0;

		// Token: 0x04001134 RID: 4404
		private static readonly IntPtr NativeMethodInfoPtr_TransEval_Public_Static_Single_Vertex_Vertex_Vertex_0;

		// Token: 0x04001135 RID: 4405
		private static readonly IntPtr NativeMethodInfoPtr_TransSign_Public_Static_Single_Vertex_Vertex_Vertex_0;

		// Token: 0x04001136 RID: 4406
		private static readonly IntPtr NativeMethodInfoPtr_EdgeGoesLeft_Public_Static_Boolean_Edge_0;

		// Token: 0x04001137 RID: 4407
		private static readonly IntPtr NativeMethodInfoPtr_EdgeGoesRight_Public_Static_Boolean_Edge_0;

		// Token: 0x04001138 RID: 4408
		private static readonly IntPtr NativeMethodInfoPtr_VertL1dist_Public_Static_Single_Vertex_Vertex_0;

		// Token: 0x04001139 RID: 4409
		private static readonly IntPtr NativeMethodInfoPtr_AddWinding_Public_Static_Void_Edge_Edge_0;

		// Token: 0x0400113A RID: 4410
		private static readonly IntPtr NativeMethodInfoPtr_Interpolate_Public_Static_Single_Single_Single_Single_Single_0;

		// Token: 0x0400113B RID: 4411
		private static readonly IntPtr NativeMethodInfoPtr_Swap_Private_Static_Void_byref_Vertex_byref_Vertex_0;

		// Token: 0x0400113C RID: 4412
		private static readonly IntPtr NativeMethodInfoPtr_EdgeIntersect_Public_Static_Void_Vertex_Vertex_Vertex_Vertex_Vertex_0;
	}
}
