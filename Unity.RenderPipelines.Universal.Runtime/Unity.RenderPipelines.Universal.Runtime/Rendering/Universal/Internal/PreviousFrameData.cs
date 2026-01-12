using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.Universal.Internal
{
	// Token: 0x020001CC RID: 460
	public sealed class PreviousFrameData : Object
	{
		// Token: 0x06001F29 RID: 7977 RVA: 0x0008607C File Offset: 0x0008427C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 747078, RefRangeEnd = 747079, XrefRangeStart = 747066, XrefRangeEnd = 747078, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PreviousFrameData()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PreviousFrameData>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PreviousFrameData.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000B4F RID: 2895
		// (get) Token: 0x06001F2A RID: 7978 RVA: 0x000860C8 File Offset: 0x000842C8
		// (set) Token: 0x06001F2B RID: 7979 RVA: 0x00086118 File Offset: 0x00084318
		public unsafe bool isFirstFrame
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 52551, RefRangeEnd = 52559, XrefRangeStart = 52551, XrefRangeEnd = 52559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PreviousFrameData.NativeMethodInfoPtr_get_isFirstFrame_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PreviousFrameData.NativeMethodInfoPtr_set_isFirstFrame_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000B50 RID: 2896
		// (get) Token: 0x06001F2C RID: 7980 RVA: 0x0008616C File Offset: 0x0008436C
		// (set) Token: 0x06001F2D RID: 7981 RVA: 0x000861BC File Offset: 0x000843BC
		public unsafe int lastFrameActive
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PreviousFrameData.NativeMethodInfoPtr_get_lastFrameActive_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 442484, RefRangeEnd = 442492, XrefRangeStart = 442484, XrefRangeEnd = 442492, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PreviousFrameData.NativeMethodInfoPtr_set_lastFrameActive_Internal_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000B51 RID: 2897
		// (get) Token: 0x06001F2E RID: 7982 RVA: 0x00086210 File Offset: 0x00084410
		// (set) Token: 0x06001F2F RID: 7983 RVA: 0x00086260 File Offset: 0x00084460
		public unsafe Matrix4x4 viewProjectionMatrix
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PreviousFrameData.NativeMethodInfoPtr_get_viewProjectionMatrix_Internal_get_Matrix4x4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PreviousFrameData.NativeMethodInfoPtr_set_viewProjectionMatrix_Internal_set_Void_Matrix4x4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000B52 RID: 2898
		// (get) Token: 0x06001F30 RID: 7984 RVA: 0x000862B4 File Offset: 0x000844B4
		// (set) Token: 0x06001F31 RID: 7985 RVA: 0x00086304 File Offset: 0x00084504
		public unsafe Matrix4x4 previousViewProjectionMatrix
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PreviousFrameData.NativeMethodInfoPtr_get_previousViewProjectionMatrix_Internal_get_Matrix4x4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PreviousFrameData.NativeMethodInfoPtr_set_previousViewProjectionMatrix_Internal_set_Void_Matrix4x4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000B53 RID: 2899
		// (get) Token: 0x06001F32 RID: 7986 RVA: 0x00086358 File Offset: 0x00084558
		// (set) Token: 0x06001F33 RID: 7987 RVA: 0x000863B0 File Offset: 0x000845B0
		public unsafe Il2CppStructArray<Matrix4x4> previousViewProjectionMatrixStereo
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PreviousFrameData.NativeMethodInfoPtr_get_previousViewProjectionMatrixStereo_Internal_get_Il2CppStructArray_1_Matrix4x4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Matrix4x4>>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PreviousFrameData.NativeMethodInfoPtr_set_previousViewProjectionMatrixStereo_Internal_set_Void_Il2CppStructArray_1_Matrix4x4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000B54 RID: 2900
		// (get) Token: 0x06001F34 RID: 7988 RVA: 0x0008640C File Offset: 0x0008460C
		// (set) Token: 0x06001F35 RID: 7989 RVA: 0x00086464 File Offset: 0x00084664
		public unsafe Il2CppStructArray<Matrix4x4> viewProjectionMatrixStereo
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PreviousFrameData.NativeMethodInfoPtr_get_viewProjectionMatrixStereo_Internal_get_Il2CppStructArray_1_Matrix4x4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Matrix4x4>>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PreviousFrameData.NativeMethodInfoPtr_set_viewProjectionMatrixStereo_Internal_set_Void_Il2CppStructArray_1_Matrix4x4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06001F36 RID: 7990 RVA: 0x000864C0 File Offset: 0x000846C0
		// Note: this type is marked as 'beforefieldinit'.
		static PreviousFrameData()
		{
			Il2CppClassPointerStore<PreviousFrameData>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal.Internal", "PreviousFrameData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PreviousFrameData>.NativeClassPtr);
			PreviousFrameData.NativeFieldInfoPtr_m_IsFirstFrame = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PreviousFrameData>.NativeClassPtr, "m_IsFirstFrame");
			PreviousFrameData.NativeFieldInfoPtr_m_LastFrameActive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PreviousFrameData>.NativeClassPtr, "m_LastFrameActive");
			PreviousFrameData.NativeFieldInfoPtr_m_viewProjectionMatrix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PreviousFrameData>.NativeClassPtr, "m_viewProjectionMatrix");
			PreviousFrameData.NativeFieldInfoPtr_m_PreviousViewProjectionMatrix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PreviousFrameData>.NativeClassPtr, "m_PreviousViewProjectionMatrix");
			PreviousFrameData.NativeFieldInfoPtr_m_ViewProjectionMatrixStereo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PreviousFrameData>.NativeClassPtr, "m_ViewProjectionMatrixStereo");
			PreviousFrameData.NativeFieldInfoPtr_m_PreviousViewProjectionMatrixStereo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PreviousFrameData>.NativeClassPtr, "m_PreviousViewProjectionMatrixStereo");
			PreviousFrameData.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PreviousFrameData>.NativeClassPtr, 100665922);
			PreviousFrameData.NativeMethodInfoPtr_get_isFirstFrame_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PreviousFrameData>.NativeClassPtr, 100665923);
			PreviousFrameData.NativeMethodInfoPtr_set_isFirstFrame_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PreviousFrameData>.NativeClassPtr, 100665924);
			PreviousFrameData.NativeMethodInfoPtr_get_lastFrameActive_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PreviousFrameData>.NativeClassPtr, 100665925);
			PreviousFrameData.NativeMethodInfoPtr_set_lastFrameActive_Internal_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PreviousFrameData>.NativeClassPtr, 100665926);
			PreviousFrameData.NativeMethodInfoPtr_get_viewProjectionMatrix_Internal_get_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PreviousFrameData>.NativeClassPtr, 100665927);
			PreviousFrameData.NativeMethodInfoPtr_set_viewProjectionMatrix_Internal_set_Void_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PreviousFrameData>.NativeClassPtr, 100665928);
			PreviousFrameData.NativeMethodInfoPtr_get_previousViewProjectionMatrix_Internal_get_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PreviousFrameData>.NativeClassPtr, 100665929);
			PreviousFrameData.NativeMethodInfoPtr_set_previousViewProjectionMatrix_Internal_set_Void_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PreviousFrameData>.NativeClassPtr, 100665930);
			PreviousFrameData.NativeMethodInfoPtr_get_previousViewProjectionMatrixStereo_Internal_get_Il2CppStructArray_1_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PreviousFrameData>.NativeClassPtr, 100665931);
			PreviousFrameData.NativeMethodInfoPtr_set_previousViewProjectionMatrixStereo_Internal_set_Void_Il2CppStructArray_1_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PreviousFrameData>.NativeClassPtr, 100665932);
			PreviousFrameData.NativeMethodInfoPtr_get_viewProjectionMatrixStereo_Internal_get_Il2CppStructArray_1_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PreviousFrameData>.NativeClassPtr, 100665933);
			PreviousFrameData.NativeMethodInfoPtr_set_viewProjectionMatrixStereo_Internal_set_Void_Il2CppStructArray_1_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PreviousFrameData>.NativeClassPtr, 100665934);
		}

		// Token: 0x06001F37 RID: 7991 RVA: 0x00003CC3 File Offset: 0x00001EC3
		public PreviousFrameData(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000B49 RID: 2889
		// (get) Token: 0x06001F38 RID: 7992 RVA: 0x0008666C File Offset: 0x0008486C
		// (set) Token: 0x06001F39 RID: 7993 RVA: 0x00086694 File Offset: 0x00084894
		public unsafe bool m_IsFirstFrame
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PreviousFrameData.NativeFieldInfoPtr_m_IsFirstFrame);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PreviousFrameData.NativeFieldInfoPtr_m_IsFirstFrame)) = value;
			}
		}

		// Token: 0x17000B4A RID: 2890
		// (get) Token: 0x06001F3A RID: 7994 RVA: 0x000866B8 File Offset: 0x000848B8
		// (set) Token: 0x06001F3B RID: 7995 RVA: 0x000866E0 File Offset: 0x000848E0
		public unsafe int m_LastFrameActive
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PreviousFrameData.NativeFieldInfoPtr_m_LastFrameActive);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PreviousFrameData.NativeFieldInfoPtr_m_LastFrameActive)) = value;
			}
		}

		// Token: 0x17000B4B RID: 2891
		// (get) Token: 0x06001F3C RID: 7996 RVA: 0x00086704 File Offset: 0x00084904
		// (set) Token: 0x06001F3D RID: 7997 RVA: 0x0008672C File Offset: 0x0008492C
		public unsafe Matrix4x4 m_viewProjectionMatrix
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PreviousFrameData.NativeFieldInfoPtr_m_viewProjectionMatrix);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PreviousFrameData.NativeFieldInfoPtr_m_viewProjectionMatrix)) = value;
			}
		}

		// Token: 0x17000B4C RID: 2892
		// (get) Token: 0x06001F3E RID: 7998 RVA: 0x00086750 File Offset: 0x00084950
		// (set) Token: 0x06001F3F RID: 7999 RVA: 0x00086778 File Offset: 0x00084978
		public unsafe Matrix4x4 m_PreviousViewProjectionMatrix
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PreviousFrameData.NativeFieldInfoPtr_m_PreviousViewProjectionMatrix);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PreviousFrameData.NativeFieldInfoPtr_m_PreviousViewProjectionMatrix)) = value;
			}
		}

		// Token: 0x17000B4D RID: 2893
		// (get) Token: 0x06001F40 RID: 8000 RVA: 0x0008679C File Offset: 0x0008499C
		// (set) Token: 0x06001F41 RID: 8001 RVA: 0x000867D0 File Offset: 0x000849D0
		public unsafe Il2CppStructArray<Matrix4x4> m_ViewProjectionMatrixStereo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PreviousFrameData.NativeFieldInfoPtr_m_ViewProjectionMatrixStereo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Matrix4x4>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PreviousFrameData.NativeFieldInfoPtr_m_ViewProjectionMatrixStereo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B4E RID: 2894
		// (get) Token: 0x06001F42 RID: 8002 RVA: 0x000867F8 File Offset: 0x000849F8
		// (set) Token: 0x06001F43 RID: 8003 RVA: 0x0008682C File Offset: 0x00084A2C
		public unsafe Il2CppStructArray<Matrix4x4> m_PreviousViewProjectionMatrixStereo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PreviousFrameData.NativeFieldInfoPtr_m_PreviousViewProjectionMatrixStereo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Matrix4x4>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PreviousFrameData.NativeFieldInfoPtr_m_PreviousViewProjectionMatrixStereo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040015AA RID: 5546
		private static readonly IntPtr NativeFieldInfoPtr_m_IsFirstFrame;

		// Token: 0x040015AB RID: 5547
		private static readonly IntPtr NativeFieldInfoPtr_m_LastFrameActive;

		// Token: 0x040015AC RID: 5548
		private static readonly IntPtr NativeFieldInfoPtr_m_viewProjectionMatrix;

		// Token: 0x040015AD RID: 5549
		private static readonly IntPtr NativeFieldInfoPtr_m_PreviousViewProjectionMatrix;

		// Token: 0x040015AE RID: 5550
		private static readonly IntPtr NativeFieldInfoPtr_m_ViewProjectionMatrixStereo;

		// Token: 0x040015AF RID: 5551
		private static readonly IntPtr NativeFieldInfoPtr_m_PreviousViewProjectionMatrixStereo;

		// Token: 0x040015B0 RID: 5552
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

		// Token: 0x040015B1 RID: 5553
		private static readonly IntPtr NativeMethodInfoPtr_get_isFirstFrame_Internal_get_Boolean_0;

		// Token: 0x040015B2 RID: 5554
		private static readonly IntPtr NativeMethodInfoPtr_set_isFirstFrame_Internal_set_Void_Boolean_0;

		// Token: 0x040015B3 RID: 5555
		private static readonly IntPtr NativeMethodInfoPtr_get_lastFrameActive_Internal_get_Int32_0;

		// Token: 0x040015B4 RID: 5556
		private static readonly IntPtr NativeMethodInfoPtr_set_lastFrameActive_Internal_set_Void_Int32_0;

		// Token: 0x040015B5 RID: 5557
		private static readonly IntPtr NativeMethodInfoPtr_get_viewProjectionMatrix_Internal_get_Matrix4x4_0;

		// Token: 0x040015B6 RID: 5558
		private static readonly IntPtr NativeMethodInfoPtr_set_viewProjectionMatrix_Internal_set_Void_Matrix4x4_0;

		// Token: 0x040015B7 RID: 5559
		private static readonly IntPtr NativeMethodInfoPtr_get_previousViewProjectionMatrix_Internal_get_Matrix4x4_0;

		// Token: 0x040015B8 RID: 5560
		private static readonly IntPtr NativeMethodInfoPtr_set_previousViewProjectionMatrix_Internal_set_Void_Matrix4x4_0;

		// Token: 0x040015B9 RID: 5561
		private static readonly IntPtr NativeMethodInfoPtr_get_previousViewProjectionMatrixStereo_Internal_get_Il2CppStructArray_1_Matrix4x4_0;

		// Token: 0x040015BA RID: 5562
		private static readonly IntPtr NativeMethodInfoPtr_set_previousViewProjectionMatrixStereo_Internal_set_Void_Il2CppStructArray_1_Matrix4x4_0;

		// Token: 0x040015BB RID: 5563
		private static readonly IntPtr NativeMethodInfoPtr_get_viewProjectionMatrixStereo_Internal_get_Il2CppStructArray_1_Matrix4x4_0;

		// Token: 0x040015BC RID: 5564
		private static readonly IntPtr NativeMethodInfoPtr_set_viewProjectionMatrixStereo_Internal_set_Void_Il2CppStructArray_1_Matrix4x4_0;
	}
}
