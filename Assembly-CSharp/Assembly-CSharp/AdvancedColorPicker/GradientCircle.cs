using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;
using UnityEngine.UI;

namespace AdvancedColorPicker
{
	// Token: 0x0200019D RID: 413
	public class GradientCircle : GraphicalColorTypeComponent
	{
		// Token: 0x06004A0B RID: 18955 RVA: 0x00190574 File Offset: 0x0018E774
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 174114, XrefRangeEnd = 174120, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Single_Single_PDM_0(float param_1, float param_2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GradientCircle.NativeMethodInfoPtr_Method_Public_Void_Single_Single_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004A0C RID: 18956 RVA: 0x001905DC File Offset: 0x0018E7DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 174120, XrefRangeEnd = 174121, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GradientCircle()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GradientCircle>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GradientCircle.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004A0D RID: 18957 RVA: 0x00190628 File Offset: 0x0018E828
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 174121, XrefRangeEnd = 174132, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Method_Protected_Virtual_Void_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GradientCircle.NativeMethodInfoPtr_Method_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004A0E RID: 18958 RVA: 0x00190678 File Offset: 0x0018E878
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 174132, XrefRangeEnd = 174138, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Single_Single_PDM_1(float param_1, float param_2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GradientCircle.NativeMethodInfoPtr_Method_Public_Void_Single_Single_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004A0F RID: 18959 RVA: 0x001906E0 File Offset: 0x0018E8E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 174138, XrefRangeEnd = 174147, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FireHueCircleAction(float param_1, float param_2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GradientCircle.NativeMethodInfoPtr_FireHueCircleAction_Public_Void_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004A10 RID: 18960 RVA: 0x00190748 File Offset: 0x0018E948
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 174147, XrefRangeEnd = 174165, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GradientCircle.NativeMethodInfoPtr_OnEnable_Protected_Virtual_Void_1), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004A11 RID: 18961 RVA: 0x00190798 File Offset: 0x0018E998
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 174165, XrefRangeEnd = 174176, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_PDM_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GradientCircle.NativeMethodInfoPtr_Method_Private_Void_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004A12 RID: 18962 RVA: 0x001907DC File Offset: 0x0018E9DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 174176, XrefRangeEnd = 174215, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnPopulateMesh(VertexHelper param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GradientCircle.NativeMethodInfoPtr_OnPopulateMesh_Protected_Virtual_Void_VertexHelper_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004A13 RID: 18963 RVA: 0x00190840 File Offset: 0x0018EA40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 174215, XrefRangeEnd = 174217, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Color32 Method_Private_Color32_Single_Single_PDM_0(float param_1, float param_2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GradientCircle.NativeMethodInfoPtr_Method_Private_Color32_Single_Single_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004A14 RID: 18964 RVA: 0x001908B8 File Offset: 0x0018EAB8
		[CallerCount(0)]
		public unsafe int Method_Private_Int32_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_PDM_0(EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GradientCircle.NativeMethodInfoPtr_Method_Private_Int32_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004A15 RID: 18965 RVA: 0x0019091C File Offset: 0x0018EB1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 174217, XrefRangeEnd = 174226, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Single_Single_PDM_2(float param_1, float param_2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GradientCircle.NativeMethodInfoPtr_Method_Public_Void_Single_Single_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004A16 RID: 18966 RVA: 0x00190984 File Offset: 0x0018EB84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 174226, XrefRangeEnd = 174228, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Color32 Method_Private_Color32_Single_Single_PDM_1(float param_1, float param_2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GradientCircle.NativeMethodInfoPtr_Method_Private_Color32_Single_Single_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000E2B RID: 3627
		// (get) Token: 0x06004A17 RID: 18967 RVA: 0x001909FC File Offset: 0x0018EBFC
		public unsafe override Texture prop_Texture_0
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GradientCircle.NativeMethodInfoPtr_get_mainTexture_Public_Virtual_get_Texture_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr3) : null;
			}
		}

		// Token: 0x06004A18 RID: 18968 RVA: 0x00190A60 File Offset: 0x0018EC60
		[CallerCount(0)]
		public unsafe int Method_Private_Int32_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_PDM_1(EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GradientCircle.NativeMethodInfoPtr_Method_Private_Int32_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004A19 RID: 18969 RVA: 0x00190AC4 File Offset: 0x0018ECC4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 174230, RefRangeEnd = 174234, XrefRangeStart = 174228, XrefRangeEnd = 174230, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Color32 Method_Private_Color32_Single_Single_0(float param_1, float param_2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GradientCircle.NativeMethodInfoPtr_Method_Private_Color32_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004A1A RID: 18970 RVA: 0x00190B3C File Offset: 0x0018ED3C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 174234, RefRangeEnd = 174238, XrefRangeStart = 174234, XrefRangeEnd = 174234, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int Method_Private_Int32_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_0(EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GradientCircle.NativeMethodInfoPtr_Method_Private_Int32_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004A1B RID: 18971 RVA: 0x00190BA0 File Offset: 0x0018EDA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 174238, XrefRangeEnd = 174249, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_PDM_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GradientCircle.NativeMethodInfoPtr_Method_Private_Void_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004A1C RID: 18972 RVA: 0x00190BE4 File Offset: 0x0018EDE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 174249, XrefRangeEnd = 174267, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnDisable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GradientCircle.NativeMethodInfoPtr_OnDisable_Protected_Virtual_Void_1), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004A1D RID: 18973 RVA: 0x00190C34 File Offset: 0x0018EE34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 174267, XrefRangeEnd = 174278, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_PDM_2()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GradientCircle.NativeMethodInfoPtr_Method_Private_Void_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004A1E RID: 18974 RVA: 0x00190C78 File Offset: 0x0018EE78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 174278, XrefRangeEnd = 174289, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_PDM_3()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GradientCircle.NativeMethodInfoPtr_Method_Private_Void_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004A1F RID: 18975 RVA: 0x00190CBC File Offset: 0x0018EEBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 174289, XrefRangeEnd = 174294, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GradientCircle.NativeMethodInfoPtr_Awake_Protected_Virtual_Void_1), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004A20 RID: 18976 RVA: 0x00190D0C File Offset: 0x0018EF0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 174294, XrefRangeEnd = 174304, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_PDM_4()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GradientCircle.NativeMethodInfoPtr_Method_Private_Void_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004A21 RID: 18977 RVA: 0x00190D50 File Offset: 0x0018EF50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 174304, XrefRangeEnd = 174313, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Single_Single_PDM_3(float param_1, float param_2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GradientCircle.NativeMethodInfoPtr_Method_Public_Void_Single_Single_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004A22 RID: 18978 RVA: 0x00190DB8 File Offset: 0x0018EFB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 174313, XrefRangeEnd = 174319, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdatePickerValues(float param_1, float param_2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GradientCircle.NativeMethodInfoPtr_UpdatePickerValues_Public_Void_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004A23 RID: 18979 RVA: 0x00190E20 File Offset: 0x0018F020
		// Note: this type is marked as 'beforefieldinit'.
		static GradientCircle()
		{
			Il2CppClassPointerStore<GradientCircle>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "AdvancedColorPicker", "GradientCircle");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GradientCircle>.NativeClassPtr);
			GradientCircle.NativeFieldInfoPtr_field_Private_SliderCircle2D_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GradientCircle>.NativeClassPtr, "HINADDIAGOI");
			GradientCircle.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GradientCircle>.NativeClassPtr, "OELJFBLDBGF");
			GradientCircle.NativeMethodInfoPtr_Method_Public_Void_Single_Single_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GradientCircle>.NativeClassPtr, 100675256);
			GradientCircle.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GradientCircle>.NativeClassPtr, 100675257);
			GradientCircle.NativeMethodInfoPtr_Method_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GradientCircle>.NativeClassPtr, 100675258);
			GradientCircle.NativeMethodInfoPtr_Method_Public_Void_Single_Single_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GradientCircle>.NativeClassPtr, 100675259);
			GradientCircle.NativeMethodInfoPtr_FireHueCircleAction_Public_Void_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GradientCircle>.NativeClassPtr, 100675260);
			GradientCircle.NativeMethodInfoPtr_OnEnable_Protected_Virtual_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GradientCircle>.NativeClassPtr, 100675261);
			GradientCircle.NativeMethodInfoPtr_Method_Private_Void_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GradientCircle>.NativeClassPtr, 100675262);
			GradientCircle.NativeMethodInfoPtr_OnPopulateMesh_Protected_Virtual_Void_VertexHelper_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GradientCircle>.NativeClassPtr, 100675263);
			GradientCircle.NativeMethodInfoPtr_Method_Private_Color32_Single_Single_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GradientCircle>.NativeClassPtr, 100675264);
			GradientCircle.NativeMethodInfoPtr_Method_Private_Int32_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GradientCircle>.NativeClassPtr, 100675265);
			GradientCircle.NativeMethodInfoPtr_Method_Public_Void_Single_Single_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GradientCircle>.NativeClassPtr, 100675266);
			GradientCircle.NativeMethodInfoPtr_Method_Private_Color32_Single_Single_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GradientCircle>.NativeClassPtr, 100675267);
			GradientCircle.NativeMethodInfoPtr_get_mainTexture_Public_Virtual_get_Texture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GradientCircle>.NativeClassPtr, 100675268);
			GradientCircle.NativeMethodInfoPtr_Method_Private_Int32_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GradientCircle>.NativeClassPtr, 100675269);
			GradientCircle.NativeMethodInfoPtr_Method_Private_Color32_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GradientCircle>.NativeClassPtr, 100675270);
			GradientCircle.NativeMethodInfoPtr_Method_Private_Int32_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GradientCircle>.NativeClassPtr, 100675271);
			GradientCircle.NativeMethodInfoPtr_Method_Private_Void_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GradientCircle>.NativeClassPtr, 100675272);
			GradientCircle.NativeMethodInfoPtr_OnDisable_Protected_Virtual_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GradientCircle>.NativeClassPtr, 100675273);
			GradientCircle.NativeMethodInfoPtr_Method_Private_Void_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GradientCircle>.NativeClassPtr, 100675274);
			GradientCircle.NativeMethodInfoPtr_Method_Private_Void_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GradientCircle>.NativeClassPtr, 100675275);
			GradientCircle.NativeMethodInfoPtr_Awake_Protected_Virtual_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GradientCircle>.NativeClassPtr, 100675276);
			GradientCircle.NativeMethodInfoPtr_Method_Private_Void_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GradientCircle>.NativeClassPtr, 100675277);
			GradientCircle.NativeMethodInfoPtr_Method_Public_Void_Single_Single_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GradientCircle>.NativeClassPtr, 100675278);
			GradientCircle.NativeMethodInfoPtr_UpdatePickerValues_Public_Void_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GradientCircle>.NativeClassPtr, 100675279);
		}

		// Token: 0x06004A24 RID: 18980 RVA: 0x0002FB2C File Offset: 0x0002DD2C
		public GradientCircle(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000E29 RID: 3625
		// (get) Token: 0x06004A25 RID: 18981 RVA: 0x00191058 File Offset: 0x0018F258
		// (set) Token: 0x06004A26 RID: 18982 RVA: 0x0019108C File Offset: 0x0018F28C
		public unsafe SliderCircle2D field_Private_SliderCircle2D_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GradientCircle.NativeFieldInfoPtr_field_Private_SliderCircle2D_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SliderCircle2D>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GradientCircle.NativeFieldInfoPtr_field_Private_SliderCircle2D_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E2A RID: 3626
		// (get) Token: 0x06004A27 RID: 18983 RVA: 0x001910B4 File Offset: 0x0018F2B4
		// (set) Token: 0x06004A28 RID: 18984 RVA: 0x001910DC File Offset: 0x0018F2DC
		public new unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GradientCircle.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GradientCircle.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x04003C8C RID: 15500
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_SliderCircle2D_0;

		// Token: 0x04003C8D RID: 15501
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x04003C8E RID: 15502
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_Single_PDM_0;

		// Token: 0x04003C8F RID: 15503
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04003C90 RID: 15504
		private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Virtual_Void_0;

		// Token: 0x04003C91 RID: 15505
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_Single_PDM_1;

		// Token: 0x04003C92 RID: 15506
		private static readonly IntPtr NativeMethodInfoPtr_FireHueCircleAction_Public_Void_Single_Single_0;

		// Token: 0x04003C93 RID: 15507
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Protected_Virtual_Void_1;

		// Token: 0x04003C94 RID: 15508
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_0;

		// Token: 0x04003C95 RID: 15509
		private static readonly IntPtr NativeMethodInfoPtr_OnPopulateMesh_Protected_Virtual_Void_VertexHelper_0;

		// Token: 0x04003C96 RID: 15510
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Color32_Single_Single_PDM_0;

		// Token: 0x04003C97 RID: 15511
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Int32_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_PDM_0;

		// Token: 0x04003C98 RID: 15512
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_Single_PDM_2;

		// Token: 0x04003C99 RID: 15513
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Color32_Single_Single_PDM_1;

		// Token: 0x04003C9A RID: 15514
		private static readonly IntPtr NativeMethodInfoPtr_get_mainTexture_Public_Virtual_get_Texture_0;

		// Token: 0x04003C9B RID: 15515
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Int32_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_PDM_1;

		// Token: 0x04003C9C RID: 15516
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Color32_Single_Single_0;

		// Token: 0x04003C9D RID: 15517
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Int32_EnumPublicSealedvaRGHSRG10HSRGHSHSHSUnique_0;

		// Token: 0x04003C9E RID: 15518
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_1;

		// Token: 0x04003C9F RID: 15519
		private static readonly IntPtr NativeMethodInfoPtr_OnDisable_Protected_Virtual_Void_1;

		// Token: 0x04003CA0 RID: 15520
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_2;

		// Token: 0x04003CA1 RID: 15521
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_3;

		// Token: 0x04003CA2 RID: 15522
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Protected_Virtual_Void_1;

		// Token: 0x04003CA3 RID: 15523
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_4;

		// Token: 0x04003CA4 RID: 15524
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_Single_PDM_3;

		// Token: 0x04003CA5 RID: 15525
		private static readonly IntPtr NativeMethodInfoPtr_UpdatePickerValues_Public_Void_Single_Single_0;
	}
}
