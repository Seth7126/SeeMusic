using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x02000150 RID: 336
	public class HableCurve : Object
	{
		// Token: 0x170004B3 RID: 1203
		// (get) Token: 0x06001099 RID: 4249 RVA: 0x000519DC File Offset: 0x0004FBDC
		// (set) Token: 0x0600109A RID: 4250 RVA: 0x00051A2C File Offset: 0x0004FC2C
		public unsafe float whitePoint
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HableCurve.NativeMethodInfoPtr_get_whitePoint_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HableCurve.NativeMethodInfoPtr_set_whitePoint_Private_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170004B4 RID: 1204
		// (get) Token: 0x0600109B RID: 4251 RVA: 0x00051A80 File Offset: 0x0004FC80
		// (set) Token: 0x0600109C RID: 4252 RVA: 0x00051AD0 File Offset: 0x0004FCD0
		public unsafe float inverseWhitePoint
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HableCurve.NativeMethodInfoPtr_get_inverseWhitePoint_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HableCurve.NativeMethodInfoPtr_set_inverseWhitePoint_Private_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170004B5 RID: 1205
		// (get) Token: 0x0600109D RID: 4253 RVA: 0x00051B24 File Offset: 0x0004FD24
		// (set) Token: 0x0600109E RID: 4254 RVA: 0x00051B74 File Offset: 0x0004FD74
		public unsafe float x0
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HableCurve.NativeMethodInfoPtr_get_x0_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 936961, RefRangeEnd = 936963, XrefRangeStart = 936961, XrefRangeEnd = 936961, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HableCurve.NativeMethodInfoPtr_set_x0_Private_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170004B6 RID: 1206
		// (get) Token: 0x0600109F RID: 4255 RVA: 0x00051BC8 File Offset: 0x0004FDC8
		// (set) Token: 0x060010A0 RID: 4256 RVA: 0x00051C18 File Offset: 0x0004FE18
		public unsafe float x1
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HableCurve.NativeMethodInfoPtr_get_x1_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 936963, RefRangeEnd = 936970, XrefRangeStart = 936963, XrefRangeEnd = 936963, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HableCurve.NativeMethodInfoPtr_set_x1_Private_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060010A1 RID: 4257 RVA: 0x00051C6C File Offset: 0x0004FE6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 936970, XrefRangeEnd = 936991, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe HableCurve()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HableCurve>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HableCurve.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060010A2 RID: 4258 RVA: 0x00051CB8 File Offset: 0x0004FEB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 936991, XrefRangeEnd = 936995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Eval(float x)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HableCurve.NativeMethodInfoPtr_Eval_Public_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060010A3 RID: 4259 RVA: 0x00051D1C File Offset: 0x0004FF1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 936995, XrefRangeEnd = 937002, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init(float toeStrength, float toeLength, float shoulderStrength, float shoulderLength, float shoulderAngle, float gamma)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref toeStrength;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref toeLength;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shoulderStrength;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shoulderLength;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shoulderAngle;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref gamma;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HableCurve.NativeMethodInfoPtr_Init_Public_Void_Single_Single_Single_Single_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060010A4 RID: 4260 RVA: 0x00051DD0 File Offset: 0x0004FFD0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 937015, RefRangeEnd = 937016, XrefRangeStart = 937002, XrefRangeEnd = 937015, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitSegments(HableCurve.DirectParams srcParams)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref srcParams;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HableCurve.NativeMethodInfoPtr_InitSegments_Private_Void_DirectParams_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060010A5 RID: 4261 RVA: 0x00051E24 File Offset: 0x00050024
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 937016, XrefRangeEnd = 937018, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SolveAB(out float lnA, out float B, float x0, float y0, float m)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &lnA;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &B;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x0;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y0;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref m;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HableCurve.NativeMethodInfoPtr_SolveAB_Private_Void_byref_Single_byref_Single_Single_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060010A6 RID: 4262 RVA: 0x00051EC8 File Offset: 0x000500C8
		[CallerCount(0)]
		public unsafe void AsSlopeIntercept(out float m, out float b, float x0, float x1, float y0, float y1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &m;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &b;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x0;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x1;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y0;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HableCurve.NativeMethodInfoPtr_AsSlopeIntercept_Private_Void_byref_Single_byref_Single_Single_Single_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060010A7 RID: 4263 RVA: 0x00051F80 File Offset: 0x00050180
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 937018, XrefRangeEnd = 937019, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float EvalDerivativeLinearGamma(float m, float b, float g, float x)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref m;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref g;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HableCurve.NativeMethodInfoPtr_EvalDerivativeLinearGamma_Private_Single_Single_Single_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060010A8 RID: 4264 RVA: 0x0005201C File Offset: 0x0005021C
		// Note: this type is marked as 'beforefieldinit'.
		static HableCurve()
		{
			Il2CppClassPointerStore<HableCurve>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "HableCurve");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HableCurve>.NativeClassPtr);
			HableCurve.NativeFieldInfoPtr_field_Private_Single_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HableCurve>.NativeClassPtr, "<whitePoint>k__BackingField");
			HableCurve.NativeFieldInfoPtr_field_Private_Single_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HableCurve>.NativeClassPtr, "<inverseWhitePoint>k__BackingField");
			HableCurve.NativeFieldInfoPtr_field_Private_Single_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HableCurve>.NativeClassPtr, "<x0>k__BackingField");
			HableCurve.NativeFieldInfoPtr_field_Private_Single_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HableCurve>.NativeClassPtr, "<x1>k__BackingField");
			HableCurve.NativeFieldInfoPtr_segments = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HableCurve>.NativeClassPtr, "segments");
			HableCurve.NativeFieldInfoPtr_uniforms = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HableCurve>.NativeClassPtr, "uniforms");
			HableCurve.NativeMethodInfoPtr_get_whitePoint_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HableCurve>.NativeClassPtr, 100665085);
			HableCurve.NativeMethodInfoPtr_set_whitePoint_Private_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HableCurve>.NativeClassPtr, 100665086);
			HableCurve.NativeMethodInfoPtr_get_inverseWhitePoint_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HableCurve>.NativeClassPtr, 100665087);
			HableCurve.NativeMethodInfoPtr_set_inverseWhitePoint_Private_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HableCurve>.NativeClassPtr, 100665088);
			HableCurve.NativeMethodInfoPtr_get_x0_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HableCurve>.NativeClassPtr, 100665089);
			HableCurve.NativeMethodInfoPtr_set_x0_Private_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HableCurve>.NativeClassPtr, 100665090);
			HableCurve.NativeMethodInfoPtr_get_x1_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HableCurve>.NativeClassPtr, 100665091);
			HableCurve.NativeMethodInfoPtr_set_x1_Private_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HableCurve>.NativeClassPtr, 100665092);
			HableCurve.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HableCurve>.NativeClassPtr, 100665093);
			HableCurve.NativeMethodInfoPtr_Eval_Public_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HableCurve>.NativeClassPtr, 100665094);
			HableCurve.NativeMethodInfoPtr_Init_Public_Void_Single_Single_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HableCurve>.NativeClassPtr, 100665095);
			HableCurve.NativeMethodInfoPtr_InitSegments_Private_Void_DirectParams_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HableCurve>.NativeClassPtr, 100665096);
			HableCurve.NativeMethodInfoPtr_SolveAB_Private_Void_byref_Single_byref_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HableCurve>.NativeClassPtr, 100665097);
			HableCurve.NativeMethodInfoPtr_AsSlopeIntercept_Private_Void_byref_Single_byref_Single_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HableCurve>.NativeClassPtr, 100665098);
			HableCurve.NativeMethodInfoPtr_EvalDerivativeLinearGamma_Private_Single_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HableCurve>.NativeClassPtr, 100665099);
		}

		// Token: 0x060010A9 RID: 4265 RVA: 0x00003BB0 File Offset: 0x00001DB0
		public HableCurve(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170004AD RID: 1197
		// (get) Token: 0x060010AA RID: 4266 RVA: 0x000521F0 File Offset: 0x000503F0
		// (set) Token: 0x060010AB RID: 4267 RVA: 0x00052218 File Offset: 0x00050418
		public unsafe float field_Private_Single_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HableCurve.NativeFieldInfoPtr_field_Private_Single_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HableCurve.NativeFieldInfoPtr_field_Private_Single_0)) = value;
			}
		}

		// Token: 0x170004AE RID: 1198
		// (get) Token: 0x060010AC RID: 4268 RVA: 0x0005223C File Offset: 0x0005043C
		// (set) Token: 0x060010AD RID: 4269 RVA: 0x00052264 File Offset: 0x00050464
		public unsafe float field_Private_Single_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HableCurve.NativeFieldInfoPtr_field_Private_Single_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HableCurve.NativeFieldInfoPtr_field_Private_Single_1)) = value;
			}
		}

		// Token: 0x170004AF RID: 1199
		// (get) Token: 0x060010AE RID: 4270 RVA: 0x00052288 File Offset: 0x00050488
		// (set) Token: 0x060010AF RID: 4271 RVA: 0x000522B0 File Offset: 0x000504B0
		public unsafe float field_Private_Single_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HableCurve.NativeFieldInfoPtr_field_Private_Single_2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HableCurve.NativeFieldInfoPtr_field_Private_Single_2)) = value;
			}
		}

		// Token: 0x170004B0 RID: 1200
		// (get) Token: 0x060010B0 RID: 4272 RVA: 0x000522D4 File Offset: 0x000504D4
		// (set) Token: 0x060010B1 RID: 4273 RVA: 0x000522FC File Offset: 0x000504FC
		public unsafe float field_Private_Single_3
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HableCurve.NativeFieldInfoPtr_field_Private_Single_3);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HableCurve.NativeFieldInfoPtr_field_Private_Single_3)) = value;
			}
		}

		// Token: 0x170004B1 RID: 1201
		// (get) Token: 0x060010B2 RID: 4274 RVA: 0x00052320 File Offset: 0x00050520
		// (set) Token: 0x060010B3 RID: 4275 RVA: 0x00052354 File Offset: 0x00050554
		public unsafe Il2CppReferenceArray<HableCurve.Segment> segments
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HableCurve.NativeFieldInfoPtr_segments);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<HableCurve.Segment>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HableCurve.NativeFieldInfoPtr_segments), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004B2 RID: 1202
		// (get) Token: 0x060010B4 RID: 4276 RVA: 0x0005237C File Offset: 0x0005057C
		// (set) Token: 0x060010B5 RID: 4277 RVA: 0x000523B0 File Offset: 0x000505B0
		public unsafe HableCurve.Uniforms uniforms
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HableCurve.NativeFieldInfoPtr_uniforms);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HableCurve.Uniforms>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HableCurve.NativeFieldInfoPtr_uniforms), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000C4A RID: 3146
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_0;

		// Token: 0x04000C4B RID: 3147
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_1;

		// Token: 0x04000C4C RID: 3148
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_2;

		// Token: 0x04000C4D RID: 3149
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_3;

		// Token: 0x04000C4E RID: 3150
		private static readonly IntPtr NativeFieldInfoPtr_segments;

		// Token: 0x04000C4F RID: 3151
		private static readonly IntPtr NativeFieldInfoPtr_uniforms;

		// Token: 0x04000C50 RID: 3152
		private static readonly IntPtr NativeMethodInfoPtr_get_whitePoint_Public_get_Single_0;

		// Token: 0x04000C51 RID: 3153
		private static readonly IntPtr NativeMethodInfoPtr_set_whitePoint_Private_set_Void_Single_0;

		// Token: 0x04000C52 RID: 3154
		private static readonly IntPtr NativeMethodInfoPtr_get_inverseWhitePoint_Public_get_Single_0;

		// Token: 0x04000C53 RID: 3155
		private static readonly IntPtr NativeMethodInfoPtr_set_inverseWhitePoint_Private_set_Void_Single_0;

		// Token: 0x04000C54 RID: 3156
		private static readonly IntPtr NativeMethodInfoPtr_get_x0_Public_get_Single_0;

		// Token: 0x04000C55 RID: 3157
		private static readonly IntPtr NativeMethodInfoPtr_set_x0_Private_set_Void_Single_0;

		// Token: 0x04000C56 RID: 3158
		private static readonly IntPtr NativeMethodInfoPtr_get_x1_Public_get_Single_0;

		// Token: 0x04000C57 RID: 3159
		private static readonly IntPtr NativeMethodInfoPtr_set_x1_Private_set_Void_Single_0;

		// Token: 0x04000C58 RID: 3160
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000C59 RID: 3161
		private static readonly IntPtr NativeMethodInfoPtr_Eval_Public_Single_Single_0;

		// Token: 0x04000C5A RID: 3162
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Void_Single_Single_Single_Single_Single_Single_0;

		// Token: 0x04000C5B RID: 3163
		private static readonly IntPtr NativeMethodInfoPtr_InitSegments_Private_Void_DirectParams_0;

		// Token: 0x04000C5C RID: 3164
		private static readonly IntPtr NativeMethodInfoPtr_SolveAB_Private_Void_byref_Single_byref_Single_Single_Single_Single_0;

		// Token: 0x04000C5D RID: 3165
		private static readonly IntPtr NativeMethodInfoPtr_AsSlopeIntercept_Private_Void_byref_Single_byref_Single_Single_Single_Single_Single_0;

		// Token: 0x04000C5E RID: 3166
		private static readonly IntPtr NativeMethodInfoPtr_EvalDerivativeLinearGamma_Private_Single_Single_Single_Single_Single_0;

		// Token: 0x02000151 RID: 337
		public class Segment : Object
		{
			// Token: 0x060010B6 RID: 4278 RVA: 0x000523D8 File Offset: 0x000505D8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 936959, XrefRangeEnd = 936961, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe float Eval(float x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref x;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HableCurve.Segment.NativeMethodInfoPtr_Eval_Public_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060010B7 RID: 4279 RVA: 0x0005243C File Offset: 0x0005063C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Segment()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HableCurve.Segment>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HableCurve.Segment.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060010B8 RID: 4280 RVA: 0x00052488 File Offset: 0x00050688
			// Note: this type is marked as 'beforefieldinit'.
			static Segment()
			{
				Il2CppClassPointerStore<HableCurve.Segment>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<HableCurve>.NativeClassPtr, "Segment");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HableCurve.Segment>.NativeClassPtr);
				HableCurve.Segment.NativeFieldInfoPtr_offsetX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HableCurve.Segment>.NativeClassPtr, "offsetX");
				HableCurve.Segment.NativeFieldInfoPtr_offsetY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HableCurve.Segment>.NativeClassPtr, "offsetY");
				HableCurve.Segment.NativeFieldInfoPtr_scaleX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HableCurve.Segment>.NativeClassPtr, "scaleX");
				HableCurve.Segment.NativeFieldInfoPtr_scaleY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HableCurve.Segment>.NativeClassPtr, "scaleY");
				HableCurve.Segment.NativeFieldInfoPtr_lnA = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HableCurve.Segment>.NativeClassPtr, "lnA");
				HableCurve.Segment.NativeFieldInfoPtr_B = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HableCurve.Segment>.NativeClassPtr, "B");
				HableCurve.Segment.NativeMethodInfoPtr_Eval_Public_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HableCurve.Segment>.NativeClassPtr, 100665100);
				HableCurve.Segment.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HableCurve.Segment>.NativeClassPtr, 100665101);
			}

			// Token: 0x060010B9 RID: 4281 RVA: 0x00003BB0 File Offset: 0x00001DB0
			public Segment(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170004B7 RID: 1207
			// (get) Token: 0x060010BA RID: 4282 RVA: 0x00052554 File Offset: 0x00050754
			// (set) Token: 0x060010BB RID: 4283 RVA: 0x0005257C File Offset: 0x0005077C
			public unsafe float offsetX
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HableCurve.Segment.NativeFieldInfoPtr_offsetX);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HableCurve.Segment.NativeFieldInfoPtr_offsetX)) = value;
				}
			}

			// Token: 0x170004B8 RID: 1208
			// (get) Token: 0x060010BC RID: 4284 RVA: 0x000525A0 File Offset: 0x000507A0
			// (set) Token: 0x060010BD RID: 4285 RVA: 0x000525C8 File Offset: 0x000507C8
			public unsafe float offsetY
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HableCurve.Segment.NativeFieldInfoPtr_offsetY);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HableCurve.Segment.NativeFieldInfoPtr_offsetY)) = value;
				}
			}

			// Token: 0x170004B9 RID: 1209
			// (get) Token: 0x060010BE RID: 4286 RVA: 0x000525EC File Offset: 0x000507EC
			// (set) Token: 0x060010BF RID: 4287 RVA: 0x00052614 File Offset: 0x00050814
			public unsafe float scaleX
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HableCurve.Segment.NativeFieldInfoPtr_scaleX);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HableCurve.Segment.NativeFieldInfoPtr_scaleX)) = value;
				}
			}

			// Token: 0x170004BA RID: 1210
			// (get) Token: 0x060010C0 RID: 4288 RVA: 0x00052638 File Offset: 0x00050838
			// (set) Token: 0x060010C1 RID: 4289 RVA: 0x00052660 File Offset: 0x00050860
			public unsafe float scaleY
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HableCurve.Segment.NativeFieldInfoPtr_scaleY);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HableCurve.Segment.NativeFieldInfoPtr_scaleY)) = value;
				}
			}

			// Token: 0x170004BB RID: 1211
			// (get) Token: 0x060010C2 RID: 4290 RVA: 0x00052684 File Offset: 0x00050884
			// (set) Token: 0x060010C3 RID: 4291 RVA: 0x000526AC File Offset: 0x000508AC
			public unsafe float lnA
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HableCurve.Segment.NativeFieldInfoPtr_lnA);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HableCurve.Segment.NativeFieldInfoPtr_lnA)) = value;
				}
			}

			// Token: 0x170004BC RID: 1212
			// (get) Token: 0x060010C4 RID: 4292 RVA: 0x000526D0 File Offset: 0x000508D0
			// (set) Token: 0x060010C5 RID: 4293 RVA: 0x000526F8 File Offset: 0x000508F8
			public unsafe float B
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HableCurve.Segment.NativeFieldInfoPtr_B);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HableCurve.Segment.NativeFieldInfoPtr_B)) = value;
				}
			}

			// Token: 0x04000C5F RID: 3167
			private static readonly IntPtr NativeFieldInfoPtr_offsetX;

			// Token: 0x04000C60 RID: 3168
			private static readonly IntPtr NativeFieldInfoPtr_offsetY;

			// Token: 0x04000C61 RID: 3169
			private static readonly IntPtr NativeFieldInfoPtr_scaleX;

			// Token: 0x04000C62 RID: 3170
			private static readonly IntPtr NativeFieldInfoPtr_scaleY;

			// Token: 0x04000C63 RID: 3171
			private static readonly IntPtr NativeFieldInfoPtr_lnA;

			// Token: 0x04000C64 RID: 3172
			private static readonly IntPtr NativeFieldInfoPtr_B;

			// Token: 0x04000C65 RID: 3173
			private static readonly IntPtr NativeMethodInfoPtr_Eval_Public_Single_Single_0;

			// Token: 0x04000C66 RID: 3174
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000152 RID: 338
		[StructLayout(2)]
		public struct DirectParams
		{
			// Token: 0x060010C6 RID: 4294 RVA: 0x0005271C File Offset: 0x0005091C
			// Note: this type is marked as 'beforefieldinit'.
			static DirectParams()
			{
				Il2CppClassPointerStore<HableCurve.DirectParams>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<HableCurve>.NativeClassPtr, "DirectParams");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HableCurve.DirectParams>.NativeClassPtr);
				HableCurve.DirectParams.NativeFieldInfoPtr_x0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HableCurve.DirectParams>.NativeClassPtr, "x0");
				HableCurve.DirectParams.NativeFieldInfoPtr_y0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HableCurve.DirectParams>.NativeClassPtr, "y0");
				HableCurve.DirectParams.NativeFieldInfoPtr_x1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HableCurve.DirectParams>.NativeClassPtr, "x1");
				HableCurve.DirectParams.NativeFieldInfoPtr_y1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HableCurve.DirectParams>.NativeClassPtr, "y1");
				HableCurve.DirectParams.NativeFieldInfoPtr_W = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HableCurve.DirectParams>.NativeClassPtr, "W");
				HableCurve.DirectParams.NativeFieldInfoPtr_overshootX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HableCurve.DirectParams>.NativeClassPtr, "overshootX");
				HableCurve.DirectParams.NativeFieldInfoPtr_overshootY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HableCurve.DirectParams>.NativeClassPtr, "overshootY");
				HableCurve.DirectParams.NativeFieldInfoPtr_gamma = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HableCurve.DirectParams>.NativeClassPtr, "gamma");
			}

			// Token: 0x060010C7 RID: 4295 RVA: 0x000527E7 File Offset: 0x000509E7
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<HableCurve.DirectParams>.NativeClassPtr, ref this));
			}

			// Token: 0x04000C67 RID: 3175
			private static readonly IntPtr NativeFieldInfoPtr_x0;

			// Token: 0x04000C68 RID: 3176
			private static readonly IntPtr NativeFieldInfoPtr_y0;

			// Token: 0x04000C69 RID: 3177
			private static readonly IntPtr NativeFieldInfoPtr_x1;

			// Token: 0x04000C6A RID: 3178
			private static readonly IntPtr NativeFieldInfoPtr_y1;

			// Token: 0x04000C6B RID: 3179
			private static readonly IntPtr NativeFieldInfoPtr_W;

			// Token: 0x04000C6C RID: 3180
			private static readonly IntPtr NativeFieldInfoPtr_overshootX;

			// Token: 0x04000C6D RID: 3181
			private static readonly IntPtr NativeFieldInfoPtr_overshootY;

			// Token: 0x04000C6E RID: 3182
			private static readonly IntPtr NativeFieldInfoPtr_gamma;

			// Token: 0x04000C6F RID: 3183
			[FieldOffset(0)]
			public float x0;

			// Token: 0x04000C70 RID: 3184
			[FieldOffset(4)]
			public float y0;

			// Token: 0x04000C71 RID: 3185
			[FieldOffset(8)]
			public float x1;

			// Token: 0x04000C72 RID: 3186
			[FieldOffset(12)]
			public float y1;

			// Token: 0x04000C73 RID: 3187
			[FieldOffset(16)]
			public float W;

			// Token: 0x04000C74 RID: 3188
			[FieldOffset(20)]
			public float overshootX;

			// Token: 0x04000C75 RID: 3189
			[FieldOffset(24)]
			public float overshootY;

			// Token: 0x04000C76 RID: 3190
			[FieldOffset(28)]
			public float gamma;
		}

		// Token: 0x02000153 RID: 339
		public class Uniforms : Object
		{
			// Token: 0x060010C8 RID: 4296 RVA: 0x000527FC File Offset: 0x000509FC
			[CallerCount(194)]
			[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Uniforms(HableCurve parent)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HableCurve.Uniforms>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(parent);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HableCurve.Uniforms.NativeMethodInfoPtr__ctor_Internal_Void_HableCurve_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x170004BE RID: 1214
			// (get) Token: 0x060010C9 RID: 4297 RVA: 0x00052860 File Offset: 0x00050A60
			public unsafe Vector4 curve
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HableCurve.Uniforms.NativeMethodInfoPtr_get_curve_Public_get_Vector4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x170004BF RID: 1215
			// (get) Token: 0x060010CA RID: 4298 RVA: 0x000528B0 File Offset: 0x00050AB0
			public unsafe Vector4 toeSegmentA
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HableCurve.Uniforms.NativeMethodInfoPtr_get_toeSegmentA_Public_get_Vector4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x170004C0 RID: 1216
			// (get) Token: 0x060010CB RID: 4299 RVA: 0x00052900 File Offset: 0x00050B00
			public unsafe Vector4 toeSegmentB
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HableCurve.Uniforms.NativeMethodInfoPtr_get_toeSegmentB_Public_get_Vector4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x170004C1 RID: 1217
			// (get) Token: 0x060010CC RID: 4300 RVA: 0x00052950 File Offset: 0x00050B50
			public unsafe Vector4 midSegmentA
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HableCurve.Uniforms.NativeMethodInfoPtr_get_midSegmentA_Public_get_Vector4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x170004C2 RID: 1218
			// (get) Token: 0x060010CD RID: 4301 RVA: 0x000529A0 File Offset: 0x00050BA0
			public unsafe Vector4 midSegmentB
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HableCurve.Uniforms.NativeMethodInfoPtr_get_midSegmentB_Public_get_Vector4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x170004C3 RID: 1219
			// (get) Token: 0x060010CE RID: 4302 RVA: 0x000529F0 File Offset: 0x00050BF0
			public unsafe Vector4 shoSegmentA
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HableCurve.Uniforms.NativeMethodInfoPtr_get_shoSegmentA_Public_get_Vector4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x170004C4 RID: 1220
			// (get) Token: 0x060010CF RID: 4303 RVA: 0x00052A40 File Offset: 0x00050C40
			public unsafe Vector4 shoSegmentB
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HableCurve.Uniforms.NativeMethodInfoPtr_get_shoSegmentB_Public_get_Vector4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060010D0 RID: 4304 RVA: 0x00052A90 File Offset: 0x00050C90
			// Note: this type is marked as 'beforefieldinit'.
			static Uniforms()
			{
				Il2CppClassPointerStore<HableCurve.Uniforms>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<HableCurve>.NativeClassPtr, "Uniforms");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HableCurve.Uniforms>.NativeClassPtr);
				HableCurve.Uniforms.NativeFieldInfoPtr_parent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HableCurve.Uniforms>.NativeClassPtr, "parent");
				HableCurve.Uniforms.NativeMethodInfoPtr__ctor_Internal_Void_HableCurve_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HableCurve.Uniforms>.NativeClassPtr, 100665102);
				HableCurve.Uniforms.NativeMethodInfoPtr_get_curve_Public_get_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HableCurve.Uniforms>.NativeClassPtr, 100665103);
				HableCurve.Uniforms.NativeMethodInfoPtr_get_toeSegmentA_Public_get_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HableCurve.Uniforms>.NativeClassPtr, 100665104);
				HableCurve.Uniforms.NativeMethodInfoPtr_get_toeSegmentB_Public_get_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HableCurve.Uniforms>.NativeClassPtr, 100665105);
				HableCurve.Uniforms.NativeMethodInfoPtr_get_midSegmentA_Public_get_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HableCurve.Uniforms>.NativeClassPtr, 100665106);
				HableCurve.Uniforms.NativeMethodInfoPtr_get_midSegmentB_Public_get_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HableCurve.Uniforms>.NativeClassPtr, 100665107);
				HableCurve.Uniforms.NativeMethodInfoPtr_get_shoSegmentA_Public_get_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HableCurve.Uniforms>.NativeClassPtr, 100665108);
				HableCurve.Uniforms.NativeMethodInfoPtr_get_shoSegmentB_Public_get_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HableCurve.Uniforms>.NativeClassPtr, 100665109);
			}

			// Token: 0x060010D1 RID: 4305 RVA: 0x00003BB0 File Offset: 0x00001DB0
			public Uniforms(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170004BD RID: 1213
			// (get) Token: 0x060010D2 RID: 4306 RVA: 0x00052B70 File Offset: 0x00050D70
			// (set) Token: 0x060010D3 RID: 4307 RVA: 0x00052BA4 File Offset: 0x00050DA4
			public unsafe HableCurve parent
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HableCurve.Uniforms.NativeFieldInfoPtr_parent);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<HableCurve>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HableCurve.Uniforms.NativeFieldInfoPtr_parent), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000C77 RID: 3191
			private static readonly IntPtr NativeFieldInfoPtr_parent;

			// Token: 0x04000C78 RID: 3192
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_HableCurve_0;

			// Token: 0x04000C79 RID: 3193
			private static readonly IntPtr NativeMethodInfoPtr_get_curve_Public_get_Vector4_0;

			// Token: 0x04000C7A RID: 3194
			private static readonly IntPtr NativeMethodInfoPtr_get_toeSegmentA_Public_get_Vector4_0;

			// Token: 0x04000C7B RID: 3195
			private static readonly IntPtr NativeMethodInfoPtr_get_toeSegmentB_Public_get_Vector4_0;

			// Token: 0x04000C7C RID: 3196
			private static readonly IntPtr NativeMethodInfoPtr_get_midSegmentA_Public_get_Vector4_0;

			// Token: 0x04000C7D RID: 3197
			private static readonly IntPtr NativeMethodInfoPtr_get_midSegmentB_Public_get_Vector4_0;

			// Token: 0x04000C7E RID: 3198
			private static readonly IntPtr NativeMethodInfoPtr_get_shoSegmentA_Public_get_Vector4_0;

			// Token: 0x04000C7F RID: 3199
			private static readonly IntPtr NativeMethodInfoPtr_get_shoSegmentB_Public_get_Vector4_0;
		}
	}
}
