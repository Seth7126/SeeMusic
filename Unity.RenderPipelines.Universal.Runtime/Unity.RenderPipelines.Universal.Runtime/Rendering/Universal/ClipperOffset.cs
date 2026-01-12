using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x02000027 RID: 39
	public class ClipperOffset : Object
	{
		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x06000227 RID: 551 RVA: 0x0000CEE0 File Offset: 0x0000B0E0
		// (set) Token: 0x06000228 RID: 552 RVA: 0x0000CF30 File Offset: 0x0000B130
		public unsafe double ArcTolerance
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClipperOffset.NativeMethodInfoPtr_get_ArcTolerance_Public_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClipperOffset.NativeMethodInfoPtr_set_ArcTolerance_Public_set_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000229 RID: 553 RVA: 0x0000CF84 File Offset: 0x0000B184
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 722246, RefRangeEnd = 722248, XrefRangeStart = 722233, XrefRangeEnd = 722246, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ClipperOffset(double arcTolerance = 0.25)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ClipperOffset>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref arcTolerance;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClipperOffset.NativeMethodInfoPtr__ctor_Public_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600022A RID: 554 RVA: 0x0000CFE4 File Offset: 0x0000B1E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 722248, XrefRangeEnd = 722250, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Clear()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClipperOffset.NativeMethodInfoPtr_Clear_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600022B RID: 555 RVA: 0x0000D028 File Offset: 0x0000B228
		[CallerCount(0)]
		public unsafe static long Round(double value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClipperOffset.NativeMethodInfoPtr_Round_Internal_Static_Int64_Double_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600022C RID: 556 RVA: 0x0000D07C File Offset: 0x0000B27C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 722304, RefRangeEnd = 722307, XrefRangeStart = 722250, XrefRangeEnd = 722304, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddPath(List<IntPoint> path, JoinType joinType, EndType endType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref joinType;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref endType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClipperOffset.NativeMethodInfoPtr_AddPath_Public_Void_List_1_IntPoint_JoinType_EndType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600022D RID: 557 RVA: 0x0000D0FC File Offset: 0x0000B2FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 722307, XrefRangeEnd = 722322, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddPaths(List<List<IntPoint>> paths, JoinType joinType, EndType endType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(paths);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref joinType;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref endType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClipperOffset.NativeMethodInfoPtr_AddPaths_Public_Void_List_1_List_1_IntPoint_JoinType_EndType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600022E RID: 558 RVA: 0x0000D17C File Offset: 0x0000B37C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 722341, RefRangeEnd = 722343, XrefRangeStart = 722322, XrefRangeEnd = 722341, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FixOrientations()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClipperOffset.NativeMethodInfoPtr_FixOrientations_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600022F RID: 559 RVA: 0x0000D1C0 File Offset: 0x0000B3C0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 722349, RefRangeEnd = 722351, XrefRangeStart = 722343, XrefRangeEnd = 722349, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DoublePoint GetUnitNormal(IntPoint pt1, IntPoint pt2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pt1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pt2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClipperOffset.NativeMethodInfoPtr_GetUnitNormal_Internal_Static_DoublePoint_IntPoint_IntPoint_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000230 RID: 560 RVA: 0x0000D228 File Offset: 0x0000B428
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 722499, RefRangeEnd = 722501, XrefRangeStart = 722351, XrefRangeEnd = 722499, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DoOffset(double delta)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref delta;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClipperOffset.NativeMethodInfoPtr_DoOffset_Private_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000231 RID: 561 RVA: 0x0000D27C File Offset: 0x0000B47C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 722536, RefRangeEnd = 722538, XrefRangeStart = 722501, XrefRangeEnd = 722536, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Execute(ref List<List<IntPoint>> solution, double delta, int inputSize)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.Il2CppObjectBaseToPtr(solution);
				ptr2 = &intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref delta;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inputSize;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ClipperOffset.NativeMethodInfoPtr_Execute_Public_Void_byref_List_1_List_1_IntPoint_Double_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			solution = ((intPtr4 == 0) ? null : new List(intPtr4));
		}

		// Token: 0x06000232 RID: 562 RVA: 0x0000D31C File Offset: 0x0000B51C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 722538, XrefRangeEnd = 722593, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Execute(ref PolyTree solution, double delta)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.Il2CppObjectBaseToPtr(solution);
				ptr2 = &intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref delta;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ClipperOffset.NativeMethodInfoPtr_Execute_Public_Void_byref_PolyTree_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			solution = ((intPtr4 == 0) ? null : new PolyTree(intPtr4));
		}

		// Token: 0x06000233 RID: 563 RVA: 0x0000D3A8 File Offset: 0x0000B5A8
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 722661, RefRangeEnd = 722666, XrefRangeStart = 722593, XrefRangeEnd = 722661, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OffsetPoint(int j, ref int k, JoinType jointype)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref j;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &k;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref jointype;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClipperOffset.NativeMethodInfoPtr_OffsetPoint_Private_Void_Int32_byref_Int32_JoinType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000234 RID: 564 RVA: 0x0000D424 File Offset: 0x0000B624
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 722666, XrefRangeEnd = 722731, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DoSquare(int j, int k)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref j;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref k;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClipperOffset.NativeMethodInfoPtr_DoSquare_Internal_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000235 RID: 565 RVA: 0x0000D48C File Offset: 0x0000B68C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 722731, XrefRangeEnd = 722758, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DoMiter(int j, int k, double r)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref j;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref k;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref r;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClipperOffset.NativeMethodInfoPtr_DoMiter_Internal_Void_Int32_Int32_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000236 RID: 566 RVA: 0x0000D508 File Offset: 0x0000B708
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 722804, RefRangeEnd = 722807, XrefRangeStart = 722758, XrefRangeEnd = 722804, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DoRound(int j, int k)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref j;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref k;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClipperOffset.NativeMethodInfoPtr_DoRound_Internal_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000237 RID: 567 RVA: 0x0000D570 File Offset: 0x0000B770
		// Note: this type is marked as 'beforefieldinit'.
		static ClipperOffset()
		{
			Il2CppClassPointerStore<ClipperOffset>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "ClipperOffset");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ClipperOffset>.NativeClassPtr);
			ClipperOffset.NativeFieldInfoPtr_m_destPolys = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ClipperOffset>.NativeClassPtr, "m_destPolys");
			ClipperOffset.NativeFieldInfoPtr_m_srcPoly = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ClipperOffset>.NativeClassPtr, "m_srcPoly");
			ClipperOffset.NativeFieldInfoPtr_m_destPoly = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ClipperOffset>.NativeClassPtr, "m_destPoly");
			ClipperOffset.NativeFieldInfoPtr_m_normals = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ClipperOffset>.NativeClassPtr, "m_normals");
			ClipperOffset.NativeFieldInfoPtr_m_delta = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ClipperOffset>.NativeClassPtr, "m_delta");
			ClipperOffset.NativeFieldInfoPtr_m_sinA = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ClipperOffset>.NativeClassPtr, "m_sinA");
			ClipperOffset.NativeFieldInfoPtr_m_sin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ClipperOffset>.NativeClassPtr, "m_sin");
			ClipperOffset.NativeFieldInfoPtr_m_cos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ClipperOffset>.NativeClassPtr, "m_cos");
			ClipperOffset.NativeFieldInfoPtr_m_StepsPerRad = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ClipperOffset>.NativeClassPtr, "m_StepsPerRad");
			ClipperOffset.NativeFieldInfoPtr_m_lowest = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ClipperOffset>.NativeClassPtr, "m_lowest");
			ClipperOffset.NativeFieldInfoPtr_m_polyNodes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ClipperOffset>.NativeClassPtr, "m_polyNodes");
			ClipperOffset.NativeFieldInfoPtr_field_Private_Double_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ClipperOffset>.NativeClassPtr, "<ArcTolerance>k__BackingField");
			ClipperOffset.NativeFieldInfoPtr_two_pi = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ClipperOffset>.NativeClassPtr, "two_pi");
			ClipperOffset.NativeFieldInfoPtr_def_arc_tolerance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ClipperOffset>.NativeClassPtr, "def_arc_tolerance");
			ClipperOffset.NativeMethodInfoPtr_get_ArcTolerance_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClipperOffset>.NativeClassPtr, 100663554);
			ClipperOffset.NativeMethodInfoPtr_set_ArcTolerance_Public_set_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClipperOffset>.NativeClassPtr, 100663555);
			ClipperOffset.NativeMethodInfoPtr__ctor_Public_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClipperOffset>.NativeClassPtr, 100663556);
			ClipperOffset.NativeMethodInfoPtr_Clear_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClipperOffset>.NativeClassPtr, 100663557);
			ClipperOffset.NativeMethodInfoPtr_Round_Internal_Static_Int64_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClipperOffset>.NativeClassPtr, 100663558);
			ClipperOffset.NativeMethodInfoPtr_AddPath_Public_Void_List_1_IntPoint_JoinType_EndType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClipperOffset>.NativeClassPtr, 100663559);
			ClipperOffset.NativeMethodInfoPtr_AddPaths_Public_Void_List_1_List_1_IntPoint_JoinType_EndType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClipperOffset>.NativeClassPtr, 100663560);
			ClipperOffset.NativeMethodInfoPtr_FixOrientations_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClipperOffset>.NativeClassPtr, 100663561);
			ClipperOffset.NativeMethodInfoPtr_GetUnitNormal_Internal_Static_DoublePoint_IntPoint_IntPoint_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClipperOffset>.NativeClassPtr, 100663562);
			ClipperOffset.NativeMethodInfoPtr_DoOffset_Private_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClipperOffset>.NativeClassPtr, 100663563);
			ClipperOffset.NativeMethodInfoPtr_Execute_Public_Void_byref_List_1_List_1_IntPoint_Double_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClipperOffset>.NativeClassPtr, 100663564);
			ClipperOffset.NativeMethodInfoPtr_Execute_Public_Void_byref_PolyTree_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClipperOffset>.NativeClassPtr, 100663565);
			ClipperOffset.NativeMethodInfoPtr_OffsetPoint_Private_Void_Int32_byref_Int32_JoinType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClipperOffset>.NativeClassPtr, 100663566);
			ClipperOffset.NativeMethodInfoPtr_DoSquare_Internal_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClipperOffset>.NativeClassPtr, 100663567);
			ClipperOffset.NativeMethodInfoPtr_DoMiter_Internal_Void_Int32_Int32_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClipperOffset>.NativeClassPtr, 100663568);
			ClipperOffset.NativeMethodInfoPtr_DoRound_Internal_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClipperOffset>.NativeClassPtr, 100663569);
		}

		// Token: 0x06000238 RID: 568 RVA: 0x00003CC3 File Offset: 0x00001EC3
		public ClipperOffset(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x06000239 RID: 569 RVA: 0x0000D7F8 File Offset: 0x0000B9F8
		// (set) Token: 0x0600023A RID: 570 RVA: 0x0000D82C File Offset: 0x0000BA2C
		public unsafe List<List<IntPoint>> m_destPolys
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClipperOffset.NativeFieldInfoPtr_m_destPolys);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<List<IntPoint>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClipperOffset.NativeFieldInfoPtr_m_destPolys), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x0600023B RID: 571 RVA: 0x0000D854 File Offset: 0x0000BA54
		// (set) Token: 0x0600023C RID: 572 RVA: 0x0000D888 File Offset: 0x0000BA88
		public unsafe List<IntPoint> m_srcPoly
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClipperOffset.NativeFieldInfoPtr_m_srcPoly);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<IntPoint>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClipperOffset.NativeFieldInfoPtr_m_srcPoly), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x0600023D RID: 573 RVA: 0x0000D8B0 File Offset: 0x0000BAB0
		// (set) Token: 0x0600023E RID: 574 RVA: 0x0000D8E4 File Offset: 0x0000BAE4
		public unsafe List<IntPoint> m_destPoly
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClipperOffset.NativeFieldInfoPtr_m_destPoly);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<IntPoint>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClipperOffset.NativeFieldInfoPtr_m_destPoly), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x0600023F RID: 575 RVA: 0x0000D90C File Offset: 0x0000BB0C
		// (set) Token: 0x06000240 RID: 576 RVA: 0x0000D940 File Offset: 0x0000BB40
		public unsafe List<DoublePoint> m_normals
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClipperOffset.NativeFieldInfoPtr_m_normals);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<DoublePoint>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClipperOffset.NativeFieldInfoPtr_m_normals), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x06000241 RID: 577 RVA: 0x0000D968 File Offset: 0x0000BB68
		// (set) Token: 0x06000242 RID: 578 RVA: 0x0000D990 File Offset: 0x0000BB90
		public unsafe double m_delta
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClipperOffset.NativeFieldInfoPtr_m_delta);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClipperOffset.NativeFieldInfoPtr_m_delta)) = value;
			}
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x06000243 RID: 579 RVA: 0x0000D9B4 File Offset: 0x0000BBB4
		// (set) Token: 0x06000244 RID: 580 RVA: 0x0000D9DC File Offset: 0x0000BBDC
		public unsafe double m_sinA
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClipperOffset.NativeFieldInfoPtr_m_sinA);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClipperOffset.NativeFieldInfoPtr_m_sinA)) = value;
			}
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x06000245 RID: 581 RVA: 0x0000DA00 File Offset: 0x0000BC00
		// (set) Token: 0x06000246 RID: 582 RVA: 0x0000DA28 File Offset: 0x0000BC28
		public unsafe double m_sin
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClipperOffset.NativeFieldInfoPtr_m_sin);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClipperOffset.NativeFieldInfoPtr_m_sin)) = value;
			}
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x06000247 RID: 583 RVA: 0x0000DA4C File Offset: 0x0000BC4C
		// (set) Token: 0x06000248 RID: 584 RVA: 0x0000DA74 File Offset: 0x0000BC74
		public unsafe double m_cos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClipperOffset.NativeFieldInfoPtr_m_cos);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClipperOffset.NativeFieldInfoPtr_m_cos)) = value;
			}
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x06000249 RID: 585 RVA: 0x0000DA98 File Offset: 0x0000BC98
		// (set) Token: 0x0600024A RID: 586 RVA: 0x0000DAC0 File Offset: 0x0000BCC0
		public unsafe double m_StepsPerRad
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClipperOffset.NativeFieldInfoPtr_m_StepsPerRad);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClipperOffset.NativeFieldInfoPtr_m_StepsPerRad)) = value;
			}
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x0600024B RID: 587 RVA: 0x0000DAE4 File Offset: 0x0000BCE4
		// (set) Token: 0x0600024C RID: 588 RVA: 0x0000DB0C File Offset: 0x0000BD0C
		public unsafe IntPoint m_lowest
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClipperOffset.NativeFieldInfoPtr_m_lowest);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClipperOffset.NativeFieldInfoPtr_m_lowest)) = value;
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x0600024D RID: 589 RVA: 0x0000DB30 File Offset: 0x0000BD30
		// (set) Token: 0x0600024E RID: 590 RVA: 0x0000DB64 File Offset: 0x0000BD64
		public unsafe PolyNode m_polyNodes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClipperOffset.NativeFieldInfoPtr_m_polyNodes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PolyNode>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClipperOffset.NativeFieldInfoPtr_m_polyNodes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x0600024F RID: 591 RVA: 0x0000DB8C File Offset: 0x0000BD8C
		// (set) Token: 0x06000250 RID: 592 RVA: 0x0000DBB4 File Offset: 0x0000BDB4
		public unsafe double field_Private_Double_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClipperOffset.NativeFieldInfoPtr_field_Private_Double_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClipperOffset.NativeFieldInfoPtr_field_Private_Double_0)) = value;
			}
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x06000251 RID: 593 RVA: 0x0000DBD8 File Offset: 0x0000BDD8
		// (set) Token: 0x06000252 RID: 594 RVA: 0x0000DBF6 File Offset: 0x0000BDF6
		public unsafe static double two_pi
		{
			get
			{
				double num;
				IL2CPP.il2cpp_field_static_get_value(ClipperOffset.NativeFieldInfoPtr_two_pi, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ClipperOffset.NativeFieldInfoPtr_two_pi, (void*)(&value));
			}
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x06000253 RID: 595 RVA: 0x0000DC08 File Offset: 0x0000BE08
		// (set) Token: 0x06000254 RID: 596 RVA: 0x0000DC26 File Offset: 0x0000BE26
		public unsafe static double def_arc_tolerance
		{
			get
			{
				double num;
				IL2CPP.il2cpp_field_static_get_value(ClipperOffset.NativeFieldInfoPtr_def_arc_tolerance, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ClipperOffset.NativeFieldInfoPtr_def_arc_tolerance, (void*)(&value));
			}
		}

		// Token: 0x040001C3 RID: 451
		private static readonly IntPtr NativeFieldInfoPtr_m_destPolys;

		// Token: 0x040001C4 RID: 452
		private static readonly IntPtr NativeFieldInfoPtr_m_srcPoly;

		// Token: 0x040001C5 RID: 453
		private static readonly IntPtr NativeFieldInfoPtr_m_destPoly;

		// Token: 0x040001C6 RID: 454
		private static readonly IntPtr NativeFieldInfoPtr_m_normals;

		// Token: 0x040001C7 RID: 455
		private static readonly IntPtr NativeFieldInfoPtr_m_delta;

		// Token: 0x040001C8 RID: 456
		private static readonly IntPtr NativeFieldInfoPtr_m_sinA;

		// Token: 0x040001C9 RID: 457
		private static readonly IntPtr NativeFieldInfoPtr_m_sin;

		// Token: 0x040001CA RID: 458
		private static readonly IntPtr NativeFieldInfoPtr_m_cos;

		// Token: 0x040001CB RID: 459
		private static readonly IntPtr NativeFieldInfoPtr_m_StepsPerRad;

		// Token: 0x040001CC RID: 460
		private static readonly IntPtr NativeFieldInfoPtr_m_lowest;

		// Token: 0x040001CD RID: 461
		private static readonly IntPtr NativeFieldInfoPtr_m_polyNodes;

		// Token: 0x040001CE RID: 462
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Double_0;

		// Token: 0x040001CF RID: 463
		private static readonly IntPtr NativeFieldInfoPtr_two_pi;

		// Token: 0x040001D0 RID: 464
		private static readonly IntPtr NativeFieldInfoPtr_def_arc_tolerance;

		// Token: 0x040001D1 RID: 465
		private static readonly IntPtr NativeMethodInfoPtr_get_ArcTolerance_Public_get_Double_0;

		// Token: 0x040001D2 RID: 466
		private static readonly IntPtr NativeMethodInfoPtr_set_ArcTolerance_Public_set_Void_Double_0;

		// Token: 0x040001D3 RID: 467
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Double_0;

		// Token: 0x040001D4 RID: 468
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Public_Void_0;

		// Token: 0x040001D5 RID: 469
		private static readonly IntPtr NativeMethodInfoPtr_Round_Internal_Static_Int64_Double_0;

		// Token: 0x040001D6 RID: 470
		private static readonly IntPtr NativeMethodInfoPtr_AddPath_Public_Void_List_1_IntPoint_JoinType_EndType_0;

		// Token: 0x040001D7 RID: 471
		private static readonly IntPtr NativeMethodInfoPtr_AddPaths_Public_Void_List_1_List_1_IntPoint_JoinType_EndType_0;

		// Token: 0x040001D8 RID: 472
		private static readonly IntPtr NativeMethodInfoPtr_FixOrientations_Private_Void_0;

		// Token: 0x040001D9 RID: 473
		private static readonly IntPtr NativeMethodInfoPtr_GetUnitNormal_Internal_Static_DoublePoint_IntPoint_IntPoint_0;

		// Token: 0x040001DA RID: 474
		private static readonly IntPtr NativeMethodInfoPtr_DoOffset_Private_Void_Double_0;

		// Token: 0x040001DB RID: 475
		private static readonly IntPtr NativeMethodInfoPtr_Execute_Public_Void_byref_List_1_List_1_IntPoint_Double_Int32_0;

		// Token: 0x040001DC RID: 476
		private static readonly IntPtr NativeMethodInfoPtr_Execute_Public_Void_byref_PolyTree_Double_0;

		// Token: 0x040001DD RID: 477
		private static readonly IntPtr NativeMethodInfoPtr_OffsetPoint_Private_Void_Int32_byref_Int32_JoinType_0;

		// Token: 0x040001DE RID: 478
		private static readonly IntPtr NativeMethodInfoPtr_DoSquare_Internal_Void_Int32_Int32_0;

		// Token: 0x040001DF RID: 479
		private static readonly IntPtr NativeMethodInfoPtr_DoMiter_Internal_Void_Int32_Int32_Double_0;

		// Token: 0x040001E0 RID: 480
		private static readonly IntPtr NativeMethodInfoPtr_DoRound_Internal_Void_Int32_Int32_0;
	}
}
